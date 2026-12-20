using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Coworkee.Contracts;
using Coworkee.Contracts.DynamicEntities;
using Coworkee.Contracts.Identity;
using Coworkee.DynamicEntities;
using Coworkee.Identity.Setup;

namespace MyApp.Api.Tests;

/// <summary>The demo schemas of DemoSchemas.cs: published by the seed as the migrations run it, a move belongs to its customer.</summary>
public sealed class DemoSchemaTests(ApiFixture api) : IAsyncLifetime
{
    private SetupResultDto _setup = null!;

    public async ValueTask InitializeAsync()
    {
        _setup = await api.SetupAsync();
        // the migrations publish the schemas declared in code; this host is the api, so the test runs the seed itself
        await api.Factory.Services.RunSeedContributorsAsync(development: false, isNew: false, Ct);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private HttpClient Admin => api.As(_setup.AdminUserId, _setup.TenantId);

    [Fact]
    public async Task The_demo_schemas_are_published_and_a_move_belongs_to_its_customer()
    {
        var customer = await CreateAsync(Admin, "MovingCustomers", new() { ["Name"] = "Acme", ["Status"] = "Active" });
        await CreateAsync(Admin, "Moves", new()
        {
            ["Number"] = "M-1", ["Customer"] = customer, ["Type"] = DynamicValueListBuilder.ValueId("MoveTypes", "Office"), ["Volume"] = 12.5m, ["Price"] = 900m,
            ["PriceCurrency"] = "EUR",
        });

        var moves = await RowsAsync(Admin, $"/odata/Moves?$filter=OwnerId eq {customer}");
        moves.Single().GetProperty("Display").GetString().ShouldBe("M-1 - Acme");
        moves.Single().GetProperty("Status").GetString().ShouldBe("Open", "the default of the code");
        // the formula of the estimate reads the rate of the move type: 12.5 m³ at 110 per m³
        moves.Single().GetProperty("Estimate").GetDecimal().ShouldBe(1375m);

        // the shared role of the seed: the customers, and through them (permission mode Owner) their moves; nothing to write
        var viewer = await UserWithPermissionsAsync("viewer@acme.test", DynamicEntitiesPermissions.View("MovingCustomer"));
        (await RowsAsync(viewer, "/odata/MovingCustomers")).Count.ShouldBe(1);
        (await RowsAsync(viewer, "/odata/Moves")).Count.ShouldBe(1);
        (await PostAsync(viewer, "MovingCustomers", new() { ["Name"] = "Nope" })).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await PostAsync(viewer, "Moves", new() { ["Number"] = "M-2", ["Customer"] = customer })).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        var nobody = await UserWithPermissionsAsync("nobody@acme.test");
        (await nobody.GetAsync("/odata/Moves", Ct)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, string set, Dictionary<string, object?> values) =>
        client.PostAsJsonAsync($"/api/v1/dynamic/{set}", new { values }, Ct);

    private static async Task<Guid> CreateAsync(HttpClient client, string set, Dictionary<string, object?> values)
    {
        var response = await PostAsync(client, set, values);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(Ct));
        return (await response.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("id").GetGuid();
    }

    private static async Task<List<JsonElement>> RowsAsync(HttpClient client, string url)
    {
        var page = await client.GetFromJsonAsync<JsonElement>(url, Ct);
        return [.. page.GetProperty("value").EnumerateArray()];
    }

    private async Task<HttpClient> UserWithPermissionsAsync(string email, params string[] permissions)
    {
        var user = (await (await Admin.PostAsJsonAsync("/api/v1/identity/users", new CreateUserRequest(email, "Passw0rd!x", null, null), Ct)).Content.ReadFromJsonAsync<UserDto>(Ct))!;
        var role = (await (await Admin.PostAsJsonAsync("/api/v1/identity/roles", new RoleRequest("Role " + Guid.NewGuid().ToString("N")[..6], null), Ct)).Content.ReadFromJsonAsync<Guid>(Ct))!;
        (await Admin.PutAsJsonAsync($"/api/v1/identity/permissions/grants/Role/{role}", new NameListRequest(permissions), Ct)).EnsureSuccessStatusCode();
        (await Admin.PutAsJsonAsync($"/api/v1/identity/users/{user.Id}/roles", new IdListRequest([role]), Ct)).EnsureSuccessStatusCode();
        return api.As(user.Id, _setup.TenantId);
    }
}
