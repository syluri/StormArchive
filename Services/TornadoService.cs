using System.Net.Http.Json;
using StormArchive.Models;

namespace StormArchive.Services;

public class TornadoService
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://services2.arcgis.com/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    public async Task<OdpowiedzArcGis?> GetTornadoesAsync(int year = 2017)
    {
        var endpoint =
                    $"FiaPA4ga0iQKduv3/ArcGIS/rest/services/Tornadoes_1950_2017_1/FeatureServer/0/query" +
                    $"?where=yr%3D{year}" +
                    $"&outFields=yr,mo,dy,st,mag,len,wid,inj,fat,slat,slon,elat,elon" +
                    $"&f=geojson&resultRecordCount=150";
        
        using var response = await _http.GetAsync(endpoint);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<OdpowiedzArcGis>();
    }
}