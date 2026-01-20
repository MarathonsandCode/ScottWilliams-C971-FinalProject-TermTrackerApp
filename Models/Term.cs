using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Models
{
    public class Term
    {
        [PrimaryKey, AutoIncrement] 
        public int TermID { get; set; }
        public string Title { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; } 

        [Ignore] 
        public string DateRange => $"{StartDate:MM/dd/yyyy} - {EndDate:MM/dd/yyyy}"; }
    }
