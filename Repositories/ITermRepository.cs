using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories
{
    public interface ITermRepository
    {
        Task<List<Term>> GetAllAsync();
        Task<Term> GetAsync(int id);
        Task<int> SaveAsync(Term term);
        Task<int> DeleteAsync(int id);
    }
}
