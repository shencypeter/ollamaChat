using System.Net;
using System.Security.Cryptography;
using System.Text;
using AiTeachingAssistant.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AiTeachingAssistant.Tests;

public sealed class DeploymentRuntimeTests
{
    [Fact]
    public void RuntimeSecretFilesOverrideJsonAndEnvironmentOverridesFiles()
    {
        using var files=new SyntheticDirectory();
        var key="DEPLOYMENT_TEST_"+Guid.NewGuid().ToString("N");
        File.WriteAllText(Path.Combine(files.Path,key),"synthetic-file-value");
        var baseline=new Dictionary<string,string?>{{key,"synthetic-json-value"}};
        var fromFile=new ConfigurationBuilder().AddInMemoryCollection(baseline).AddRuntimeOverrides(files.Path).Build();
        Assert.Equal("synthetic-file-value",fromFile[key]);
        try
        {
            Environment.SetEnvironmentVariable(key,"synthetic-env-value");
            var fromEnvironment=new ConfigurationBuilder().AddInMemoryCollection(baseline).AddRuntimeOverrides(files.Path).Build();
            Assert.Equal("synthetic-env-value",fromEnvironment[key]);
        }
        finally {Environment.SetEnvironmentVariable(key,null);}
    }

    [Fact]
    public void SecretFileDoubleUnderscoreMapsConfigurationSections()
    {
        using var files=new SyntheticDirectory();
        var section="Synthetic"+Guid.NewGuid().ToString("N");
        File.WriteAllText(Path.Combine(files.Path,section+"__Value"),"synthetic-runtime-value");
        var configuration=new ConfigurationBuilder().AddRuntimeOverrides(files.Path).Build();
        Assert.Equal("synthetic-runtime-value",configuration[section+":Value"]);
    }

    [Fact]
    public void ExplicitMissingOrRelativeSecretDirectoryFailsWithoutEchoingItsValue()
    {
        foreach(var path in new[]{"relative-synthetic-secret",System.IO.Path.Combine(System.IO.Path.GetTempPath(),"missing-"+Guid.NewGuid())})
        {
            var error=Assert.Throws<InvalidOperationException>(()=>new ConfigurationBuilder().AddRuntimeOverrides(path));
            Assert.DoesNotContain(path,error.ToString());
        }
    }

    [Fact]
    public void DataProtectionKeysSurviveRecreatedServiceProviderAndStayApplicationScoped()
    {
        using var files=new SyntheticDirectory();
        var settings=Configuration(new(){["DataProtection:KeyPath"]=files.Path});
        string protectedValue;
        using(var first=DataProtectionServices(settings))
            protectedValue=first.GetRequiredService<IDataProtectionProvider>().CreateProtector("deployment-test").Protect("synthetic-payload");
        Assert.NotEmpty(Directory.GetFiles(files.Path,"key-*.xml"));
        using(var second=DataProtectionServices(settings))
            Assert.Equal("synthetic-payload",second.GetRequiredService<IDataProtectionProvider>().CreateProtector("deployment-test").Unprotect(protectedValue));
        using var other=DataProtectionServices(Configuration(new(){["DataProtection:KeyPath"]=files.Path,["DataProtection:ApplicationName"]="synthetic-other-app"}));
        Assert.Throws<CryptographicException>(()=>other.GetRequiredService<IDataProtectionProvider>().CreateProtector("deployment-test").Unprotect(protectedValue));
    }

    [Fact]
    public void DataProtectionOnlyOptsIntoFilesystemStorageWhenAnAbsolutePathIsConfigured()
    {
        var untouched=new ServiceCollection();
        DeploymentConfiguration.ConfigureDataProtection(untouched,Configuration(new()));
        Assert.Empty(untouched);
        var error=Assert.Throws<InvalidOperationException>(()=>DeploymentConfiguration.ConfigureDataProtection(new ServiceCollection(),Configuration(new(){["DataProtection:KeyPath"]="synthetic-relative-path"})));
        Assert.DoesNotContain("synthetic-relative-path",error.ToString());
    }

    [Fact]
    public void ForwardedHeadersAreDisabledWithoutExplicitTrustedPeers()
        =>Assert.Null(DeploymentConfiguration.ReadTrustedProxyOptions(Configuration(new())));

