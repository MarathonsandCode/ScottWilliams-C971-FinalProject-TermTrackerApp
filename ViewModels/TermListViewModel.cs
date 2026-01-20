using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using System.Text;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Views;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels
{
    public class TermListViewModel : ViewModelBase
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
                    OnSelectedTerm(value);
                }
            }
        }

        public ICommand AddTermCommand { get; }

        public TermListViewModel(ITermRepository repo)
        {
            _repo = repo;

            AddTermCommand = new Command(OnAddTerm);
        }

        public async Task RefreshAsync() 
        { 
            Terms.Clear(); 

            var terms = await _repo.GetAllAsync(); 
            foreach (var term in terms) Terms.Add(term); 

            HasNoTerms = Terms.Count == 0; 
        }

        private async void OnAddTerm() 
        {
            await Shell.Current.GoToAsync(nameof(TermDetailPage)); 
        }

        private async void OnSelectedTerm(Term term) 
        { 
            await Shell.Current.GoToAsync($"{nameof(TermDetailPage)}?termId={term.TermID}"); 
        }
    }
}
