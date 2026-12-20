using Coworkee.Application.Setup;
using Coworkee.DynamicEntities;
using Coworkee.DynamicEntities.Api;
using Nextended.Core.Attributes;

namespace MyApp.Migrations;

/// <summary>
/// Three customers and eight moves in a new development database, after the schemas are published (order 0, after the sync at -100). A move
/// names its type by the id of the value (DynamicValueListBuilder.ValueId); its estimate is computed as it is saved.
/// </summary>
[RegisterAs(typeof(ISeedContributor))]
internal sealed class DemoRecords(IDynamicEntities dynamicEntities) : ISeedContributor
{
    private static readonly (string Name, string Email, string Phone, int Years, string Status, string Type, (string Number, int Days, decimal Volume, decimal Price, string Status)[] Moves)[] Customers =
    [
        ("Hansen Logistik", "info@hansen.example", "+49 40 123456", 6, "Active", "Office",
            [("M-1001", -40, 32, 2890, "Done"), ("M-1002", -3, 18.5m, 1640, "Done"), ("M-1003", 12, 45, 3920, "Planned")]),
        ("Bergmann & Söhne", "kontakt@bergmann.example", "+49 89 987654", 2, "Active", "Private",
            [("M-1004", 5, 12, 980, "Planned"), ("M-1005", 21, 60, 5150, "Open"), ("M-1006", 30, 8, 720, "Open")]),
        ("Atelier Lindqvist", "studio@lindqvist.example", "+46 8 555 0101", 1, "Paused", "Private",
            [("M-1007", -90, 25, 2200, "Done"), ("M-1008", 60, 15, 1350, "Open")]),
    ];

    public SeedEnvironments Environments => SeedEnvironments.Development;

    public async Task SeedAsync(SeedContext context, CancellationToken cancellationToken)
    {
        // sample records belong to the users: seeded with the database, they do not come back after a delete
        if (!context.IsNew)
        {
            return;
        }

        var customers = dynamicEntities.Set("MovingCustomers");

        var today = DateOnly.FromDateTime(DateTime.Today);
        foreach (var (name, email, phone, years, status, type, moves) in Customers)
        {
            var customer = await customers.CreateAsync(new { Name = name, Email = email, Phone = phone, Since = today.AddYears(-years), Status = status }, cancellationToken);
            foreach (var move in moves)
            {
                await dynamicEntities.Set("Moves").CreateAsync(new
                {
                    move.Number, Customer = customer, Date = today.AddDays(move.Days), Type = DynamicValueListBuilder.ValueId("MoveTypes", type), move.Volume, move.Price,
                    PriceCurrency = "EUR", move.Status,
                }, cancellationToken);
            }
        }
    }
}
