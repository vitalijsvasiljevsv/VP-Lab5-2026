using Lab5.OwnerCarsData.Models;
using Lab5.OwnerCarsMAUI.ViewModels;

namespace Lab5.OwnerCarsMAUI;

[QueryProperty(nameof(Owner), "Owner")]
public partial class CarsPage : ContentPage
{
    private readonly CarsPageViewModel _viewModel;

    public CarsPage(CarsPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    public Owner? Owner
    {
        get => _viewModel.Owner;
        set => _viewModel.Owner = value;
    }
}
