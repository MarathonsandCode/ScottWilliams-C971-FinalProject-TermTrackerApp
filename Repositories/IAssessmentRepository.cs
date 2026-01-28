using System;
using System.Collections.Generic;
using System.Text;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories
{
    public interface IAssessmentRepository
    {
        Task<List<Assessment>> GetAssessmentsForCourseAsync(int courseId);
        Task<Assessment> GetAssessmentAsync(int assessmentId);
        Task<List<Assessment>> GetAllAssessmentsAsync();
        Task<int> SaveAssessmentAsync(Assessment assessment);
        Task<int> DeleteAssessmentAsync(int assessmentId);
	}
}
