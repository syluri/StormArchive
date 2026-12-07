using System.Text.Json.Serialization;

namespace StormArchive.Models;

public record OdpowiedzArcGis(
    [property: JsonPropertyName("features")] List<TornadoFeature>? Features
);

public record TornadoFeature(
    [property: JsonPropertyName("properties")] TornadoWlasciwosci? Wlasciwosci
);

public record TornadoWlasciwosci(
    [property: JsonPropertyName("yr")] int? Rok,
    [property: JsonPropertyName("mo")] int? Miesiac,
    [property: JsonPropertyName("dy")] int? Dzien,
    [property: JsonPropertyName("st")] string? Stan,
    [property: JsonPropertyName("mag")] int? SilaEf,
    [property: JsonPropertyName("len")] double? DlugoscMil,
    [property: JsonPropertyName("wid")] double? SzerokoscJardow,
    [property: JsonPropertyName("inj")] int? Ranni,
    [property: JsonPropertyName("fat")] int? Ofiary
);