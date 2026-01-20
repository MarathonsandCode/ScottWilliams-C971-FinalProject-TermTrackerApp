using Microsoft.Extensions.DependencyInjection;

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