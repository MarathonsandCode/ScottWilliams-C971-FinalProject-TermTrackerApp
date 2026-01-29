using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.Services
{
	public class DatabaseInitializer
	{
		private readonly ITermRepository _termRepository;
		private readonly ICourseRepository _courseRepository;
		private readonly IAssessmentRepository _assessmentRepository;

		public DatabaseInitializer(
			ITermRepository termRepository,
			ICourseRepository courseRepository,
			IAssessmentRepository assessmentRepository)
		{
			_termRepository = termRepository;
			_courseRepository = courseRepository;
			_assessmentRepository = assessmentRepository;
		}

		public async Task InitializeAsync()
		{
			try
			{
				var terms = await _termRepository.GetAllAsync();
				if (terms.Any())
					return;

				var term = new Term
				{
					Title = "Spring 2026",
					StartDate = DateTime.Today,
					EndDate = DateTime.Today.AddMonths(4)
				};

				var termId = await _termRepository.SaveAsync(term);

				var course = new Course
				{
					CourseTermId = termId,
					Title = "Mobile Application Development",
					StartDate = DateTime.Today,
					EndDate = DateTime.Today.AddMonths(1),
					Status = "In Progress",
					InstructorName = "Anika Patel",
					InstructorPhone = "555-123-4567",
					InstructorEmail = "anika.patel@strimeuniversity.edu",
					Notes = "Seed data course for evaluation.",
					NotifyOnStart = false,
					NotifyOnEnd = false
				};

				var courseId = await _courseRepository.SaveCourseAsync(course);
				course.CourseId = courseId;

				var a1 = new Assessment
				{
					CourseId = courseId,
					Title = "Objective Assessment",
					Type = "Objective",
					StartDate = DateTime.Today,
					DueDate = DateTime.Today.AddDays(7),
					NotifyOnStart = false,
					NotifyOnEnd = false
				};

				var assessmentId = await _assessmentRepository.SaveAssessmentAsync(a1);
				a1.AssessmentId = assessmentId;

				var a2 = new Assessment
				{
					CourseId = courseId,
					Title = "Performance Assessment",
					Type = "Performance",
					StartDate = DateTime.Today,
					DueDate = DateTime.Today.AddDays(14),
					NotifyOnStart = false,
					NotifyOnEnd = false
				};

				await _assessmentRepository.SaveAssessmentAsync(a2);
				a2.AssessmentId = assessmentId;
			}
			catch (Exception ex)
			{
				Debug.WriteLine("❌ Database initialization failed:");
				Debug.WriteLine(ex);
			}
		}
	}
}
