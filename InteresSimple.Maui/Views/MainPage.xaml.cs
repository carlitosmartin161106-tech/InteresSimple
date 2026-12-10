using InteresSimple.Maui.ViewModels;

namespace InteresSimple.Maui.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainViewModel();
    }
}