    [Theory]
    [InlineData("ReverseProxy:KnownProxies:0","bad-synthetic-peer")]
    [InlineData("ReverseProxy:KnownProxies:0","")]
    [InlineData("ReverseProxy:KnownNetworks:0","0.0.0.0/0")]
    [InlineData("ReverseProxy:KnownNetworks:0","::/0")]
    [InlineData("ReverseProxy:KnownNetworks:0","192.0.2.0/33")]
    public void InvalidOrUniversalProxyTrustFailsClosed(string key,string value)
    {
        var error=Assert.Throws<InvalidOperationException>(()=>DeploymentConfiguration.ReadTrustedProxyOptions(Configuration(new(){[key]=value})));
        if(value.Length>0)Assert.DoesNotContain(value,error.ToString());
    }

    [Theory]
    [InlineData("192.0.2.10",true)]
    [InlineData("192.0.2.11",false)]
    [InlineData("127.0.0.1",false)]
    public async Task ForwardedHeadersOnlyChangeSchemeAndAddressFromConfiguredPeer(string remote,bool trusted)
    {
        var options=DeploymentConfiguration.ReadTrustedProxyOptions(Configuration(new(){["ReverseProxy:KnownProxies:0"]="192.0.2.10"}));
        using var services=new ServiceCollection().AddLogging().BuildServiceProvider();
        var pipeline=new ApplicationBuilder(services);pipeline.UseForwardedHeaders(options!);pipeline.Run(_=>Task.CompletedTask);
        var context=new DefaultHttpContext{RequestServices=services};context.Connection.RemoteIpAddress=IPAddress.Parse(remote);context.Request.Scheme="http";
        context.Request.Headers["X-Forwarded-For"]="198.51.100.8";context.Request.Headers["X-Forwarded-Proto"]="https";
        await pipeline.Build()(context);
        Assert.Equal(trusted?"https":"http",context.Request.Scheme);
        Assert.Equal(trusted?"198.51.100.8":remote,context.Connection.RemoteIpAddress!.ToString());
    }

    [Fact]
    public async Task ConfiguredSubnetAllowsOnlyThatSubnetAndHeaderSymmetryIsRequired()
    {
        var options=DeploymentConfiguration.ReadTrustedProxyOptions(Configuration(new(){["ReverseProxy:KnownNetworks:0"]="192.0.2.0/24",["ReverseProxy:ForwardLimit"]="2"}));
        Assert.Equal(2,options!.ForwardLimit);Assert.True(options.RequireHeaderSymmetry);
        Assert.True(options.KnownNetworks.Single().Contains(IPAddress.Parse("192.0.2.3")));
        Assert.False(options.KnownNetworks.Single().Contains(IPAddress.Parse("198.51.100.3")));
        using var services=new ServiceCollection().AddLogging().BuildServiceProvider();
        var pipeline=new ApplicationBuilder(services);pipeline.UseForwardedHeaders(options);pipeline.Run(_=>Task.CompletedTask);
        var context=new DefaultHttpContext{RequestServices=services};context.Connection.RemoteIpAddress=IPAddress.Parse("192.0.2.3");context.Request.Scheme="http";
        context.Request.Headers["X-Forwarded-Proto"]="https"; // No matching X-Forwarded-For.
        await pipeline.Build()(context);Assert.Equal("http",context.Request.Scheme);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("not-a-number")]
    public void ForwardLimitMustBeExplicitlyBounded(string limit)
        =>Assert.Throws<InvalidOperationException>(()=>DeploymentConfiguration.ReadTrustedProxyOptions(Configuration(new(){["ReverseProxy:KnownProxies:0"]="192.0.2.10",["ReverseProxy:ForwardLimit"]=limit})));

    [Fact]
    public async Task ReadinessRequiresEveryImageMigrationWithMatchingContent()
    {
        var migrations=new Dictionary<string,string>{{"001_example.sql","SELECT 1;\n"},{"002_example.sql","SELECT 2;\n"}};
        var applied=migrations.ToDictionary(pair=>pair.Key,pair=>MigrationChecksum.Compute(pair.Value));
        var check=new DeploymentReadinessCheck(migrations,_=>Task.FromResult<IReadOnlyDictionary<string,string>>(applied));
        Assert.True(await check.CheckAsync(default));
        applied["003_unknown_future.sql"]=MigrationChecksum.Compute("SELECT 3;\n");
        Assert.False(await check.CheckAsync(default)); // An older image must not declare a newer schema ready.
        applied.Remove("003_unknown_future.sql");
        applied.Remove("002_example.sql");Assert.False(await check.CheckAsync(default));
        applied["002_example.sql"]=MigrationChecksum.Compute("SELECT 9;\n");Assert.False(await check.CheckAsync(default));
        Assert.False(await new DeploymentReadinessCheck(new Dictionary<string,string>(),_=>Task.FromResult<IReadOnlyDictionary<string,string>>(applied)).CheckAsync(default));
    }

