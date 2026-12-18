
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataLogicLayer.Models;
using PersonalMovieTracker.BusinessLogic;
using Form_PersonalMovieTracker.API;
using Form_PersonalMovieTracker.Models;

namespace Form_PersonalMovieTracker
{
    public partial class MovieDetailsForm : Form
    {
        private List<Account> accounts;
        private Account loggedInAccount;
        private string selectedMovie;

        private Movie movieDetails;

        private MovieService movieService = new MovieService();
        private AccountService accountService = new AccountService();
        private MovieApiService movieApiService = new MovieApiService();

        public MovieDetailsForm(List<Account> accounts, Account account, string movie)
        {
            InitializeComponent();

            this.accounts = accounts;
            loggedInAccount = account;
            selectedMovie = movie;

            LoadMovieDetails();
        }

        private async void LoadMovieDetails()
        {
            try
            {
                List<Movie> movies = await movieApiService.GetMovies();

                movieDetails = movies.FirstOrDefault(
                    m => m.Title == selectedMovie
                );

                if (movieDetails == null)
                {
                    MessageBox.Show("Movie not found in the API.");
                    this.Close();
                    return;
                }

                lblTitle.Text = movieDetails.Title;
                lblDescription.Text = movieDetails.Description;

                bool isOwned =
                    loggedInAccount != null &&
                    loggedInAccount.Movies != null &&
                    loggedInAccount.Movies.Contains(selectedMovie);

                if (isOwned)
                {
                    lblPrice.Text = "OWNED";
                    btnPurchase.Enabled = false;
                    btnPurchase.Text = "OWNED";
                }
                else
                {
                    lblPrice.Text =
                        "Price: ₱" + movieDetails.Price.ToString("N2");

                    btnPurchase.Enabled = true;
                    btnPurchase.Text = "Purchase";
                }

                string posterPath = Path.Combine(
                    Application.StartupPath,
                    "MoviePosters",
                    movieDetails.PosterFile
                );

                if (File.Exists(posterPath))
                {
                    if (picPoster.Image != null)
                    {
                        picPoster.Image.Dispose();
                        picPoster.Image = null;
                    }

                    using (Image originalImage = Image.FromFile(posterPath))
                    {
                        picPoster.Image = new Bitmap(originalImage);
                    }
                }

                picPoster.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load movie details: " + ex.Message,
                    "API Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private async void btnPurchase_Click(object sender, EventArgs e)
        {
            if (movieDetails == null || loggedInAccount == null)
                return;

            try
            {
                string response = await movieApiService.PurchaseMovie(
                    loggedInAccount.AccountID,
                    movieDetails.MovieID
                );

                if (loggedInAccount.Movies == null)
                    loggedInAccount.Movies = new List<string>();

                loggedInAccount.Balance -= (int)movieDetails.Price;

                if (!loggedInAccount.Movies.Contains(selectedMovie))
                {
                    loggedInAccount.Movies.Add(selectedMovie);
                }

                MessageBox.Show(
                    "Movie purchased successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Purchase Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
