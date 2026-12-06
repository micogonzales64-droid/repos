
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
            "Xmen",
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
    }
}
