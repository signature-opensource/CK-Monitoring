using CK.AspNet.Tester;
using CK.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;
using System.Linq;
using System.Threading.Tasks;

namespace CK.Monitoring.Hosting.Tests;

[TestFixture]
public class WebApplicationBuilderTests
{
    [Test]
    public async Task UseCKMonitoring_configures_the_GrandOutput_Default_from_a_WebApplicationBuilder_Async()
    {
        await DemoSinkHandler.ResetAndDisposeGrandOutputDefaultAsync();

        var config = new DynamicConfigurationSource();
        config["CK-Monitoring:GrandOutput:Handlers:CK.Monitoring.Hosting.Tests.DemoSinkHandler, CK.Monitoring.Hosting.Tests"] = "true";
        config["CK-Monitoring:GrandOutput:MinimalFilter"] = "Debug";

        var builder = WebApplication.CreateSlimBuilder();
        builder.Configuration.Sources.Add( config );

        // The builder monitor is available before UseCKMonitoring: its logs are replayed.
        builder.GetBuilderMonitor().Info( "Logged by the builder monitor before UseCKMonitoring." );

        GrandOutput.Default.ShouldBeNull();
        builder.UseCKMonitoring();
        var grandOutput = GrandOutput.Default.ShouldNotBeNull();

        // UseCKMonitoring can be called multiple times.
        builder.UseCKMonitoring();
        GrandOutput.Default.ShouldBeSameAs( grandOutput );

        builder.Services.AddLogging();
        var app = builder.Build();
        await grandOutput.Sink.SyncWaitAsync();

        var logger = app.Services.GetRequiredService<ILogger<WebApplicationBuilderTests>>();
        logger.LogInformation( "Hello world (MS.Extensions.Logging)" );

        await app.DisposeAsync();
        await grandOutput.DisposeAsync();

        var texts = DemoSinkHandler.LogEvents.Select( e => e.Text ).ToArray();
        texts.ShouldContain( "Logged by the builder monitor before UseCKMonitoring." );
        texts.ShouldContain( "[CK.Monitoring.Hosting.Tests.WebApplicationBuilderTests] Hello world (MS.Extensions.Logging)" );
    }
}
