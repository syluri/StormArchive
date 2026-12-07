using System.Net.Http.Json;
using StormArchive.Models;

namespace StormArchive.Services;

public class TornadoService
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://services.arcgis.com/"),
        Timeout = TimeSpan.FromSeconds(10)
    };

    public async Task<OdpowiedzArcGis?> PobierzAsync(int rok = 2023)
    {
        var endpoint = $"jIL9msH9OI208GCb/arcgis/rest/services/Historic_Tornado_Tracks/FeatureServer/0/query?where=yr%3D{rok}&outFields=yr,mo,dy,st,mag,len,wid,inj,fat&f=geojson&resultRecordCount=30";
        return await _http.GetFromJsonAsync<OdpowiedzArcGis>(endpoint);
    }
}