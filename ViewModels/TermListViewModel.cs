using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels
{
    public partial class TermListViewModel : ViewModelBase
    {
        private readonly ITermRepository _repo;

        public ObservableCollection<Term> Terms { get; } = new();

        private bool _hasNoTerms;
        public bool HasNoTerms
        {
            get => _hasNoTerms;
            set => SetProperty(ref _hasNoTerms, value);
        }

        private Term _selectedTerm;
        public Term SelectedTerm
        {
            get => _selectedTerm;
            set
            {
                if (SetProperty(ref _selectedTerm, value) && value != null)
                {
					SelectTermCommand.Execute(value);
					SelectedTerm = null;
				}
			}
        }
		public TermListViewModel(ITermRepository repo)
        {
            _repo = repo;

        }

		[RelayCommand]
		private async Task AddTermAsync()
		{
			await Shell.Current.GoToAsync(nameof(AddTermPage));
		}

		[RelayCommand]
		private async Task SelectTermAsync(Term term)
		{
			if (term == null) return;

			await Shell.Current.GoToAsync(
				$"{nameof(TermDetailPage)}?termId={term.TermID}");
		}

		public async Task RefreshAsync() 
        { 
            Terms.Clear(); 

            var terms = await _repo.GetAllAsync(); 
            foreach (var term in terms) Terms.Add(term); 

            HasNoTerms = Terms.Count == 0; 
        }
    }
}
