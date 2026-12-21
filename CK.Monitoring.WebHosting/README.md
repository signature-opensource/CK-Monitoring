# CK.Monitoring.WebHosting: monitoring a basic web application

A basic web application is its own host: it is built by a `WebApplicationBuilder`, not by the `HostApplicationBuilder`
of a .NET Generic Host. This package gives it the `UseCKMonitoring()` of
[CK.Monitoring.Hosting](../CK.Monitoring.Hosting/README.md): the `GrandOutput.Default` is created and kept in sync with
the "CK-Monitoring" section of the application configuration.

It is a package of its own so that nothing else brings it: the web application of an endpoint, created inside a
running host, must not reconfigure the `GrandOutput.Default` that its host configured.

## One line, placed early.

```diff
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder( args );
+builder.UseCKMonitoring();
var app = builder.Build();
app.MapGet( "/", () => "Hello World!" );
await app.RunAsync();
```

`WebApplicationBuilderMonitoringExtensions.UseCKMonitoring` is the one of
[CK.Monitoring.Hosting](../CK.Monitoring.Hosting/README.md#one-line-placed-early) applied to a
`WebApplicationBuilder`: it must run before any ActivityMonitor is instantiated and it is safe to call more than once
on the same builder. Everything else is described there and applies as is:

- the ["CK-Monitoring" section](../CK.Monitoring.Hosting/README.md#the-ck-monitoring-section-is-the-whole-configuration-surface);
- `HostApplicationBuilderMonitoringExtensions.GetBuilderMonitor`, an extension of any `IHostApplicationBuilder`, so of
  the `WebApplicationBuilder` too ([logging from the builder](../CK.Monitoring.Hosting/README.md#logging-from-the-builder-before-the-sink-exists));
- the [Microsoft.Extensions.Logging entries](../CK.Monitoring.Hosting/README.md#microsoftextensionslogging-entries-are-captured-too),
  ASP.NET Core's own logs included, routed to the GrandOutput;
- [the monitor is not registered](../CK.Monitoring.Hosting/README.md#what-is-not-registered-for-you): a web
  application that injects an `IActivityMonitor` registers it.
