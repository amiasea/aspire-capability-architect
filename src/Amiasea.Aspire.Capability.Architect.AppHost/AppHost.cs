using Amiasea.Aspire.Workflow;

var builder = DistributedApplication.CreateBuilder(args);
builder.AddAmiaseaWorkflows();
builder.Build().Run();
