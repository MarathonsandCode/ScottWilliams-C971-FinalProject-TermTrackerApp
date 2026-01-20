using ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Views;

public partial class TermListPage : ContentPage
{
    public TermListPage(TermListViewModel vm)
    { 
        InitializeComponent(); 
        BindingContext = vm;
    }
    protected override async void OnAppearing() 
    { 
        base.OnAppearing(); 
        if (BindingContext is TermListViewModel vm) 
            await vm.RefreshAsync();
    }
}