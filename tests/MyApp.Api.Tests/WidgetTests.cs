using System.Net;

namespace MyApp.Api.Tests;

/// <summary>The web components on the api: the loader, the manifest, the boot call and the files of the widgets app with MudBlazor's script.</summary>
public sealed class WidgetTests(ApiFixture api)
{
    [Fact]
    public async Task The_api_serves_the_loader_the_manifest_the_boot_and_the_widgets_app()
    {
        var ct = TestContext.Current.CancellationToken;
        await api.SetupAsync();
        var anonymous = api.Factory.CreateClient();

        (await anonymous.GetStringAsync("/widgets/cw.js", ct)).ShouldContain("cwRegister");
        var manifest = await anonymous.GetStringAsync("/widgets/manifest.json", ct);
        manifest.ShouldContain("\"cw-data-table\"");
        manifest.ShouldContain("\"myapp-product\"");
        (await anonymous.GetAsync("/api/v1/widgets/boot", ct)).StatusCode.ShouldBe(HttpStatusCode.OK);
        foreach (var file in (string[])["/widgets/_framework/blazor.webassembly.js", "/widgets/css/widgets.css", "/_content/MudBlazor/MudBlazor.min.js"])
        {
            (await anonymous.GetAsync(file, ct)).StatusCode.ShouldBe(HttpStatusCode.OK, file);
        }
    }
}
