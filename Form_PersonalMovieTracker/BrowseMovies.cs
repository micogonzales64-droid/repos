
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DataLogicLayer.Models;
using PersonalMovieTracker.BusinessLogic;

namespace Form_PersonalMovieTracker
{
    public partial class BrowseMoviesForm : Form
    {
        private Account loggedInAccount;

        private List<Account> accounts;
        private MovieService movieService = new MovieService();

        private AccountService accountService = new AccountService();

        private List<string> availableMovies = new List<string>
        {
            "Batman",
            "Avengers: Doomsday",
            "Spider-Man: Brand New Day",
            "Xmen","Inception",
            "The Dark Knight","Jurassic Park", "Avatar",
            "Titanic","Deadpool & Wolverine", "Inside Out 2",
            "John Wick","Doctor Strange"
        };

        public BrowseMoviesForm(List<Account> accounts, Account account)
        {
            InitializeComponent();

            this.accounts = accounts;

            loggedInAccount = account;

            LoadMovies();
        }

        private void LoadMovies()
        {
            lstMovies.Items.Clear();

            foreach (string movie in availableMovies)
            {
                if (loggedInAccount.Movies.Contains(movie))
                {
                    lstMovies.Items.Add(movie + " - OWNED");
                }
                else
                {
                    lstMovies.Items.Add(movie);
                }
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            lstMovies.Items.Clear();

            var results = availableMovies
                .Where(movie => movie.ToLower().Contains(searchText.ToLower()));

            foreach (string movie in results)
            {
                lstMovies.Items.Add(movie);
            }
        }

        private void BrowseMoviesForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            lstMovies.Items.Clear();

            var results = availableMovies
                .Where(movie => movie.ToLower().Contains(searchText.ToLower()))
                .ToList();

            if (results.Count == 0)
            {
                MessageBox.Show("No movies found.");
                return;
            }

            foreach (string movie in results)
            {
                if (loggedInAccount.Movies.Contains(movie))
                {
                    lstMovies.Items.Add(movie + " - OWNED");
                }
                else
                {
                    lstMovies.Items.Add(movie);
                }
            }
        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {
            if (lstMovies.SelectedItem == null)
            {
                MessageBox.Show("Please select a movie first.");
                return;
            }

            string selectedMovie = lstMovies.SelectedItem.ToString();

            if (selectedMovie.EndsWith(" - OWNED"))
            {
                MessageBox.Show("You already own this movie!");
                return;
            }

            PurchaseResult result = movieService.Purchase(loggedInAccount, selectedMovie);

            if (result == PurchaseResult.Success)
            {
                accountService.SaveAccounts(accounts);

                MessageBox.Show("Movie purchased successfully!");

                LoadMovies();
            }
            else if (result == PurchaseResult.AlreadyOwned)
            {
                MessageBox.Show("You already own this movie.");
            }
            else if (result == PurchaseResult.InsufficientBalance)
            {
                MessageBox.Show("Insufficient balance!");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (lstMovies.SelectedItem == null)
            {
                MessageBox.Show("Please select a movie first.");
                return;
            }

            string selectedMovie = lstMovies.SelectedItem.ToString();

            if (selectedMovie.EndsWith(" - OWNED"))
            {
                selectedMovie = selectedMovie.Replace(" - OWNED", "");
            }

            switch (selectedMovie)
            {
                case "Batman":
                    lblMovieTitle.Text = "Movie Title: Batman";
                    lblGenre.Text = "Genre: Action, Crime, Drama";
                    lblReleaseYear.Text = "Release Year: 2022";
                    lblMovieDescription.Text = "Batman investigates corruption in Gotham City while pursuing the Riddler.";
                    break;

                case "Avengers: Doomsday":
                    lblMovieTitle.Text = "Movie Title: Avengers: Doomsday";
                    lblGenre.Text = "Genre: Action, Adventure, Science Fiction";
                    lblReleaseYear.Text = "Release Year: 2026";
                    lblMovieDescription.Text = "A superhero film featuring the Avengers and other characters facing a major threat.";
                    break;

                case "Spider-Man: Brand New Day":
                    lblMovieTitle.Text = "Movie Title: Spider-Man: Brand New Day";
                    lblGenre.Text = "Genre: Action, Adventure, Science Fiction";
                    lblReleaseYear.Text = "Release Year: 2026";
                    lblMovieDescription.Text = "Peter Parker continues his journey as Spider-Man while facing new challenges.";
                    break;

                case "Xmen":
                    lblMovieTitle.Text = "Movie Title: X-Men";
                    lblGenre.Text = "Genre: Action, Adventure, Science Fiction";
                    lblReleaseYear.Text = "Release Year: 2000";
                    lblMovieDescription.Text = "Mutants with extraordinary abilities struggle to find acceptance in a world that fears them.";
                    break;

                case "Inception":
                    lblMovieTitle.Text = "Movie Title: Inception";
                    lblGenre.Text = "Genre: Science Fiction, Action, Thriller";
                    lblReleaseYear.Text = "Release Year: 2010";
                    lblMovieDescription.Text = "A skilled thief enters people's dreams to steal secrets and perform an unusual mission.";
                    break;

                case "The Dark Knight":
                    lblMovieTitle.Text = "Movie Title: The Dark Knight";
                    lblGenre.Text = "Genre: Action, Crime, Drama";
                    lblReleaseYear.Text = "Release Year: 2008";
                    lblMovieDescription.Text = "Batman faces the Joker, a criminal mastermind who brings chaos to Gotham City.";
                    break;

                case "Jurassic Park":
                    lblMovieTitle.Text = "Movie Title: Jurassic Park";
                    lblGenre.Text = "Genre: Adventure, Science Fiction, Thriller";
                    lblReleaseYear.Text = "Release Year: 1993";
                    lblMovieDescription.Text = "A theme park featuring cloned dinosaurs becomes a dangerous place after security fails.";
                    break;

                case "Avatar":
                    lblMovieTitle.Text = "Movie Title: Avatar";
                    lblGenre.Text = "Genre: Science Fiction, Adventure, Action";
                    lblReleaseYear.Text = "Release Year: 2009";
                    lblMovieDescription.Text = "A former Marine explores Pandora and becomes involved in a conflict over its future.";
                    break;

                case "Titanic":
                    lblMovieTitle.Text = "Movie Title: Titanic";
                    lblGenre.Text = "Genre: Romance, Drama";
                    lblReleaseYear.Text = "Release Year: 1997";
                    lblMovieDescription.Text = "Two young people from different social backgrounds fall in love aboard the Titanic.";
                    break;

                case "Deadpool & Wolverine":
                    lblMovieTitle.Text = "Movie Title: Deadpool & Wolverine";
                    lblGenre.Text = "Genre: Action, Comedy, Science Fiction";
                    lblReleaseYear.Text = "Release Year: 2024";
                    lblMovieDescription.Text = "Deadpool teams up with Wolverine on an unexpected adventure.";
                    break;

                case "Inside Out 2":
                    lblMovieTitle.Text = "Movie Title: Inside Out 2";
                    lblGenre.Text = "Genre: Animation, Comedy, Family";
                    lblReleaseYear.Text = "Release Year: 2024";
                    lblMovieDescription.Text = "Riley experiences new emotions as she navigates her teenage years.";
                    break;

                case "John Wick":
                    lblMovieTitle.Text = "Movie Title: John Wick";
                    lblGenre.Text = "Genre: Action, Thriller, Crime";
                    lblReleaseYear.Text = "Release Year: 2014";
                    lblMovieDescription.Text = "A retired hitman returns to his former life after a personal tragedy.";
                    break;

                case "Doctor Strange":
                    lblMovieTitle.Text = "Movie Title: Doctor Strange";
                    lblGenre.Text = "Genre: Action, Fantasy, Adventure";
                    lblReleaseYear.Text = "Release Year: 2016";
                    lblMovieDescription.Text = "A surgeon discovers the mystical arts and learns to protect the world from supernatural threats.";
                    break;

                default:
                    MessageBox.Show("Movie details are not available.");
                    break;
            }
        }

        private void lstMovies_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
