using System;
using System.Collections.Generic;
using System.Text;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetCoursesForTermAsync(int termId);
        Task<Course> GetCourseAsync(int courseId);
        Task<int> SaveCourseAsync(Course course);
		Task<int> DeleteCourseAsync(int courseId);
		Task<List<Course>> GetAllCoursesAsync();
	}
}
