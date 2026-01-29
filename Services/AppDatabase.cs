using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Services
{
    public class AppDatabase
    {
        private const string DatabaseFilename = "c971DataBase.db3";

        public SQLiteAsyncConnection Connection { get; }

        public AppDatabase()
        {
            var dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                DatabaseFilename);

            Connection = new SQLiteAsyncConnection(dbPath);

			//Connection.DropTableAsync<Assessment>().Wait(); 
		    //Connection.DropTableAsync<Term>().Wait();
			//Connection.DropTableAsync<Course>().Wait();

		    Connection.CreateTableAsync<Term>().Wait();
            Connection.CreateTableAsync<Course>().Wait();
			Connection.CreateTableAsync<Assessment>().Wait();

		}
	}
}
