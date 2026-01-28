using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Services
{
    public interface IAppNotificationService
    {
		Task ScheduleCourseNotificationsAsync(Course course); 
		Task CancelCourseNotificationsAsync(int courseId); 
		Task ScheduleAssessmentNotificationsAsync(Assessment assessment); 
		Task CancelAssessmentNotificationsAsync(int assessmentId);
	}
}
