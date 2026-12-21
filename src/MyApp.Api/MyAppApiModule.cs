using Coworkee.Application.Messaging;
using Coworkee.AspNetCore;
using Coworkee.AspNetCore.Authentication;
using Coworkee.AspNetCore.Http;
using Coworkee.Core.Modularity;
using Coworkee.Infrastructure.Outbox;
using Coworkee.ResponseFilters;
using Elsa.Extensions;
using MyApp.Application.System;
using MyApp.Catalog;
using MyApp.Infrastructure;
using Coworkee.Widgets.Server;
using MyApp.Widgets.Components;

namespace MyApp.Api;

[DependsOn(typeof(MyAppDatabaseModule)
    , typeof(Coworkee.Workflows.Elsa.CoworkeeWorkflowsElsaModule)
    , typeof(Coworkee.Developer.CoworkeeDeveloperModule)
    , typeof(CoworkeeWidgetsServerModule)
    )]
public sealed class MyAppApiModule : CoworkeeModule, IWebModule
{
    public const string Audience = "myapp_api";

    public override void ConfigureServices(ModuleServiceContext context)
    {
        context.Services.AddCoworkeeOutboxProcessing<MyAppDbContext>();
        context.Services.AddCoworkeeResponseFilters([typeof(MyAppCatalogModule).Assembly]);
        context.Services.AddCoworkeeApiAuthentication(context.Configuration, Audience);
        // the app's widgets for the manifest, the preview frame and the info call: the same catalog the widgets app registers
        context.Services.AddCoworkeeWidgetsHost(WidgetCatalog.Register);
        context.Services.AddWorkflow<Workflows.ProductApprovedWorkflow>();
    }

    public void ConfigureApplication(WebApplication app)
    {
        var system = app.MapGroup("/api/v1/system").WithTags("System");
        system.MapGet("/info", (IDispatcher dispatcher, CancellationToken ct) => dispatcher.SendAsync(new GetSystemInfo(), ct).ToHttpResult())
            .WithName("GetSystemInfo");
    }
}
