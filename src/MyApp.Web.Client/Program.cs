using Coworkee.Client.Blazor;
using Coworkee.Client.Blazor.ClientEntities;
using Coworkee.Client.Blazor.ClientEntities.Sqlite;
using Coworkee.Client.Blazor.Components.Users;
using Coworkee.Client.Blazor.Navigation;
using Coworkee.Client.Blazor.Pages;
using Coworkee.Client.Blazor.Cms;
using Coworkee.Client.Blazor.Cms.Widgets;
using Coworkee.Client.Blazor.DynamicEntities;
using Coworkee.Client.Blazor.ExternalApis;
using Coworkee.Client.Blazor.Reporting;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MyApp.Web.Client.Api;
using MyApp.Widgets.Components;
using MyApp.Contracts.Documents;
using MyApp.Contracts.Settings;
using MudBlazor.Extensions.Components;
using MudBlazor.Extensions.Components.ObjectEdit;
using Nextended.Core.Types;
using MyApp.Web.Client.Navigation;
using MyApp.Web.Client.Pages.Documents;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
var baseAddress = new Uri(builder.HostEnvironment.BaseAddress);
builder.Services.AddCoworkeeClient(baseAddress, options =>
{
    options.AppTitle = "MyApp";
    options.AppLogo = "coworkee-icon.svg";
    options.AssistantHint = "Ask for something, for example \"Which products of Acme cost more than 10?\" or \"Create a brand Northwind with 19% tax\".";
    options.AssistantLinks["add_edit_product"] = "/catalog/products";
    options.AssistantLinks["add_edit_brand"] = "/catalog/brands";
    options.AppDescription = "Clean Architecture starter for Blazor, built on Coworkee modules.";
    options.AllowAnonymous = false;
    options.AboutLinks.Add(new AboutLink("Project page", "https://github.com/fgilde/Coworkee"));
    options.AboutLinks.Add(new AboutLink("Documentation", "https://fgilde.github.io/CoworkeeLib/"));
    options.About.Credits.Add(Coworkee.Client.Blazor.Components.About.AboutCredit.AirWorks("0.6.0"));
});
builder.Services.AddCoworkeeTheme<MyApp.Web.Client.Theming.MyAppTheme, MyApp.Web.Client.ObjectEdit.MyAppThemeEditMeta>();
builder.Services.AddSingleton<Coworkee.Client.Blazor.Dialogs.DialogOptionsContributor, MyApp.Web.Client.MyAppDialogOptions>();
builder.Services.AddCoworkeeClientEntities();
// the copies in SQLite inside the browser: the server sends a copy as one file, a reload opens it. AllRowTypes also for the sales orders, whose simple
// columns would otherwise stay in memory: local in 9 instead of 34 s after the first visit, facets about 370 instead of 40 ms
builder.Services.AddCoworkeeClientEntitiesSqlite(o => o.AllRowTypes = true);
builder.Services.AddCoworkeeReporting(baseAddress, reports => reports.DrillDown("SalesOrders", "sales/orders").DrillDown("Products", "catalog/products").DrillDown("Brands", "catalog/brands"));
builder.Services.AddCoworkeeCms(baseAddress);
// the web components of WidgetCatalog on the HTML pages of the CMS, rendered in the app with its sign-in
builder.Services.AddCoworkeeCmsWidgets(baseAddress, WidgetCatalog.Register);
builder.Services.AddCoworkeeDynamicEntities(baseAddress);
builder.Services.AddCoworkeeExternalApis(baseAddress);
builder.Services.AddHttpClient<ICatalogApi, CatalogApi>(client => client.BaseAddress = baseAddress);
builder.Services.AddHttpClient<IDocumentsApi, DocumentsApi>(client =>
{
    client.BaseAddress = baseAddress;
    client.Timeout = Timeout.InfiniteTimeSpan;
});
// the client's [RegisterAs] classes (MyAppNavigation) need no scan here: AddCoworkeeClient's MudBlazor.Extensions registers those of the app
// assembly; a second scan listed every entry of MyAppNavigation twice
#pragma warning disable BL0005 // MudEx configures the rendered editor through this instance
builder.Services.AddCoworkeeSettings<MyAppSettings>(meta =>
{
    meta.Property(s => s.Catalog.DefaultTaxRate).WithDescription("Tax rate in percent new brands start with");
    meta.Property(s => s.Catalog.Currency).RenderWith<MudExSelect<string>, string?>(s => s.Value, s =>
    {
        s.ItemCollection = [.. Currency.All.Select(c => c.IsoCode)];
        // WebAssembly runs with invariant globalization data, so Name is often just the ISO code
        s.ToStringFunc = iso => Currency.Find(iso) is { } c ? c.Name != c.IsoCode ? $"{c.IsoCode} – {c.Name}" : $"{c.IsoCode} ({c.Symbol})" : iso;
    });
});
#pragma warning restore BL0005
builder.Services.AddSingleton(new ProfileTab("Documents", "documents", typeof(MyDocuments), DocumentPermissions.Documents.View, MudBlazor.Icons.Material.Outlined.Description));
builder.Services.AddUserDetailTab<UserDocuments>("Documents", DocumentPermissions.Documents.ManageAll, MudBlazor.Icons.Material.Outlined.Description, order: 200);
builder.Services.Configure<NavigationMenuOptions>(MyAppNavigation.Order);
var host = builder.Build();
await host.Services.InitializeCoworkeeClientAsync();
await host.RunAsync();
