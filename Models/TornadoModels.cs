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
    [property: JsonPropertyName("mag")] double? SilaEf,
    [property: JsonPropertyName("len")] double? DlugoscMil,
    [property: JsonPropertyName("wid")] double? SzerokoscJardow,
    [property: JsonPropertyName("inj")] int? Ranni,
    [property: JsonPropertyName("fat")] int? Ofiary,
    [property: JsonPropertyName("slat")] double? StartLat,
    [property: JsonPropertyName("slon")] double? StartLon,
    [property: JsonPropertyName("elat")] double? KoniecLat,
    [property: JsonPropertyName("elon")] double? KoniecLon

)
{
    public int? SilaEfInt => SilaEf.HasValue ? (int)Math.Round(SilaEf.Value) : null;

    public string SilaTekst => SilaEfInt is >= 0 and <= 5 ? $"EF{SilaEfInt}" : "EF?";

    public string DataTekst => Rok.HasValue && Miesiac.HasValue && Dzien.HasValue
        ? $"{(int)Rok:D4}-{(int)Miesiac:D2}-{(int)Dzien:D2}"
        : "Brak daty";

    public Color KolorEfMaui => SilaEfInt switch
    {
        0 => Colors.LimeGreen,
        1 => Colors.Gold,
        2 => Colors.DarkOrange,
        3 => Colors.OrangeRed,
        4 => Colors.Crimson,
        5 => Colors.Purple,
        _ => Colors.Gray
    };

    public bool MaRannych => Ranni is > 0;
    public bool MaOfiary => Ofiary is > 0;
}

