using System.Net.Http.Json;
using System.Text.Json;
using Aspire.Hosting;
using Aspire.Hosting.Testing;

namespace MyApp.AppHost.Tests;

// every test starts the whole app with its databases and services (and the Grafana configs under the app host); one at a time
[CollectionDefinition("AppHost", DisableParallelization = true)]
public sealed class AppHostCollection;

[Collection("AppHost")]
public sealed class AppHostTests
{
    [Fact]
    public async Task Api_starts_after_migrations_and_serves_system_info()
    {
        var ct = TestContext.Current.CancellationToken;
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.MyApp_AppHost>([$"--{CoworkeeAppExtensions.EphemeralSetting}=true"], ct);
        var app = await appHost.BuildAsync(ct);
        await using var stop = AppHostDiagnostics.Guard(app);
        await app.StartAsync(ct);

        await AppHostDiagnostics.WaitHealthyAsync(app, ["myapp-api"], ct);
        using var client = app.CreateHttpClient("myapp-api");
        var info = await client.GetFromJsonAsync<JsonElement>("/api/v1/system/info", ct);

        info.GetProperty("product").GetString().ShouldBe("MyApp");
    }

    [Fact]
    public async Task N8n_runs_with_ollama_for_its_product_workflow_and_midway_next_to_it()
    {
        var ct = TestContext.Current.CancellationToken;
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.MyApp_AppHost>([$"--{CoworkeeAppExtensions.EphemeralSetting}=true"], ct);

        var names = appHost.Resources.Select(r => r.Name).ToList();
        names.ShouldContain(CoworkeeTools.N8n);
        names.ShouldContain(CoworkeeTools.Ollama);
        names.ShouldContain(CoworkeeTools.Midway);
        File.Exists(Path.Combine(appHost.AppHostDirectory, "n8n", "describe-products.json")).ShouldBeTrue();
    }

    [Fact]
    public async Task Web_airworks_and_auth_start_and_serve()
    {
        var ct = TestContext.Current.CancellationToken;
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.MyApp_AppHost>([$"--{CoworkeeAppExtensions.EphemeralSetting}=true"], ct);
        var app = await appHost.BuildAsync(ct);
        await using var stop = AppHostDiagnostics.Guard(app);
        await app.StartAsync(ct);
        await AppHostDiagnostics.WaitHealthyAsync(app, ["myapp-web", "myapp-airworks", "myapp-auth"], ct);

        using var web = app.CreateHttpClient("myapp-web");
        (await web.GetAsync("/", ct)).StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);
        (await web.GetStringAsync("/bff/user", ct)).ShouldContain("\"isAuthenticated\":false");
        using var airWorks = app.CreateHttpClient("myapp-airworks");
        (await airWorks.GetStringAsync("/", ct)).ShouldContain("<title>MyApp</title>");
        (await airWorks.GetStringAsync("/bff/user", ct)).ShouldContain("\"isAuthenticated\":false");
        using var auth = app.CreateHttpClient("myapp-auth");
        (await auth.GetAsync("/.well-known/openid-configuration", ct)).StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);
    }
}
