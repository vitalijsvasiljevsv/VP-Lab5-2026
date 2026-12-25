using Lab5.OwnerCarsMAUI.ViewModels;

namespace Lab5.OwnerCarsMAUI;

public partial class MainPage : ContentPage
{
    public MainPage(MainPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
