using Coworkee.Contracts.DynamicEntities;
using Coworkee.DynamicEntities;
using Microsoft.Extensions.DependencyInjection;

namespace MyApp.Infrastructure;

/// <summary>
/// Two demo schemas declared in code: moving customers, and moves that belong to one (named MovingCustomer: the sales module owns Customer). The seed of the migrations publishes them (administrators
/// add properties under Administration > System > Schemas); DemoRecords of the migrations fills them in a new development database.
/// The value list of the move types has a price per m³ per period: the estimate of a move is computed from it, the revenue of a customer is
/// planned per month.
/// </summary>
public static class DemoSchemas
{
    public static IServiceCollection AddDemoSchemas(this IServiceCollection services) => services.AddDynamicEntities(o => o
        .ValueList("MoveTypes", l => l
            .Title("en", "Move type").Title("de", "Umzugsart")
            .Attribute("Rate", DynamicAttributeType.Number, perPeriod: true)
            .Value("Private", v => v.Title("en", "Private").Title("de", "Privat").Attribute("Rate", null, new DateOnly(2026, 12, 31), 85).Attribute("Rate", new DateOnly(2027, 1, 1), null, 90))
            .Value("Office", v => v.Title("en", "Office").Title("de", "Büro").Alias("Business").Attribute("Rate", null, null, 110)))
        .Schema("MovingCustomer", s =>
        {
            s.EntitySet("MovingCustomers").Title("en", "Moving customer").Title("de", "Umzugskunde").DisplayTemplate("{{Name}}").GroupingStyle(DynamicGroupingStyle.Tabs);
            s.Group("Contact", ("en", "Contact"), ("de", "Kontakt")).Group("Contract", ("en", "Contract"), ("de", "Vertrag"));
            s.Text("Name").Required().Unique().MaxLength(100).Searchable().InGroup("Contact").Title("en", "Name").Title("de", "Name");
            s.Email("Email").InGroup("Contact").Title("en", "Email").Title("de", "E-Mail");
            s.Phone("Phone").InGroup("Contact").Title("en", "Phone").Title("de", "Telefon");
            s.Date("Since").InGroup("Contract").Title("en", "Customer since").Title("de", "Kunde seit");
            s.Date("Until").InGroup("Contract").Title("en", "Contract until").Title("de", "Vertrag bis");
            // a number per month from Since to Until; the list shows the sum
            s.TimeSeries("Revenue", "Since", "Until").InGroup("Contract").HideInList().Title("en", "Planned revenue").Title("de", "Geplanter Umsatz");
            s.Choice("Status", "Active", "Paused").Choice("Active", "de", "Aktiv").Choice("Paused", "de", "Pausiert").Default("Active").Facet(FacetMode.Values).Title("en", "Status").Title("de", "Status")
                .InGroup("Contract");
        })
        .Schema("Move", s =>
        {
            // the moves follow the permissions of their customer: whoever may see a customer sees its moves
            s.EntitySet("Moves").Title("en", "Move").Title("de", "Umzug").DisplayTemplate("{{Number}} - {{Customer.Name}}").PermissionMode(DynamicPermissionMode.Owner);
            s.Text("Number").Required().Unique().MaxLength(20).Searchable().FromDocuments(formatHint: "M- and digits", aliases: ["Order no.", "Auftragsnr."]).Title("en", "Number").Title("de", "Nummer");
            s.Reference("Customer", "MovingCustomer").BelongsTo().Required().Title("en", "Customer").Title("de", "Kunde");
            s.Date("Date").FromDocuments("the day of the move").Title("en", "Date").Title("de", "Datum");
            s.ValueList("Type", "MoveTypes").FromDocuments().Facet(FacetMode.Values).Title("en", "Type").Title("de", "Art");
            s.Number("Volume").Min(0).FromDocuments(formatHint: "cubic metres", aliases: ["m³"]).Facet(FacetMode.Range).Title("en", "Volume (m³)").Title("de", "Volumen (m³)");
            // computed before every save and live in the edit dialog: the rate of the type valid today
            s.Number("Estimate").Formula("round({Volume} * {Type.Rate}, 2)").Title("en", "Estimate (EUR)").Title("de", "Schätzung (EUR)");
            s.Money("Price").FromDocuments(aliases: ["Total", "Gesamtbetrag"]).Title("en", "Price").Title("de", "Preis");
            s.Choice("Status", "Open", "Planned", "Done").Choice("Open", "de", "Offen").Choice("Planned", "de", "Geplant").Choice("Done", "de", "Erledigt")
                .Default("Open").Facet(FacetMode.Values).Title("en", "Status").Title("de", "Status");
            s.LongText("Notes").HideInList().Title("en", "Notes").Title("de", "Notizen");
            s.Files("Papers").Title("en", "Papers").Title("de", "Unterlagen");
        }));
}
