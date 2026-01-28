using Plugin.LocalNotification;
using ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Views;

public partial class CourseDetailPage : ContentPage
{
	public CourseDetailPage(CourseDetailViewModel vm) 
	{ 
		InitializeComponent(); 
		BindingContext = vm; 
	}
	protected override async void OnAppearing() 
	{ 
		base.OnAppearing(); 
		if (BindingContext is CourseDetailViewModel vm) 
			await vm.RefreshAssessmentsAsync(); 
	}
}