using ScottWilliams_C971_FinalProject_TermTrackerApp.Services;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;


namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories
{
    public class AssessmentRepository : IAssessmentRepository
    {
        private readonly AppDatabase _database;

        public AssessmentRepository(AppDatabase database)
        {
            _database = database;
		}

        public Task<List<Assessment>> GetAssessmentsForCourseAsync(int courseId)
        {
            return _database.Connection.
                Table<Assessment>()
                .Where(a => a.CourseId == courseId)
                .ToListAsync();
		}

        public Task<Assessment> GetAssessmentAsync(int assessmentId)
        {
            return _database.Connection.
                Table<Assessment>()
                .Where(a => a.AssessmentId == assessmentId)
                .FirstOrDefaultAsync();
		}

		public Task<List<Assessment>> GetAllAssessmentsAsync()
		{
			return _database.Connection.Table<Assessment>().ToListAsync();
		}

		public async Task<int> SaveAssessmentAsync(Assessment assessment)
        {
            if (assessment.AssessmentId != 0)
            {
                await _database.Connection.UpdateAsync(assessment);
                return assessment.AssessmentId;
			}
            else
            {
				var id = await _database.Connection.InsertAsync(assessment);
				return id;
			}
		}

        public Task<int> DeleteAssessmentAsync(int assessmentId)
        {
            return _database.Connection.DeleteAsync<Assessment>(assessmentId);
		}
	}
}
