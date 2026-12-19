using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StormArchive.Models;
using StormArchive.Services;

namespace StormArchive.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly TornadoService _service;

    public event Action? DaneZaladowane;
    public MainViewModel(TornadoService service)
    {
        _service = service;
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RefreshCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private string _errorMess = string.Empty;

    [ObservableProperty]
    private int _chosenYear = 2017;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CzyWybranoTornado))]
    [NotifyPropertyChangedFor(nameof(WybranaPorada))]
    private TornadoWlasciwosci? _wybraneTornado;

    public bool CzyWybranoTornado => WybraneTornado is not null;

    public string WybranaPorada => WybraneTornado is null
        ? string.Empty
        : InterpretujSileEf(WybraneTornado.SilaEfInt);

    public ObservableCollection<TornadoWlasciwosci> Tornadoes { get; } = [];
    public ObservableCollection<TornadoWlasciwosci> AllTornadoes { get; } = [];

    [RelayCommand]
    private void LoadMore()
    {
        if (Tornadoes.Count >= AllTornadoes.Count)
            return;

        for (var i = Tornadoes.Count; i < Math.Min(Tornadoes.Count + 5, AllTornadoes.Count); i++)
            Tornadoes.Add(AllTornadoes[i]);
    }
    private bool CanRefresh() => !IsBusy;

    [RelayCommand(CanExecute = nameof(CanRefresh))]
    private async Task Refresh()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            ErrorMess = "Brak połączenia z internetem.";
            return;
        }

        IsBusy = true;
        ErrorMess = string.Empty;

        try
        {
            var dane = await _service.GetTornadoesAsync(ChosenYear);
            Tornadoes.Clear();
            AllTornadoes.Clear();
            WybraneTornado = null;

            if (dane?.Features is not null)
            {
                foreach (var item in dane.Features)
                {
                    if (item.Wlasciwosci is not null)
                    {
                        AllTornadoes.Add(item.Wlasciwosci);
                        Tornadoes.Add(item.Wlasciwosci);
                    }
                }
            }

            while (Tornadoes.Count > 5)
                Tornadoes.RemoveAt(5);
            if (Tornadoes.Count == 0)
            {
                ErrorMess = $"Brak danych o tornadach dla roku {ChosenYear}.";
            }
            DaneZaladowane?.Invoke();
        }
        catch (HttpRequestException)
        {
            ErrorMess = "Błąd serwera ArcGIS podczas pobierania danych.";
        }
        catch (TaskCanceledException)
        {
            ErrorMess = "Przekroczono czas oczekiwania na odpowiedź (Timeout).";
        }
        finally
        {
            IsBusy = false; 
        }
    }

    [ObservableProperty]
    private bool _isRefreshing;

    [RelayCommand]
    private async Task PullToRefresh()
    {
        try
        {
            if (IsBusy)
                return;

            await Refresh();
        }
        finally
        {
            await Task.Yield();
            IsRefreshing = false;
        }
    }

    public static string InterpretujSileEf(int? mag) => mag switch
    {
        0 => "EF0 (105–137 km/h): Lekkie uszkodzenia dachów i gałęzi. Pozostań w budynku z dala od okien.",
        1 => "EF1 (138–178 km/h): Zrywanie dachówek, wybijanie szyb. Zejdź na najniższą kondygnację.",
        2 => "EF2 (179–218 km/h): Poważne zniszczenia domów, wyrywanie drzew z korzeniami. Schronienie w piwnicy obowiązkowe.",
        3 => "EF3 (219–266 km/h): Ciężkie zniszczenia murowanych budynków. Zagrożenie życia – ukryj się w schronie lub łazience bez okien.",
        4 or 5 => "EF4–EF5 (ponad 267 km/h): Zniszczenia katastrofalne. Natychmiast zejdź do podziemnego schronu.",
        _ => "Brak sklasyfikowanej siły w skali EF dla tego zjawiska."
    };
}