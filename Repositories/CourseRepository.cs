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
                .Where(c => c.CourseTermId == termId)
                .ToListAsync();
        }

        public Task<Course> GetCourseAsync(int courseId)
        {
            return _database.Connection
                .Table<Course>()
                .Where(c => c.CourseId == courseId)
                .FirstOrDefaultAsync();
        }

		public Task<List<Course>> GetAllCoursesAsync()
		{
			return _database.Connection.Table<Course>().ToListAsync();
		}

		public async Task<int> SaveCourseAsync(Course course)
        {
            if (course.CourseId != 0)
            {
				await _database.Connection.UpdateAsync(course);
				return course.CourseId;
			}
            else
            {
				var id = await _database.Connection.InsertAsync(course);
				return id;

			}
		}

		public Task<int> DeleteCourseAsync(int courseId)
		{
			return _database.Connection.DeleteAsync<Course>(courseId);
		}

	}
}
