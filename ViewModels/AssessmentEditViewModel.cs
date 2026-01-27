using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Plugin.LocalNotification;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Views;
using System;
using System.Collections.Generic;
using System.Text;



namespace ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels
{
    public partial class AssessmentEditViewModel : ObservableObject, IQueryAttributable
	{
        private readonly IAssessmentRepository _repo;
        public AssessmentEditViewModel(IAssessmentRepository repo)
        {
            _repo = repo;
            DueDate = DateTime.Today;
        }
        // Properties
        [ObservableProperty]
        private int assessmentId;

        [ObservableProperty]
        private int courseId;

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private string type;

        [ObservableProperty]
        private DateTime dueDate;

        [ObservableProperty]
        private bool notificationsEnabled;

        public bool IsEditing => AssessmentId != 0;

        partial void OnAssessmentIdChanged(int value)
        {
            OnPropertyChanged(nameof(IsEditing));
		}

        public List<string> AssessmentTypes { get; } = new()
        {
            "Objective",
            "Performance"
        };

        //Commands
        [RelayCommand]
        private async Task SaveAsync()
        {
            var existing = await _repo.GetAssessmentsForCourseAsync(CourseId);
            if (AssessmentId == 0 && existing.Count >= 2)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Limit Reached", 
                    "Each course can have a maximum of two assessments.", 
                    "OK");
                return;
			}

            var assessment = new Assessment
            {
                AssessmentId = AssessmentId,
                CourseId = CourseId,
                Title = Title,
                Type = Type,
                DueDate = DueDate,
                NotificationsEnabled = NotificationsEnabled
            };

            AssessmentId = await _repo.SaveAssessmentAsync(assessment);

            if(NotificationsEnabled)
            {
                var request = new NotificationRequest
                {
                    NotificationId = AssessmentId,
                    Title = $"{Type} Assessment Due",
                    Description = $"{Title} is due today.",
                    Schedule =
                    {
                        NotifyTime = DueDate
                    }
                };

                await LocalNotificationCenter.Current.Show(request);
			}
            else
            {
                LocalNotificationCenter.Current.Cancel(AssessmentId);
            }



            await Shell.Current.GoToAsync("..");
		}

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (AssessmentId == 0)
                return;

            var confirm = await Shell.Current.DisplayAlertAsync(
                "Delete Assessment",
                "Are you sure you want to delete this assessment?",
                "Delete",
				"Cancel");
            
            if(!confirm)
                return;

            var rows = await _repo.DeleteAssessmentAsync(AssessmentId);

            if (rows == 0)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    "The assessment could not be deleted.",
                    "OK");
                return;
            }

			LocalNotificationCenter.Current.Cancel(AssessmentId);
			await Shell.Current.Navigation.PopAsync();
			await Shell.Current.Navigation.PopAsync();
			//await Shell.Current.GoToAsync($"{nameof(CourseDetailPage)}?courseId={CourseId}");
		}


        //Navigation

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            _ = LoadAsync(query);
		}

        private async Task LoadAsync(IDictionary<string, object> query)
        {
            if (query.TryGetValue("courseId", out var cId))
            {
                CourseId = Convert.ToInt32(cId);
            }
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
                }
            }
        }
	}
}
