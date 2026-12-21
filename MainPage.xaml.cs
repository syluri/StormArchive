using Mapsui;
using Mapsui.Layers;
using Mapsui.Nts;
using Mapsui.Projections;
using Mapsui.Styles;
using Mapsui.Tiling;
using StormArchive.Models;
using StormArchive.ViewModels;
using MapsuiBrush = Mapsui.Styles.Brush;
using MapsuiColor = Mapsui.Styles.Color;
using NtsCoordinate = NetTopologySuite.Geometries.Coordinate;
using NtsLineString = NetTopologySuite.Geometries.LineString;

namespace StormArchive;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _vm;
    private readonly MemoryLayer _warstwaTornad;
    private bool _mapaWycentrowana;
    private bool _loadMoreTriggered;

    public MainPage(MainViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;

        _warstwaTornad = new MemoryLayer
        {
            Name = "SciezkiTornad",
            Style = null 
        };

        SkonfigurujMape();
    }

    private void SkonfigurujMape()
    {
        Mapa.Map.Layers.Add(OpenStreetMap.CreateTileLayer("StormArchive"));
        Mapa.Map.Layers.Add(_warstwaTornad);
        Mapa.Map.Widgets.Clear();

        Mapa.SizeChanged += OnMapaSizeChanged;
    }
    private void OnMapaSizeChanged(object? sender, EventArgs e)
    {
        if (_mapaWycentrowana || Mapa.Width <= 0 || Mapa.Height <= 0)
            return;

        _mapaWycentrowana = true;
        Mapa.SizeChanged -= OnMapaSizeChanged;

        Dispatcher.Dispatch(WycentrujNaUSA);
    }
    private void WycentrujNaUSA()
    {
        var srodekUSA = SphericalMercator.FromLonLat(new MPoint(-98.5, 39.8));
        Mapa.Map.Navigator.CenterOnAndZoomTo(srodekUSA, 8500);
    }
    private void OnResetMapClicked(object? sender, EventArgs e)
    {
        if (Mapa.Width <= 0 || Mapa.Height <= 0)
            return;

        WycentrujNaUSA();
    }
    private async void OnInterpretacjaTapped(object? sender, Microsoft.Maui.Controls.TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//MeaningPage");
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.DaneZaladowane += RysujTornadaNaMapie;

        if (_vm.Tornadoes.Count == 0 && _vm.RefreshCommand.CanExecute(null))
        {
            _vm.RefreshCommand.Execute(null);
        }
        else
        {
            RysujTornadaNaMapie();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _vm.DaneZaladowane -= RysujTornadaNaMapie;
    }

    private void RysujTornadaNaMapie()
    {
        _loadMoreTriggered = false;
        ListaTornad.RemainingItemsThreshold = 1;
        var obiekty = new List<IFeature>();

        foreach (var t in _vm.AllTornadoes)
        {
            if (!CzyPoprawneWspolrzedne(t.StartLat, t.StartLon))
                continue;

            var kolor = KolorMapsuiDlaEf(t.SilaEfInt);
            var start = SphericalMercator.FromLonLat(new MPoint(t.StartLon!.Value, t.StartLat!.Value));

            bool maTrase =
            CzyPoprawneWspolrzedne(t.KoniecLat, t.KoniecLon) &&
            (Math.Abs(t.StartLat.Value - t.KoniecLat!.Value) > 0.0001 ||
             Math.Abs(t.StartLon.Value - t.KoniecLon!.Value) > 0.0001);

            if (maTrase)
            {
                var koniec = SphericalMercator.FromLonLat(new MPoint(t.KoniecLon!.Value, t.KoniecLat!.Value));
                var linia = new NtsLineString(
                [
                    new NtsCoordinate(start.X, start.Y),
                    new NtsCoordinate(koniec.X, koniec.Y)
                ]);

                for (var i = 0; i < 20; i += 2)
                {
                    var poczatekOdcinka = i / 20d;
                    var koniecOdcinka = (i + 1) / 20d;
                    var odcinek = new NtsLineString(
                    [
                        new NtsCoordinate(
                            start.X + (koniec.X - start.X) * poczatekOdcinka,
                            start.Y + (koniec.Y - start.Y) * poczatekOdcinka),
                        new NtsCoordinate(
                            start.X + (koniec.X - start.X) * koniecOdcinka,
                            start.Y + (koniec.Y - start.Y) * koniecOdcinka)
                    ]);

                    var feature = new GeometryFeature { Geometry = odcinek };
                    feature.Styles.Add(new VectorStyle
                    {
                        Line = new Pen(kolor, 4),
                        Outline = null
                    });
                    obiekty.Add(feature);
                }
            }

            var punkt = new PointFeature(start);
            punkt.Styles.Add(new SymbolStyle
            {
                SymbolScale = 0.35,
                Fill = new MapsuiBrush(kolor),
            });
            obiekty.Add(punkt);
        }

        _warstwaTornad.Features = obiekty;
        _warstwaTornad.DataHasChanged();
        Mapa.Refresh();
    }

    private void OnCollectionViewScrolled(object? sender, ItemsViewScrolledEventArgs e)
    {
        if (e.LastVisibleItemIndex < _vm.Tornadoes.Count - 1 && _loadMoreTriggered)
        {
            _loadMoreTriggered = false;
            ListaTornad.RemainingItemsThreshold = 1;
        }
    }

    private void OnRemainingItemsThresholdReached(object? sender, EventArgs e)
    {
        if (_loadMoreTriggered)
            return;

        _loadMoreTriggered = true;
        ListaTornad.RemainingItemsThreshold = -1;
        _vm.LoadMoreCommand.Execute(null);
    }

    private void OnTornadoSelected(object? sender, Microsoft.Maui.Controls.SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not TornadoWlasciwosci wybrane)
            return;

        _vm.WybraneTornado = wybrane;

        if (Mapa.Width <= 0 || Mapa.Height <= 0)
            return;

        if (!CzyPoprawneWspolrzedne(wybrane.StartLat, wybrane.StartLon))
            return;

        double celLat = wybrane.StartLat!.Value;
        double celLon = wybrane.StartLon!.Value;

        if (CzyPoprawneWspolrzedne(wybrane.KoniecLat, wybrane.KoniecLon))
        {
            celLat = (celLat + wybrane.KoniecLat!.Value) / 2.0;
            celLon = (celLon + wybrane.KoniecLon!.Value) / 2.0;
        }

        var punkt = SphericalMercator.FromLonLat(new MPoint(celLon, celLat));
        Mapa.Map.Navigator.CenterOnAndZoomTo(punkt, 100);

    }

    private static bool CzyPoprawneWspolrzedne(double? lat, double? lon)
    {
        if (!lat.HasValue || !lon.HasValue)
            return false;

        double la = lat.Value;
        double lo = lon.Value;

        return la > -85 && la < 85 &&
               lo > -180 && lo < 180 &&
               (Math.Abs(la) > 0.0001 || Math.Abs(lo) > 0.0001);
    }

    private static MapsuiColor KolorMapsuiDlaEf(int? ef) => ef switch
    {
        0 => MapsuiColor.Green,   // EF0 - zielony
        1 => MapsuiColor.Yellow,  // EF1 - żółty
        2 => MapsuiColor.Orange,  // EF2 - pomarańczowy
        3 => MapsuiColor.Red,     // EF3 - czerwony
        4 => MapsuiColor.Violet,  // EF4 - fioletowy
        5 => MapsuiColor.Indigo,  // EF5 - ciemny fiolet
        _ => MapsuiColor.Gray     // brak oceny EF
    };
}