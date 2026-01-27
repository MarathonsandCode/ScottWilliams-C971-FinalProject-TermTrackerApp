using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Views;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels
{
	public partial class AssessmentDetailViewModel : ObservableObject, IQueryAttributable 
	{ 
		private readonly IAssessmentRepository _repo; 

		public AssessmentDetailViewModel(IAssessmentRepository repo) 
		{ 
			_repo = repo; 
		} 
		[ObservableProperty] 
		private int assessmentId;
		
		[ObservableProperty] 
		private string title; 

		[ObservableProperty] 
		private string type; 
		
		[ObservableProperty] 
		private DateTime dueDate; 
		
		[ObservableProperty] 
		private bool notificationsEnabled;

		[ObservableProperty]
		private int courseId;


		public string NotificationStatus => NotificationsEnabled ? "Enabled" : "Disabled"; 
		
		[RelayCommand] 
		private async Task EditAssessmentAsync() 
		{
			await Shell.Current.GoToAsync($"{nameof(AssessmentEditPage)}?assessmentId={AssessmentId}&courseId={CourseId}");
		} 
		
		public void ApplyQueryAttributes(IDictionary<string, object> query) 
		{ 
			_ = LoadAsync(query); 
		} 
		
		private async Task LoadAsync(IDictionary<string, object> query) 
		{ 
			if (query.TryGetValue("assessmentId", out var aId)) 
			{ 
				AssessmentId = Convert.ToInt32(aId); 
				var assessment = await _repo.GetAssessmentAsync(AssessmentId); 

				if (assessment != null) 
				{ 
					Title = assessment.Title; 
					Type = assessment.Type; 
					DueDate = assessment.DueDate; 
					NotificationsEnabled = assessment.NotificationsEnabled;

					CourseId = assessment.CourseId;
				} 
			} 
		} 
	}
}
