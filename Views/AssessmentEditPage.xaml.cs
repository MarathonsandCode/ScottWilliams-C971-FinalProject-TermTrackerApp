using ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Views;

public partial class AssessmentEditPage : ContentPage
{
	public AssessmentEditPage(AssessmentEditViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}