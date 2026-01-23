using ScottWilliams_C971_FinalProject_TermTrackerApp.Services;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDatabase _database;

        public CourseRepository(AppDatabase database)
        {
            _database = database;
        }

        public Task<List<Course>> GetCoursesForTermAsync(int termId)
        {
            return _database.Connection.
                Table<Course>()
                .Where(c => c.TermId == termId)
                .ToListAsync();
        }

        public Task<Course> GetCourseAsync(int courseId)
        {
            return _database.Connection
                .Table<Course>()
                .Where(c => c.CourseId == courseId)
                .FirstOrDefaultAsync();
        }

        public Task<int> SaveCourseAsync(Course course)
        {
            if (course.CourseId != 0)
            {
                return _database.Connection.UpdateAsync(course);
            }
            else
            {
                return _database.Connection.InsertAsync(course);
            }
        }

		public Task<int> DeleteCourseAsync(int courseId)
		{
			return _database.Connection.DeleteAsync<Course>(courseId);
		}

	}
}
