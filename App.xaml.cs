using Microsoft.Extensions.DependencyInjection;
using Plugin.LocalNotification;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Services;
using ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp
{
    public partial class App : Application
    {
		private readonly DatabaseInitializer _databaseInitializer;

		public App(DatabaseInitializer databaseInitializer)
        {
            InitializeComponent();

			_databaseInitializer = databaseInitializer;

			MainPage = new AppShell();
		}

		protected override async void OnStart()
		{
			base.OnStart();
			await _databaseInitializer.InitializeAsync();
		}
	}
}