using Plugin.LocalNotification;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Services;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Views;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp;

public partial class AppShell : Shell
{
	public AppShell()
    {
        InitializeComponent();

		Routing.RegisterRoute(nameof(TermDetailPage), typeof(TermDetailPage));
		Routing.RegisterRoute(nameof(AddTermPage), typeof(AddTermPage));

		Routing.RegisterRoute(nameof(CourseDetailPage), typeof(CourseDetailPage));
		Routing.RegisterRoute(nameof(CourseEditPage), typeof(CourseEditPage));

		Routing.RegisterRoute(nameof(AssessmentDetailPage), typeof(AssessmentDetailPage));
		Routing.RegisterRoute(nameof(AssessmentEditPage), typeof(AssessmentEditPage));
	}

}

