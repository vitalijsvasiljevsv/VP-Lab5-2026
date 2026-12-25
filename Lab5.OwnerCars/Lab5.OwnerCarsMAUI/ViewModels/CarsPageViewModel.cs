using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Lab5.OwnerCarsData.Interfaces;
using Lab5.OwnerCarsData.Models;

namespace Lab5.OwnerCarsMAUI.ViewModels;

public class CarsPageViewModel : ViewModelBase
{
    private readonly IOwnerDataRepository _repository;

    public CarsPageViewModel(IOwnerDataRepository repository)
    {
        _repository = repository;
        LoadCarsCommand = new AsyncRelayCommand(LoadCarsAsync);
    }

    public IAsyncRelayCommand LoadCarsCommand { get; }
    public ObservableCollection<Car> Cars { get; } = new();

    private Owner? _owner;
    public Owner? Owner
    {
        get => _owner;
        set
        {
            if (SetProperty(ref _owner, value))
            {
                LoadCarsCommand.Execute(null);
            }
        }
    }

    private async Task LoadCarsAsync()
    {
        Cars.Clear();
        if (Owner == null)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        try
        {
            foreach (var car in await _repository.GetCarsAsync(Owner.Id))
            {
                Cars.Add(car);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Neizdevās ielādēt automašīnas: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
