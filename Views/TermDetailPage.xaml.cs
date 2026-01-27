using ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Views;

public partial class TermDetailPage : ContentPage
{
	public TermDetailPage(TermDetailViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		if (BindingContext is TermDetailViewModel vm)
		{
			await vm.LoadCoursesAsync();
		}
	}

}