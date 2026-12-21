using Coworkee.Aspire.Settings;
using MyApp.Migrations;
using Nextended.Aspire.Hosting.AspireUI;
using Nextended.Aspire.Hosting.N8n.Builders;

var builder = DistributedApplication.CreateBuilder(args);

var administrator = DemoUsers.All.First(u => u.IsAdmin);

// the local model n8n writes product descriptions with: small, so it runs next to the app on a laptop
const string ollamaModel = "llama3.2:1b";

var app = builder.AddCoworkeeApp("myapp", options =>
{
    options.DisplayName = "MyApp";
    options.LogoUrl = "/coworkee-icon.svg";

    // Web Push for the notifications: the VAPID key pair is made at the first start and kept in the user secrets
    options.UsePush();

    // the tools take the sign-in of the app's administrator (LOGIN.md); a deployment takes the administrator of its parameters
    options.Administrator = new(administrator.Email, administrator.Password);
    options.UseGrafana();
    options.UseWebDataStudio();

    // n8n for integrations with other systems; administrators of the system tenant sign in once at the auth server and work as its owner (LOGIN.md).
    // Its workflows (n8n/*.json): new products without a description get one from the local model (Ollama below), written back through the API;
    // every new sales order arrives signed, and orders from 10,000 on notify the team in the app.
    options.UseN8n(n8n => n8n.WithWorkflowsFromDirectory(Path.Combine(builder.AppHostDirectory, "n8n")).WithEnvironment("APP_OLLAMA_MODEL", ollamaModel));
    options.SendWebhooksToN8n("myapp-products", "products.created");
    options.SendWebhooksToN8n("myapp-large-orders", "sales_orders.created");
    // what n8n's service user may do: read the products it hears of and write their description, hear of the orders (the webhook carries what it may
    // read) and notify the users of the system organisation
    options.WithN8nPermissions("Catalog.Products.View", "Catalog.Products.Edit", "SalesOrders.View", "Identity.Users.View");

    // Uptime Kuma: a monitor for every service and tool and the public status page /status/myapp, set up on every start; administrators of the
    // system tenant sign in at the auth server (LOGIN.md)
    options.UseUptimeKuma();
    // the PDF tools (Stirling-PDF): users with the permission PdfTools.Use sign in at the auth server and open a PDF of the app in them from the
    // file display (LOGIN.md)
    options.UseStirlingPdf();

    // Midway, the debugging proxy: administrators of the system tenant sign in at the auth server (Midway's own sign-in); the setting "Route outgoing
    // requests through Midway" sends the services' outgoing calls through it (off by default), and its capture path /capture/capture takes webhooks
    options.UseMidway();

    // voice and video calls in the chat: a local LiveKit server (a container here and on Docker Compose, an Azure Container Instance on Azure)
    options.UseChatCalls();

    // the same users and passwords as the app's seed (LOGIN.md)
    options.UseKeycloak(keycloak => keycloak.Users.AddRange(DemoUsers.All.Select(u => new KeycloakUser(u.Email, u.FirstName, u.LastName ?? "MyApp") { Password = u.Password, Roles = u.IsAdmin ? ["Administrator", .. u.Roles ?? []] : u.Roles ?? [] })));

    // self registration like the standalone app: on, confirmed by email, activated by an administrator (admins change it under Settings)
    options.Configure("auth", Registration).Configure("api", Registration);

    // free machine translation without an account: French, Spanish and Italian are translated at the first start
    string[] languages = ["en", "de", "fr", "es", "it"];
    options.UseLibreTranslate(languages);
    options.Configure("auth", s => OfferLanguages(s, languages)).Configure("api", s => OfferLanguages(s, languages));
});

app.AddMigrations<Projects.MyApp_Migrations>();
app.AddAuthServer<Projects.MyApp_Auth>();
var api = app.AddApi<Projects.MyApp_Api>();
app.AddWeb<Projects.MyApp_Web>();
app.AddProjects();

// the web components of the api for other sites: the popup sign-in at the auth server and the web app as the api's own origin
app.WithWidgets(api);

// Ollama next to the app for the n8n workflow describe-products.json (n8n gets its address and a credential by itself)
if (app.Deploys(CoworkeeTools.Ollama))
{
    builder.AddOllama("ollama").WithDataVolume(builder.ExecutionContext.IsPublishMode ? "myapp-ollama-data" : null).AddModel(ollamaModel);
}

// the apps and stacks hosted with AspireUI show up under Services; the administrator signs in locally or at the auth server (LOGIN.md)
if (app.Deploys(CoworkeeTools.AspireUI))
{
    var aspireUi = builder.AddAspireUI().WithCoworkee(app).WithRetrieveApi();
    if (builder.ExecutionContext.IsRunMode)
    {
        aspireUi.WithSeedFromDirectory(builder.AppHostDirectory);
    }
}

builder.Build().Run();

static void OfferLanguages(IResourceBuilder<ProjectResource> service, string[] languages)
{
    for (var i = 0; i < languages.Length; i++)
    {
        service.WithEnvironment($"Coworkee__Localization__Languages__{i}", languages[i]);
    }
}

static void Registration(IResourceBuilder<ProjectResource> service) => service
    .WithSetting(s => s.Coworkee.Settings.Defaults["Account.AllowRegistration"], true)
    .WithSetting(s => s.Coworkee.Settings.Defaults["Account.RegistrationRequiresActivation"], true)
    .WithSetting(s => s.Coworkee.Settings.Defaults["Account.RegistrationRequiresEmailConfirmation"], true);
