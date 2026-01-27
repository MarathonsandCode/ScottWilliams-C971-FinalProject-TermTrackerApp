using ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Views;

public partial class CourseEditPage : ContentPage
{
	public CourseEditPage(CourseEditViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}