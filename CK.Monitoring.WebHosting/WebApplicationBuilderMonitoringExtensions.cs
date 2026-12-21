using CK.Monitoring;
using CK.Monitoring.Hosting;
using Microsoft.Extensions.Hosting;

namespace Microsoft.AspNetCore.Builder;

/// <summary>
/// Adds <see cref="UseCKMonitoring(WebApplicationBuilder)"/> to the <see cref="WebApplicationBuilder"/> of a web
/// application that is its own host (<c>WebApplication.CreateBuilder( args )</c>).
/// <para>
/// The builder of a web application created inside a running host (the web application of an endpoint of a party for
/// instance) must not call it: the host has already configured the <see cref="GrandOutput.Default"/>.
/// </para>
/// </summary>
public static class WebApplicationBuilderMonitoringExtensions
{
    /// <summary>
    /// Initializes the <see cref="GrandOutput.Default"/> from the <see cref="IHostApplicationBuilder.Configuration"/>
    /// "CK-Monitoring" section, exactly like <see cref="HostApplicationBuilderMonitoringExtensions.UseCKMonitoring(HostApplicationBuilder)"/>
    /// does for the <see cref="HostApplicationBuilder"/> of a host.
    /// <para>
    /// <see cref="HostApplicationBuilderMonitoringExtensions.GetBuilderMonitor(IHostApplicationBuilder)"/> can be called
    /// anytime (before this method is called): the logs of this builder monitor are transferred to the GrandOutput once
    /// it is set up.
    /// </para>
    /// <para>
    /// This can safely be called multiple times on the same <paramref name="builder"/>.
    /// </para>
    /// <para>
    /// Note that NO registration is done for IActivityMonitor. The standard registration is:
    /// <code>
    ///   // The ActivityMonitor is not mapped, only the IActivityMonitor must
    ///   // be exposed and the ParallelLogger is the one of the monitor.
    ///   services.AddScoped&lt;IActivityMonitor, ActivityMonitor&gt;();
    ///   services.AddScoped(sp => sp.GetRequiredService&lt;IActivityMonitor&gt;().ParallelLogger );
    /// </code>
    /// </para>
    /// </summary>
    /// <param name="builder">The builder of the web application.</param>
    /// <returns>The builder.</returns>
    public static WebApplicationBuilder UseCKMonitoring( this WebApplicationBuilder builder )
    {
        GrandOutputConfigurator.EnsureDefault( builder );
        return builder;
    }
}
