using System.Net;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using ProxyNetwork=Microsoft.AspNetCore.HttpOverrides.IPNetwork;

namespace AiTeachingAssistant.Services;

public static class DeploymentConfiguration
{
    public static IConfigurationBuilder AddRuntimeOverrides(this IConfigurationBuilder builder,string? secretDirectory=null)
    {
        var configured=secretDirectory??Environment.GetEnvironmentVariable("Deployment__SecretsDirectory");
        var directory=configured??(OperatingSystem.IsLinux()?"/run/secrets":null);
        if(directory is not null)
        {
            try
            {
                if(!Path.IsPathFullyQualified(directory)||configured is not null&&!Directory.Exists(directory))throw new IOException();
                if(Directory.Exists(directory))
                {
                    // Snapshot runtime secrets at configuration load; never watch or write
                    // the mount. File names such as ConnectionStrings__Portal map to sections.
                    var files=new ConfigurationBuilder().AddKeyPerFile(directory,optional:false).Build();
                    try {builder.AddInMemoryCollection(files.AsEnumerable());}
                    finally {(files as IDisposable)?.Dispose();}
                }
            }
            catch(Exception)
            {
                // File-provider exceptions can contain deployment paths. Do not echo them.
                throw new InvalidOperationException("Runtime secret files could not be loaded. Check the configured secret directory and permissions.");
            }
        }
        return builder.AddEnvironmentVariables();
    }

    public static void ConfigureDataProtection(IServiceCollection services,IConfiguration configuration)
    {
        var path=configuration["DataProtection:KeyPath"];
        if(path is null)return; // Preserve the existing development machine key store.
        var name=configuration["DataProtection:ApplicationName"]??"CSMU.eLearning";
        try
        {
            if(!Path.IsPathFullyQualified(path)||string.IsNullOrWhiteSpace(name)||name.Length>200||name.Any(char.IsControl))throw new IOException();
            var directory=Directory.CreateDirectory(path);
            using(var probe=new FileStream(Path.Combine(directory.FullName,".write-test-"+Guid.NewGuid().ToString("N")),FileMode.CreateNew,FileAccess.Write,FileShare.None,1,FileOptions.DeleteOnClose)) { }
            services.AddDataProtection().SetApplicationName(name).PersistKeysToFileSystem(directory);
        }
        catch(Exception)
        {
            throw new InvalidOperationException("Data Protection key storage could not be configured. Use an absolute writable directory and a stable application name.");
        }
    }

    public static ForwardedHeadersOptions? ReadTrustedProxyOptions(IConfiguration configuration)
    {
        var proxySection=configuration.GetSection("ReverseProxy:KnownProxies");
        var networkSection=configuration.GetSection("ReverseProxy:KnownNetworks");
        var proxies=proxySection.GetChildren().Select(value=>value.Value).ToArray();
        var networks=networkSection.GetChildren().Select(value=>value.Value).ToArray();
        if(proxies.Length==0&&networks.Length==0&&proxySection.Value is null&&networkSection.Value is null)return null;
        try
        {
            if(proxySection.Value is not null||networkSection.Value is not null)throw new FormatException();
            var limitText=configuration["ReverseProxy:ForwardLimit"]??"1";
            if(!int.TryParse(limitText,out var limit)||limit is <1 or >10)throw new FormatException();
            var options=new ForwardedHeadersOptions
            {
                ForwardedHeaders=ForwardedHeaders.XForwardedFor|ForwardedHeaders.XForwardedProto,
                ForwardLimit=limit,
                RequireHeaderSymmetry=true
            };
            // The middleware's default loopback entries must not add undeclared peers.
            options.KnownProxies.Clear();options.KnownNetworks.Clear();
            foreach(var value in proxies)
            {
                if(!IPAddress.TryParse(value,out var address)||address.Equals(IPAddress.Any)||address.Equals(IPAddress.IPv6Any))throw new FormatException();
                options.KnownProxies.Add(address);
            }
            foreach(var value in networks)
            {
                var parts=value?.Split('/')??[];
                if(parts.Length!=2||!IPAddress.TryParse(parts[0],out var prefix)||!int.TryParse(parts[1],out var length)
                    ||length<1||length>prefix.GetAddressBytes().Length*8)throw new FormatException();
                options.KnownNetworks.Add(new ProxyNetwork(prefix,length));
            }
            if(options.KnownProxies.Count+options.KnownNetworks.Count==0)throw new FormatException();
            return options;
        }
        catch(Exception)
        {
            throw new InvalidOperationException("Reverse proxy trust configuration is invalid. Configure explicit IP addresses or bounded CIDR networks and a forward limit from one to ten.");
        }
    }
}
