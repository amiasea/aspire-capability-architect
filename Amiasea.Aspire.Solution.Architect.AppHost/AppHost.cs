using Wolverine;
using Amiasea.Aspire.Workflows;

var builder = DistributedApplication.CreateBuilder(args);

builder.Services.AddWolverine(ExtensionDiscovery.ManualOnly, opts =>
{
    opts.UseRuntimeCompilation();
    opts.Include(new AspireWorkflowsWolverineExtension(builder));
});


builder.Build().Run();