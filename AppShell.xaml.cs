using ScottWilliams_C971_FinalProject_TermTrackerApp.Views;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(TermDetailPage), typeof(TermDetailPage));
		Routing.RegisterRoute(nameof(CourseDetailPage), typeof(CourseDetailPage));

	}
}

