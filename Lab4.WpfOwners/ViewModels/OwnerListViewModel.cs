using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Lab2.DataAccess;
using Lab2.DataAccess.Interfaces;

namespace Lab4.WpfOwners.ViewModels
{
    public class OwnerListViewModel : BaseViewModel
    {
        private readonly IOwnerRepository _repository;

        public OwnerListViewModel(IOwnerRepository repository)
        {
            _repository = repository;
            LoadOwnersCommand = new RelayCommand(LoadOwners);
            SelectOwnerCommand = new RelayCommand(LoadCars);
        }

        public ICommand LoadOwnersCommand { get; }
        public ICommand SelectOwnerCommand { get; }

        public ObservableCollection<Owner> Owners { get; } = new();
        public ObservableCollection<Car> Cars { get; } = new();

        private Owner? _selectedOwner;
        public Owner? SelectedOwner
        {
            get => _selectedOwner;
            set => SetProperty(ref _selectedOwner, value);
        }

        private bool _isCollectionEmpty;
        public bool IsCollectionEmpty
        {
            get => _isCollectionEmpty;
            set => SetProperty(ref _isCollectionEmpty, value);
        }

        public void LoadOwners()
        {
            Owners.Clear();
            foreach (var owner in _repository.GetAll())
            {
                Owners.Add(owner);
            }

            IsCollectionEmpty = Owners.Count == 0;
        }

        private void LoadCars()
        {
            Cars.Clear();
            if (SelectedOwner == null)
            {
                return;
            }

            foreach (var car in _repository.GetCarsByOwnerId(SelectedOwner.Id))
            {
                Cars.Add(car);
            }
        }
    }
}
