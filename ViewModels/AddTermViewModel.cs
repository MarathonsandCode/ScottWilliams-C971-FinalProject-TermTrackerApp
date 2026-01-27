using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels
{
	[QueryProperty(nameof(TermId), "termId")]
	public partial class AddTermViewModel : ObservableObject, IQueryAttributable
	{
		private readonly ITermRepository _repo;

		public AddTermViewModel(ITermRepository repo)
		{
			_repo = repo;


			StartDate = DateTime.Today;
			EndDate = DateTime.Today.AddMonths(6);
		}

		[ObservableProperty]
		private int termId;

		[ObservableProperty]
		private string title;

		[ObservableProperty]
		private DateTime startDate;

		[ObservableProperty]
		private DateTime endDate;

		public string PageTitle => TermId == 0 ? "Add Term" : "Edit Term";

		[RelayCommand]
		private async Task SaveAsync()
		{
			var term = new Term
			{
				TermID = TermId,
				Title = Title,
				StartDate = StartDate,
				EndDate = EndDate
			};

			await _repo.SaveAsync(term);


			await Shell.Current.GoToAsync("..");
		}

		[RelayCommand]
		private async Task DeleteAsync()
		{
			if (TermId == 0)
				return;

			var confirm = await Shell.Current.DisplayAlertAsync(
				"Delete Term",
				"Are you sure you want to delete this term?",
				"Delete",
				"Cancel");

			if (!confirm)
				return;

			await _repo.DeleteAsync(TermId);

			await Shell.Current.Navigation.PopToRootAsync();

		}


		[RelayCommand]
		private async Task CancelAsync()
		{
			await Shell.Current.GoToAsync("..");
		}

		public void ApplyQueryAttributes(IDictionary<string, object> query)
		{
			if (query.TryGetValue("termId", out var id))
			{
				TermId = Convert.ToInt32(id);
				LoadTerm(TermId);
			}
		}

		private async void LoadTerm(int termId)
		{
			var term = await _repo.GetAsync(termId);
			if (term != null)
			{
				Title = term.Title;
				StartDate = term.StartDate;
				EndDate = term.EndDate;
			}
		}
	}
}
