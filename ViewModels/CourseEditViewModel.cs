
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Plugin.LocalNotification;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Services;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Views;



namespace ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels
{
    public partial class CourseEditViewModel : ObservableObject, IQueryAttributable
    {
        private readonly ICourseRepository _repo;
		private readonly IAppNotificationService _appNotificationService;


		public CourseEditViewModel(ICourseRepository repo, IAssessmentRepository assessmentRepo, IAppNotificationService appNotificationService)
        {
            _repo = repo;
			_appNotificationService = appNotificationService;

			if (StartDate == default)
				StartDate = DateTime.Today;

			if (EndDate == default)
				EndDate = DateTime.Today.AddMonths(1);

		}

		// Properties
		[ObservableProperty]
        private int courseId;

        [ObservableProperty]
        private int courseTermId;

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private DateTime startDate;

        [ObservableProperty]
        private DateTime endDate;

        [ObservableProperty]
        private string status;

        [ObservableProperty]
        private string instructorName;

        [ObservableProperty]
        private string instructorPhone;

        [ObservableProperty]
        private string instructorEmail;

        [ObservableProperty]
        private string notes;

		[ObservableProperty]
		private bool notifyOnStart;

		[ObservableProperty]
		private bool notifyOnEnd;




		public bool IsEditing => CourseId != 0;

		partial void OnCourseIdChanged(int value)
		{
			OnPropertyChanged(nameof(IsEditing));
		}

		public List<string> StatusOptions { get; } = new()
        {
	        "In Progress",
	        "Completed",
	        "Dropped",
	        "Plan to Take"
        };

		// COMMANDS
		[RelayCommand]
        private async Task SaveAsync()
        {
			// Validation 
			if (string.IsNullOrWhiteSpace(InstructorName))
			{
				await Shell.Current.DisplayAlertAsync("Validation Error", "Instructor name is required.", "OK");
				return;
			}

			if (string.IsNullOrWhiteSpace(InstructorPhone))
			{
				await Shell.Current.DisplayAlertAsync("Validation Error", "Instructor phone is required.", "OK");
				return;
			}

			if (string.IsNullOrWhiteSpace(InstructorEmail) || !InstructorEmail.Contains("@"))
			{
				await Shell.Current.DisplayAlertAsync("Validation Error", "A valid instructor email is required.", "OK");
				return;
			}

			var course = new Course
			{
				CourseId = CourseId,
				CourseTermId = CourseTermId,
				Title = Title,
				StartDate = StartDate,
				EndDate = EndDate,
				Status = Status,
				InstructorName = InstructorName,
				InstructorPhone = InstructorPhone,
				InstructorEmail = InstructorEmail,
				Notes = Notes,
				NotifyOnStart = NotifyOnStart, 
				NotifyOnEnd = NotifyOnEnd
			};
			CourseId = await _repo.SaveCourseAsync(course);
			course.CourseId = CourseId;
			await _appNotificationService.ScheduleCourseNotificationsAsync(course);
			await Shell.Current.GoToAsync("..");
        }

		[RelayCommand]
		private async Task DeleteAsync()
		{
			if (CourseId == 0)
				return;

			var confirm = await Shell.Current.DisplayAlertAsync(
				"Delete Course",
				"Are you sure you want to delete this course?",
				"Delete",
				"Cancel");

			if (!confirm)
				return;

			var rowsDeleted = await _repo.DeleteCourseAsync(CourseId);
			await _appNotificationService.CancelCourseNotificationsAsync(CourseId);



			if (rowsDeleted == 0)
			{
				await Shell.Current.DisplayAlertAsync(
					"Error",
					"Delete failed.",
					"OK");
				return;
			}
			await Shell.Current.Navigation.PopAsync();
			await Shell.Current.Navigation.PopAsync();
			//await Shell.Current.GoToAsync($"{nameof(TermDetailPage)}?termId={TermId}");
		}


		// NAVIGATION

		public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            _ = LoadAsync(query);
        }

        private async Task LoadAsync(IDictionary<string, object> query)
        {

            if (query.TryGetValue("courseId", out var courseId) && Convert.ToInt32(courseId) != 0)
            {
                CourseId = Convert.ToInt32(courseId);

                var course = await _repo.GetCourseAsync(CourseId);

                if (course != null)
                {
                    Title = course.Title;
                    StartDate = course.StartDate;
                    EndDate = course.EndDate;
					NotifyOnStart = course.NotifyOnStart;
					NotifyOnEnd = course.NotifyOnEnd;
					Status = course.Status;
                    InstructorName = course.InstructorName;
                    InstructorPhone = course.InstructorPhone;
                    InstructorEmail = course.InstructorEmail;
                    Notes = course.Notes;
				}
			}

            if (query.TryGetValue("termId", out var tId))
                CourseTermId = Convert.ToInt32(tId);
        }
    }
}
