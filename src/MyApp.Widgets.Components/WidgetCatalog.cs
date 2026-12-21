using Coworkee.Widgets;
using Coworkee.Widgets.Library;

namespace MyApp.Widgets.Components;

/// <summary>
/// The app's widgets: the widgets app registers them as custom elements, the api describes them in its manifest (the same catalog on both sides).
/// Add a widget with <c>w.Add&lt;MyWidget&gt;("myapp-my-widget", o => o.Title("My widget"))</c>; <c>o.Anonymous()</c> lets visitors without a key
/// or a sign-in use it.
/// </summary>
public static class WidgetCatalog
{
    public static void Register(WidgetRegistry w)
    {
        w.AddLibraryWidgets().UseJson(WidgetJson.Default);
        w.Add<ProductCard>("myapp-product", o => o.Title("Product").Group("Catalog")
            .Description("One product with its brand and rate; follows the row a data table of the set Products selects in its group."));
    }
}
