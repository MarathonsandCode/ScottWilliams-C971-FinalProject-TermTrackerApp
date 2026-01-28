using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Plugin.LocalNotification;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Services;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels
{
	public partial class CourseDetailViewModel : ObservableObject, IQueryAttributable 
	{ 
		private readonly ICourseRepository _repo; 
		private readonly IAssessmentRepository _assessmentRepo;
		private readonly IAppNotificationService _appNotificationService;
		public CourseDetailViewModel(ICourseRepository repo, IAssessmentRepository assessmentRepo, IAppNotificationService appNotificationService) 
		{ 
			_repo = repo; 
			_assessmentRepo = assessmentRepo;
			_appNotificationService = appNotificationService;
		} 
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

		[ObservableProperty] 
		private List<Assessment> assessments; 

		[ObservableProperty]
		private Assessment selectedAssessment;

		[RelayCommand]
		private async Task SelectAssessmentAsync(Assessment assessment)
		{
			if (assessment == null) return;

			await Shell.Current.GoToAsync(
				$"{nameof(AssessmentDetailPage)}?assessmentId={assessment.AssessmentId}");
		}

		partial void OnSelectedAssessmentChanged(Assessment value)
		{
			if (value != null)
			{
				SelectAssessmentCommand.Execute(value);
				SelectedAssessment = null;
			}
		}

		[RelayCommand]
		private async Task ShareNotesAsync()
		{
			if (string.IsNullOrWhiteSpace(Notes))
			{
				await Shell.Current.DisplayAlertAsync("No Notes", "There are no notes to share.", "OK");
				return;
			}

			await Share.Default.RequestAsync(new ShareTextRequest
			{
				Text = Notes,
				Title = "Share Course Notes"
			});
		}


		[RelayCommand] 
		private async Task EditCourseAsync() 
		{
			await Shell.Current.GoToAsync($"{nameof(CourseEditPage)}?courseId={CourseId}&termId={CourseTermId}");
		}

		[RelayCommand] 
		private async Task AddAssessmentAsync() 
		{
			await Shell.Current.GoToAsync($"{nameof(AssessmentEditPage)}?courseId={CourseId}&courseEnd={EndDate:o}");

		}

		public void ApplyQueryAttributes(IDictionary<string, object> query) 
		{ 
			_ = LoadAsync(query); 
		} 
		
		private async Task LoadAsync(IDictionary<string, object> query) 
		{ 
			if (query.TryGetValue("courseId", out var cId)) 
			{ 
				CourseId = Convert.ToInt32(cId); 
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
					NotifyOnStart = course.NotifyOnStart; 
					NotifyOnEnd = course.NotifyOnEnd;
					CourseTermId = course.CourseTermId;

				}
				Assessments = await _assessmentRepo.GetAssessmentsForCourseAsync(CourseId); 
			} 
		}

		public async Task RefreshAssessmentsAsync() 
		{ 
			if (CourseId != 0) 
				Assessments = await _assessmentRepo.GetAssessmentsForCourseAsync(CourseId); 
		}
	}
}
