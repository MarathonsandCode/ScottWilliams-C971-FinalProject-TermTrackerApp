using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Services;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories
{
    public class TermRepository : ITermRepository
    {
        private readonly AppDatabase _db;

        public TermRepository(AppDatabase db)
        {
            _db = db;
        }

        public async Task<List<Term>> GetAllAsync()
        {
            return await _db.Connection.Table<Term>().ToListAsync();
        }

        public async Task<Term> GetAsync(int id)
        {
            return await _db.Connection.Table<Term>()
                .Where(t => t.TermID == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveAsync(Term term)
        {
            if (term.TermID == 0)
                return await _db.Connection.InsertAsync(term);
            else
                return await _db.Connection.UpdateAsync(term);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _db.Connection.DeleteAsync<Term>(id);
        }
    }
}