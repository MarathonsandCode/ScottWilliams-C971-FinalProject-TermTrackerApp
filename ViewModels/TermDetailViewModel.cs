using ScottWilliams_C971_FinalProject_TermTrackerApp.Models;
using ScottWilliams_C971_FinalProject_TermTrackerApp.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace ScottWilliams_C971_FinalProject_TermTrackerApp.ViewModels
{
    public class TermDetailViewModel : ViewModelBase, IQueryAttributable
    {
        private readonly ITermRepository _repo;

        private int _id;
        public int Id
        {
            get => _id;
            set
            {
                if (SetProperty(ref _id, value))
                    OnPropertyChanged(nameof(IsEditing));
            }
        }

        public bool IsEditing => Id > 0;

        private string _title;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private DateTime _startDate;
        public DateTime StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        private DateTime _endDate;
        public DateTime EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }

        public TermDetailViewModel(ITermRepository repo)
        {
            _repo = repo;

            SaveCommand = new Command(OnSave);
            DeleteCommand = new Command(OnDelete);

            StartDate = DateTime.Today;
            EndDate = DateTime.Today;
        }

        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.ContainsKey("termId"))
            {
                Id = Convert.ToInt32(query["termId"]);
                var term = await _repo.GetAsync(Id);

                if (term != null)
                {
                    Title = term.Title;
                    StartDate = term.StartDate;
                    EndDate = term.EndDate;
                }
            }
        }

        private async void OnSave()
        {
            var term = new Term
            {
                TermID = Id,
                Title = Title,
                StartDate = StartDate,
                EndDate = EndDate
            };

            await _repo.SaveAsync(term);
            await Shell.Current.GoToAsync("..");
        }

        private async void OnDelete()
        {
            if (IsEditing)
            {
                await _repo.DeleteAsync(Id);
                await Shell.Current.GoToAsync("..");
            }
        }
    }
}

