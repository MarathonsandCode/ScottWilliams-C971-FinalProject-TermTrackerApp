using ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Views;


public partial class AddTermPage : ContentPage
{
	public AddTermPage(AddTermViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}