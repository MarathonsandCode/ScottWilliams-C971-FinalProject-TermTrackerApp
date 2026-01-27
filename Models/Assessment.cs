

using SQLite;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Models
{
    public class Assessment
    {
        [PrimaryKey, AutoIncrement]
        public int AssessmentId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public DateTime DueDate { get; set; }
        public bool NotificationsEnabled { get; set; }
	}
}