    [Fact]
    public async Task ReadinessTimesOutEvenWhenAProviderDoesNotObserveCancellation()
    {
        var pending=new TaskCompletionSource<IReadOnlyDictionary<string,string>>(TaskCreationOptions.RunContinuationsAsynchronously);
        try
        {
            var check=new DeploymentReadinessCheck(new Dictionary<string,string>{{"001_example.sql","SELECT 1;\n"}},_=>pending.Task,TimeSpan.FromMilliseconds(50));
            Assert.False(await check.CheckAsync(default).WaitAsync(TimeSpan.FromSeconds(2)));
        }
        finally {pending.TrySetResult(new Dictionary<string,string>());}
    }

    [Fact]
    public async Task HealthyReadinessReturnsOnlyReadyWithoutAuthenticatingOrFollowingRedirects()
    {
        var migrations=new Dictionary<string,string>{{"001_example.sql","SELECT 1;\n"}};
        var applied=migrations.ToDictionary(pair=>pair.Key,pair=>MigrationChecksum.Compute(pair.Value));
        var check=new DeploymentReadinessCheck(migrations,_=>Task.FromResult<IReadOnlyDictionary<string,string>>(applied));
        using var services=new ServiceCollection().AddSingleton(check).BuildServiceProvider();
        var pipeline=new ApplicationBuilder(services);pipeline.UseDeploymentHealthChecks();pipeline.Run(context=>throw new InvalidOperationException("Authentication and redirects must not run for probes."));
        var context=new DefaultHttpContext{RequestServices=services};context.Request.Path="/health/ready";context.Request.Method="GET";context.Response.Body=new MemoryStream();
        await pipeline.Build()(context);
        Assert.Equal(200,context.Response.StatusCode);Assert.Equal("ready",Encoding.UTF8.GetString(((MemoryStream)context.Response.Body).ToArray()));
        Assert.Equal("no-store",context.Response.Headers.CacheControl.ToString());
    }

    [Theory]
    [InlineData("/health/live","GET",200,"live",0)]
    [InlineData("/health/live","HEAD",200,"",0)]
    [InlineData("/health/ready","GET",503,"not_ready",1)]
    [InlineData("/health/ready","HEAD",503,"",1)]
    [InlineData("/health/live/extra","GET",307,"",0)]
    [InlineData("/health/live","POST",307,"",0)]
    public async Task ProbesBypassHttpsAndAuthenticationWithoutLeakingFailures(string path,string method,int status,string body,int expectedCalls)
    {
        var calls=0;
        var check=new DeploymentReadinessCheck(new Dictionary<string,string>{{"001_example.sql","SELECT 1;\n"}},_=>{calls++;throw new InvalidOperationException("synthetic-private-connection-detail");});
        using var services=new ServiceCollection().AddSingleton(check).BuildServiceProvider();
        var pipeline=new ApplicationBuilder(services);pipeline.UseDeploymentHealthChecks();pipeline.Run(context=>{context.Response.StatusCode=307;return Task.CompletedTask;});
        var context=new DefaultHttpContext{RequestServices=services};context.Request.Scheme="http";context.Request.Path=path;context.Request.Method=method;context.Response.Body=new MemoryStream();
        await pipeline.Build()(context);
        Assert.Equal(status,context.Response.StatusCode);Assert.Equal(body,Encoding.UTF8.GetString(((MemoryStream)context.Response.Body).ToArray()));Assert.Equal(expectedCalls,calls);
        if((path is "/health/live" or "/health/ready")&&(method is "GET" or "HEAD"))Assert.Equal("no-store",context.Response.Headers.CacheControl.ToString());
    }

    private static IConfiguration Configuration(Dictionary<string,string?> values)=>new ConfigurationBuilder().AddInMemoryCollection(values).Build();
    private static ServiceProvider DataProtectionServices(IConfiguration configuration)
    {
        var services=new ServiceCollection().AddLogging();DeploymentConfiguration.ConfigureDataProtection(services,configuration);return services.BuildServiceProvider();
    }
    private sealed class SyntheticDirectory:IDisposable
    {
        public string Path{get;}=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"csmu-deployment-test-"+Guid.NewGuid().ToString("N"));
        public SyntheticDirectory()=>Directory.CreateDirectory(Path);
        public void Dispose()=>Directory.Delete(Path,true);
    }
}
