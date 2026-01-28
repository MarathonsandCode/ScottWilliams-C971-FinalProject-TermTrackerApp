using Microsoft.Extensions.DependencyInjection;
using Plugin.LocalNotification;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Services;
using ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp
{
    public partial class App : Application
    {
		public App()
        {
            InitializeComponent();
			MainPage = new AppShell();
		}
	}
}