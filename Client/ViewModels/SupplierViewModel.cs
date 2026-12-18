using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input; 
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Infrasturcture.Interface;

namespace Client.ViewModels;

public partial class SupplierViewModel : ViewModelBase
{
    private readonly ISupplierRepo? _supplierRepo;

    private readonly MainViewModel? _mainViewModel;


    [ObservableProperty]
    public partial ObservableCollection<Supplier> Suppliers { get; set; } =[];

    public SupplierViewModel(ISupplierRepo repo, MainViewModel mainViewModel)
    {
       _mainViewModel = mainViewModel;
       _supplierRepo = repo; 
    }

    [RelayCommand]
    private async Task LoadSuppliers()
    {
        
        if(_supplierRepo is not null)
        {

                Suppliers = new ObservableCollection<Supplier>(await _supplierRepo.ListAllAsync());

        }

    }

}