using ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Views;

public partial class AssessmentDetailPage : ContentPage
{
	public AssessmentDetailPage(AssessmentDetailViewModel vm) 
	{ 
		InitializeComponent(); 
		BindingContext = vm; 
	}
}