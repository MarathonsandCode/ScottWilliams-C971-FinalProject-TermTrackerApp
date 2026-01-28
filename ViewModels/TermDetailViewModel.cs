using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Views;


namespace ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels
{
	public partial class TermDetailViewModel : ObservableObject, IQueryAttributable
	{
		private readonly ITermRepository _repo;
		private readonly ICourseRepository _courseRepo;

		public TermDetailViewModel(ITermRepository repo, ICourseRepository courseRepo)
		{
			_repo = repo;
			_courseRepo = courseRepo;

			StartDate = DateTime.Today;
			EndDate = DateTime.Today;
		}


		// Term Properties


		[ObservableProperty]
		private int termId;

		[ObservableProperty]
		private string title;

		[ObservableProperty]
		private DateTime startDate;

		[ObservableProperty]
		private DateTime endDate;

		public bool IsEditing => TermId != 0;
		public bool CanAddCourse => Courses?.Count < 6;



		// Course List


		[ObservableProperty]
		private List<Course> courses;

		[ObservableProperty]
		private Course selectedCourse;

		partial void OnSelectedCourseChanged(Course value)
		{
			if (value != null)
			{
				SelectCourseCommand.Execute(value);
				SelectedCourse = null;
			}
		}


		// Commands

		[RelayCommand]
		private async Task EditTermAsync()
		{

			await Shell.Current.GoToAsync($"{nameof(AddTermPage)}?termId={TermId}");
		}



		[RelayCommand]
		private async Task SaveAsync()
		{
			var term = new Term
			{
				TermID = TermId,
				Title = Title,
				StartDate = StartDate,
				EndDate = EndDate
			};

			await _repo.SaveAsync(term);
			await Shell.Current.GoToAsync("..");
		}

		[RelayCommand]
		private async Task DeleteAsync()
		{
			if (TermId != 0)
				await _repo.DeleteAsync(TermId);

			await Shell.Current.GoToAsync($"//{nameof(TermListPage)}");
		}




		[RelayCommand]
		private async Task SelectCourseAsync(Course course)
		{
			if (course == null)
				return;

			await Shell.Current.GoToAsync($"{nameof(CourseDetailPage)}?courseId={course.CourseId}&termId={TermId}");

		}

		[RelayCommand] 
		private async Task AddCourseAsync() 
		{ 
			await Shell.Current.GoToAsync($"{nameof(CourseEditPage)}?termId={TermId}"); 
		}



		// Navigation

		public void ApplyQueryAttributes(IDictionary<string, object> query)
		{
			_ = LoadAsync(query);
		}

		private async Task LoadAsync(IDictionary<string, object> query)
		{
			if (query.TryGetValue("termId", out var termId))
			{
				TermId = Convert.ToInt32(termId);

				var term = await _repo.GetAsync(TermId);
				if (term != null)
				{
					Title = term.Title;
					StartDate = term.StartDate;
					EndDate = term.EndDate;
				}

				await LoadCoursesAsync();
			}
		}

		public async Task LoadCoursesAsync()
		{
			if (TermId != 0)
			{
				Courses = await _courseRepo.GetCoursesForTermAsync(TermId);
				OnPropertyChanged(nameof(CanAddCourse));
			}
		}

	}
}
