using System.Configuration;
using System.Windows;
using Lab2.DataAccess;
using Lab2.DataAccess.Interfaces;
using Lab2.DataAccess.Services;
using Lab4.WpfOwners.ViewModels;

namespace Lab4.WpfOwners;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var dbContext = new CarDbContext();
        IOwnerRepository repository = new OwnerRepositoryService(dbContext);
        var viewModel = new OwnerListViewModel(repository);
        var window = new MainWindow { DataContext = viewModel };
        window.Show();
        viewModel.LoadOwners();
    }
}

