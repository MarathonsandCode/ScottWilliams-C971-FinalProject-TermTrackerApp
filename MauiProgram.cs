using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;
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
				.UseLocalNotification()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });


			// Services 
			builder.Services.AddSingleton<AppDatabase>();
			builder.Services.AddSingleton<IAppNotificationService, AppNotificationService>();
			builder.Services.AddSingleton<DatabaseInitializer>();


			// Repositories 
			builder.Services.AddSingleton<ITermRepository, TermRepository>();
            builder.Services.AddSingleton<ICourseRepository, CourseRepository>();
			builder.Services.AddSingleton<IAssessmentRepository, AssessmentRepository>();

			// ViewModels 
			builder.Services.AddTransient<TermListViewModel>();
            builder.Services.AddTransient<TermDetailViewModel>();
			builder.Services.AddTransient<AddTermViewModel>();

            builder.Services.AddTransient<CourseDetailViewModel>();
			builder.Services.AddTransient<CourseEditViewModel>();

			builder.Services.AddTransient<AssessmentDetailViewModel>();
			builder.Services.AddTransient<AssessmentEditViewModel>();

			// Views 
			builder.Services.AddTransient<TermListPage>();
            builder.Services.AddTransient<TermDetailPage>();
			builder.Services.AddTransient<AddTermPage>();

            builder.Services.AddTransient<CourseDetailPage>();
			builder.Services.AddTransient<CourseEditPage>();

			builder.Services.AddTransient<AssessmentDetailPage>();
			builder.Services.AddTransient<AssessmentEditPage>();


#if DEBUG
			builder.Logging.AddDebug();
#endif
			return builder.Build();
        }
    }
}
