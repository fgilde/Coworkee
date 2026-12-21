using Coworkee.Widgets;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MyApp.Widgets.Components;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.AddCoworkeeWidgets(WidgetCatalog.Register);
await builder.Build().RunCoworkeeWidgetsAsync();
