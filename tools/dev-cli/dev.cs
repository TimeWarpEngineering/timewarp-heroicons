#!/usr/bin/env -S dotnet --

#region Purpose
// Entry point for the dev CLI
#endregion
#region Design
// Thin wrapper around TimeWarp.Nuru to execute development commands
#endregion

NuruApp nuruApp = NuruApp.CreateBuilder()
  .WithName("dev")
  .WithDescription("Development CLI for timewarp-heroicons")
  .UseTelemetry(nuruTelemetryOptions => nuruTelemetryOptions.ServiceName = "timewarp-heroicons-dev")
  .ConfigureServices(serviceCollection =>
  {
    serviceCollection.AddSingleton<IRepoCleanService, RepoCleanService>();
    serviceCollection.AddSingleton<NuGetVersionService>();
    serviceCollection.AddSingleton<IRepoConfigService, RepoConfigService>();
    serviceCollection.AddSingleton<IPackableProjectService, PackableProjectService>();
  })
  .DiscoverEndpoints()
  .Build();

return await nuruApp.RunAsync(args);