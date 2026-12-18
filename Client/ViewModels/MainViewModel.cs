using Client.Factories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class MainViewModel : ViewModelBase
{

    private readonly PageVeiwFactory? _pageViewFactory;

    [ObservableProperty]
    public partial ViewModelBase CurrentView  {get; set;} = new();


    public MainViewModel(PageVeiwFactory pageVeiwFactory)
    {
        _pageViewFactory = pageVeiwFactory;
      //  GoToSupplier();

    }

    [RelayCommand]
    private void GoToSupplier() => CurrentView =_pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Supplier);

    [RelayCommand]
    private void GoToIngredients() => CurrentView =_pageViewFactory!.LoadPageViewModel(Enums.PageViewEnum.Ingredients);

}
