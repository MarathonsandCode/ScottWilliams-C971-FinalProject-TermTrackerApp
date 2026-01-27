
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Views;



namespace ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels
{
    public partial class CourseEditViewModel : ObservableObject, IQueryAttributable
    {
        private readonly ICourseRepository _repo;


		public CourseEditViewModel(ICourseRepository repo, IAssessmentRepository assessmentRepo)
        {
            _repo = repo;

			if (StartDate == default)
				StartDate = DateTime.Today;

			if (EndDate == default)
				EndDate = DateTime.Today;

		}

		// Properties
		[ObservableProperty]
        private int courseId;

        [ObservableProperty]
        private int termId;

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
            var course = new Course
            {
                CourseId = CourseId,
                TermId = TermId,
                Title = Title,
                StartDate = StartDate,
                EndDate = EndDate,
                Status = Status,
                InstructorName = InstructorName,
                InstructorPhone = InstructorPhone,
                InstructorEmail = InstructorEmail,
                Notes = Notes
            };
            CourseId = await _repo.SaveCourseAsync(course);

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
                    Status = course.Status;
                    InstructorName = course.InstructorName;
                    InstructorPhone = course.InstructorPhone;
                    InstructorEmail = course.InstructorEmail;
                    Notes = course.Notes;
				}
			}

            if (query.TryGetValue("termId", out var tId))
                TermId = Convert.ToInt32(tId);
        }
    }
}
