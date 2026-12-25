using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Lab5.OwnerCarsData.Interfaces;
using Lab5.OwnerCarsData.Models;

namespace Lab5.OwnerCarsMAUI.ViewModels;

public class MainPageViewModel : ViewModelBase
{
    private readonly IOwnerDataRepository _repository;

    public MainPageViewModel(IOwnerDataRepository repository)
    {
        _repository = repository;
        LoadCommand = new AsyncRelayCommand(LoadDataAsync);
        SearchCommand = new AsyncRelayCommand(SearchAsync);
        ShowDetailsCommand = new AsyncRelayCommand(ShowDetailsAsync);
        LoadCommand.Execute(null);
    }

    public IAsyncRelayCommand LoadCommand { get; }
    public IAsyncRelayCommand SearchCommand { get; }
    public IAsyncRelayCommand ShowDetailsCommand { get; }

    public ObservableCollection<Owner> Owners { get; } = new();

    private string _title = "Ielādē...";
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    private Owner? _selectedOwner;
    public Owner? SelectedOwner
    {
        get => _selectedOwner;
        set => SetProperty(ref _selectedOwner, value);
    }

    private string? _searchNumber;
    public string? SearchNumber
    {
        get => _searchNumber;
        set => SetProperty(ref _searchNumber, value);
    }

    private string? _searchName;
    public string? SearchName
    {
        get => _searchName;
        set => SetProperty(ref _searchName, value);
    }

    private string? _searchSurname;
    public string? SearchSurname
    {
        get => _searchSurname;
        set => SetProperty(ref _searchSurname, value);
    }

    private async Task LoadDataAsync()
    {
        SearchNumber = SearchName = SearchSurname = null;
        await RunQueryAsync(_repository.GetListAsync);
    }

    private async Task SearchAsync()
    {
        await RunQueryAsync(() => _repository.SearchAsync(SearchNumber, SearchName, SearchSurname));
    }

    private async Task RunQueryAsync(Func<Task<Owner[]>> query)
    {
        IsBusy = true;
        ErrorMessage = null;
        Title = "Ielādē...";
        try
        {
            var data = await query();
            Owners.Clear();
            foreach (var owner in data)
            {
                Owners.Add(owner);
            }

            Title = $"Īpašnieku skaits: {Owners.Count}";
        }
        catch (Exception ex)
        {
            Title = "Dati nav ielādēti";
            ErrorMessage = $"Neizdevās ielādēt datus: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ShowDetailsAsync()
    {
        if (SelectedOwner == null)
        {
            return;
        }

        var parameters = new ShellNavigationQueryParameters
        {
            { "Owner", SelectedOwner }
        };
        await Shell.Current.GoToAsync("//CarsPage", parameters);
        SelectedOwner = null;
    }
}
