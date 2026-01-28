using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Models
{
    public class Course
    {
        [PrimaryKey, AutoIncrement]
        public int CourseId { get; set; }
        public int CourseTermId { get; set; }
        public string Title { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public string InstructorName { get; set; }
        public string InstructorPhone { get; set; }
        public string InstructorEmail { get; set; }
        public string Notes { get; set; }
		public bool NotifyOnStart { get; set; }
		public bool NotifyOnEnd { get; set; }

	}
}
