using System.Collections;
using System.Text.Json;
using AiTeachingAssistant.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace AiTeachingAssistant.Tests;

// These tests temporarily change process-wide configuration; run apart from other collections.
[CollectionDefinition("Deployment environment",DisableParallelization=true)]
public sealed class DeploymentEnvironmentCollection { }

[Collection("Deployment environment")]
public sealed class CaseChatModelsDeploymentTests
{
    [Theory]
    [InlineData("breeze","ycchen/breeze-7b-instruct-v1_0","chat",4096,180,false)]
    [InlineData("llama3","llama3.1:8b","chat",4096,180,false)]
    [InlineData("qwen","qwen3:8b","chat",4096,600,false)]
    [InlineData("qwen25-omni","rockn/Qwen2.5-Omni-7B-Q4_K_M:latest","qwen-chatml-generate",512,180,true)]
    public void RuntimeEndpointsApplyToEveryProfileWithoutChangingItsPayloadSettings(string profile,string model,string transport,int predict,int timeout,bool fixedSlots)
    {
        using var fixture=new ConfigurationFixture();
        var clients=new NoNetworkClients();
        using var models=new CaseChatModels(new Host(fixture.Root),clients,NullLogger<OllamaClient>.Instance,new OllamaRequestInspection(new HttpContextAccessor()));

        var baseline=models.Select(profile).Choice;
        Assert.Equal("http://synthetic-local.invalid:11434",baseline.Options.BaseUrl);
        Assert.Equal(model,baseline.Options.Model);
        Assert.Equal(transport,baseline.Options.ConversationTransport);
        Assert.Equal(predict,baseline.Options.AssessmentSampling.NumPredict);
        Assert.Equal(timeout,baseline.Options.TimeoutSeconds);
        Assert.Equal(fixedSlots,baseline.Options.UseFixedCaseAnnotationSlots);
        Assert.Equal(48000,baseline.Limits.MaxContextBytes);

        File.WriteAllText(Path.Combine(fixture.Secrets,"Ollama__BaseUrl"),"http://synthetic-secret.invalid:11434");
        var fromSecret=models.Select(profile).Choice;
        Assert.Equal("http://synthetic-secret.invalid:11434",fromSecret.Options.BaseUrl);
        Assert.Equal(new Uri("http://synthetic-secret.invalid:11434/"),clients.Created[^1].BaseAddress);
        AssertProfileUnchanged(baseline,fromSecret);

        Environment.SetEnvironmentVariable("Ollama__BaseUrl","https://synthetic-remote.invalid/ollama");
        var fromEnvironment=models.Select(profile).Choice;
        Assert.Equal("https://synthetic-remote.invalid/ollama",fromEnvironment.Options.BaseUrl);
        Assert.Equal(new Uri("https://synthetic-remote.invalid/ollama/"),clients.Created[^1].BaseAddress);
        AssertProfileUnchanged(baseline,fromEnvironment);
    }

    private static void AssertProfileUnchanged(CaseChatModelChoice expected,CaseChatModelChoice actual)
    {
        var expectedOptions=JsonSerializer.SerializeToNode(expected.Options)!.AsObject();
        var actualOptions=JsonSerializer.SerializeToNode(actual.Options)!.AsObject();
        expectedOptions.Remove("BaseUrl");actualOptions.Remove("BaseUrl");
        Assert.Equal(expectedOptions.ToJsonString(),actualOptions.ToJsonString());
        Assert.Equal(JsonSerializer.Serialize(expected.Limits),JsonSerializer.Serialize(actual.Limits));
        Assert.Equal(expected.Profile,actual.Profile);
    }

    private sealed class ConfigurationFixture:IDisposable
    {
        public string Root{get;}=Path.Combine(Path.GetTempPath(),"csmu-profile-test-"+Guid.NewGuid().ToString("N"));
        public string Secrets=>Path.Combine(Root,"secrets");
        private readonly Dictionary<string,string?> original=new(StringComparer.OrdinalIgnoreCase);
        public ConfigurationFixture()
        {
            Directory.CreateDirectory(Secrets);
            Directory.CreateDirectory(Path.Combine(Root,"Configuration","Ollama"));
            File.WriteAllText(Path.Combine(Root,"appsettings.json"),"{}");
            File.WriteAllText(Path.Combine(Root,"appsettings.Local.json"),"{\"Ollama\":{\"BaseUrl\":\"http://synthetic-local.invalid:11434\"}}");
            foreach(var profile in AiTeachingAssistant.Options.OllamaOptions.ProfileNames)
                File.Copy(Path.Combine(AppContext.BaseDirectory,"Configuration","Ollama",profile+".json"),Path.Combine(Root,"Configuration","Ollama",profile+".json"));
            foreach(DictionaryEntry variable in Environment.GetEnvironmentVariables())
            {
                var key=(string)variable.Key;
                if(key.StartsWith("Ollama__",StringComparison.OrdinalIgnoreCase)||key.StartsWith("CaseChat__",StringComparison.OrdinalIgnoreCase)||key.Equals("Deployment__SecretsDirectory",StringComparison.OrdinalIgnoreCase))
                    original[key]=(string?)variable.Value;
            }
            original.TryAdd("Ollama__BaseUrl",null);
            original.TryAdd("Deployment__SecretsDirectory",null);
            foreach(var key in original.Keys)Environment.SetEnvironmentVariable(key,null);
            Environment.SetEnvironmentVariable("Deployment__SecretsDirectory",Secrets);
        }
        public void Dispose()
        {
            foreach(var variable in original)Environment.SetEnvironmentVariable(variable.Key,variable.Value);
            Directory.Delete(Root,true);
        }
    }
    private sealed class Host(string root):IHostEnvironment
    {
        public string EnvironmentName{get;set;}="Production";
        public string ApplicationName{get;set;}="SyntheticDeploymentTest";
        public string ContentRootPath{get;set;}=root;
        public IFileProvider ContentRootFileProvider{get;set;}=new NullFileProvider();
    }
    private sealed class NoNetworkClients:IHttpClientFactory
    {
        public List<HttpClient> Created{get;}=[];
        public HttpClient CreateClient(string name)
        {
            var client=new HttpClient(new NeverSend());Created.Add(client);return client;
        }
        private sealed class NeverSend:HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
                =>throw new InvalidOperationException("Configuration verification must not call an LLM endpoint.");
        }
    }
}
