using StormArchive.ViewModels;

namespace StormArchive;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _vm;

    public MainPage(MainViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_vm.Tornadoes.Count == 0 && _vm.RefreshCommand.CanExecute(null))
        {
            _vm.RefreshCommand.Execute(null);
        }
    }
}