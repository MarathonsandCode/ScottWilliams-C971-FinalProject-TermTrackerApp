using Microsoft.Extensions.Logging;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Services;
using ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Views;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Services 
            builder.Services.AddSingleton<AppDatabase>();

            // Repositories 
            builder.Services.AddSingleton<ITermRepository, TermRepository>();
            builder.Services.AddSingleton<ICourseRepository, CourseRepository>();

            // ViewModels 
            builder.Services.AddTransient<TermListViewModel>();
            builder.Services.AddTransient<TermDetailViewModel>();
            builder.Services.AddTransient<CourseDetailViewModel>();

            // Views 
            builder.Services.AddTransient<TermListPage>();
            builder.Services.AddTransient<TermDetailPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
