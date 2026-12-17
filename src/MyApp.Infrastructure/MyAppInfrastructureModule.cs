using Coworkee.Core.Modularity;
using Coworkee.Identity;
using Coworkee.Application.Setup;
using Coworkee.Identity.Setup;
using Coworkee.Infrastructure.Persistence;
using Coworkee.Localization;
using Coworkee.Localization.Resources;
using Coworkee.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Application;

namespace MyApp.Infrastructure;

[DependsOn(typeof(MyAppApplicationModule), typeof(CoworkeeIdentityModule), typeof(CoworkeeTextsModule))]
public sealed class MyAppInfrastructureModule : CoworkeeModule
{
    public const string ConnectionStringName = "myapp";

    public override void ConfigureServices(ModuleServiceContext context)
    {
        context.Services.AddSingleton<ILocalizationResourceContributor, MyAppTexts>();
        context.Services.AddCoworkeeDbContext<MyAppDbContext>((provider, options) => options.UseNpgsql(
            provider.GetRequiredService<IConfiguration>().GetConnectionString(ConnectionStringName),
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "cw")));
        context.Services.AddHealthChecks().AddDbContextCheck<MyAppDbContext>("database");
        context.Services.Configure<SetupGateOptions>(options => options.AllowedPrefixes.Add("/api/v1/system"));
        context.Services.PostConfigure<Coworkee.Contracts.Configuration.BackgroundJobOptions>(options => options.ConnectionStringName = ConnectionStringName);
        context.Services.AddCoworkeeSettings<MyApp.Contracts.Settings.MyAppSettings>(context.Configuration, rules => rules.Protect(s => s.Catalog.Currency));
    }
}
