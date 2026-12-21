using System.Text.Json;
using System.Text.Json.Serialization;
using MyApp.Contracts.Catalog;

namespace MyApp.Widgets.Components;

/// <summary>
/// The JSON of the app's widgets (events, JSON attributes, answers of the api), source generated so it survives trimming in the widgets app.
/// Add a <c>[JsonSerializable]</c> line per type.
/// </summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(ProductDto))]
public sealed partial class WidgetJson : JsonSerializerContext;
