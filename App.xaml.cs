using Microsoft.Extensions.DependencyInjection;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}