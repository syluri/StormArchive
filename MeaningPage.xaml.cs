using StormArchive.ViewModels;

namespace StormArchive;

public partial class MeaningPage : ContentPage
{
    public MeaningPage(MainViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}