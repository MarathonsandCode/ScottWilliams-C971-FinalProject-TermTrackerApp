using Plugin.LocalNotification;
using Plugin.LocalNotification.AndroidOption;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;



namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Services
{
	public class AppNotificationService : IAppNotificationService
	{
		private const int CourseStartOffset = 100; 
		private const int CourseEndOffset = 200; 
		private const int AssessmentDueOffset = 300;

		public async Task ScheduleCourseNotificationsAsync(Course course) 
		{ 
			if (course.NotifyOnStart) 
				await ScheduleDateNotification(
					course.CourseId * CourseStartOffset, 
					$"{course.Title} starts today", 
					$"{course.Title} begins on {course.StartDate:d}", 
					course.StartDate); 
			
			if (course.NotifyOnEnd) 
				await ScheduleDateNotification(
					course.CourseId * CourseEndOffset, 
					$"{course.Title} ends today", 
					$"{course.Title} ends on {course.EndDate:d}", 
					course.EndDate); 
		}

		public Task CancelCourseNotificationsAsync(int courseId) 
		{ 
			LocalNotificationCenter.Current.Cancel(courseId * CourseStartOffset); 
			LocalNotificationCenter.Current.Cancel(courseId * CourseEndOffset); 
			return Task.CompletedTask; 
		}

		public async Task ScheduleAssessmentNotificationsAsync(Assessment assessment)
		{
			if (assessment.NotifyOnEnd)
			{
				await ScheduleDateNotification(
					assessment.AssessmentId * AssessmentDueOffset,
					$"{assessment.Title} is due today",
					$"{assessment.Title} is due on {assessment.DueDate:d}",
					assessment.DueDate);
			}

			if (assessment.NotifyOnStart)
			{
				await ScheduleDateNotification(
					assessment.AssessmentId * AssessmentDueOffset,
					$"{assessment.Title} is starting today",
					$"{assessment.Title} Begins on {assessment.StartDate:d}",
					assessment.StartDate);
			}
		}

		public Task CancelAssessmentNotificationsAsync(int assessmentId)
		{
			LocalNotificationCenter.Current.Cancel(assessmentId * AssessmentDueOffset);
			return Task.CompletedTask;
		}

		private async Task ScheduleDateNotification(int id, string title, string description, DateTime date)
		{
			var notifyTime = date.Date == DateTime.Today
				? DateTime.Now.AddSeconds(1) 
				: date;
			
			var request = new NotificationRequest
			{
				NotificationId = id,
				Title = title,
				Description = description,
				Schedule = new NotificationRequestSchedule
				{
					NotifyTime = notifyTime
				},
			};
			await LocalNotificationCenter.Current.Show(request);
		}
	}
}
