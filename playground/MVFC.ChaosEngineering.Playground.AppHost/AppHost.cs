var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("chaos-api", "../MVFC.ChaosEngineering.Playground.Api/MVFC.ChaosEngineering.Playground.Api.csproj");

await builder.Build().RunAsync().ConfigureAwait(false);
