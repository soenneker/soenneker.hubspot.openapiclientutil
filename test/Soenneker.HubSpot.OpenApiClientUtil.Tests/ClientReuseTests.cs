using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Soenneker.HubSpot.OpenApiClientUtil.Abstract;
using Soenneker.HubSpot.OpenApiClientUtil.Registrars;

namespace Soenneker.HubSpot.OpenApiClientUtil.Tests;

public sealed class ClientReuseTests
{
    [Test]
    public async Task Credential_changes_preserve_client_isolation(CancellationToken cancellationToken)
    {
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        config["HubSpot:Token"] = "first";

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(config);
        services.AddHubSpotOpenApiClientUtilAsScoped();
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var util = scope.ServiceProvider.GetRequiredService<IHubSpotOpenApiClientUtil>();

        var first = await util.Get(cancellationToken);
        config["HubSpot:Token"] = "second";
        var second = await util.Get(cancellationToken);
        if (first == second || first != await util.Get("first", cancellationToken) || second != await util.Get("second", cancellationToken))
            throw new InvalidOperationException("Unexpected client after credential rotation.");
    }
}
