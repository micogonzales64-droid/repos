
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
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
    public partial class BrowseMoviesForm : Form
    {
        private Account loggedInAccount;
        private List<Account> accounts;

        private MovieApiService movieApiService = new MovieApiService();

        private List<Movie> availableMovies = new List<Movie>();

        private string selectedMovie = "";

        public BrowseMoviesForm(List<Account> accounts, Account account)
        {
            InitializeComponent();

            this.accounts = accounts;
            loggedInAccount = account;

            txtSearch.Text = "";

            MakeRoundedPanel(pnlSearch, 25);
        }

        private async Task LoadMoviesFromAPI()
        {
            try
            {
                availableMovies = await movieApiService.GetMovies();

                LoadMovies();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load movies from API: " + ex.Message,
                    "API Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void OpenMovieDetails(string movie)
        {
            MovieDetailsForm detailsForm =
                new MovieDetailsForm(accounts, loggedInAccount, movie);

            detailsForm.ShowDialog();

            LoadMovies();
        }

        private void LoadMovies()
        {
            flpMovies.Controls.Clear();

            string searchText = txtSearch.Text.ToLower();

            List<Movie> filteredMovies = availableMovies
                .Where(movie => movie.Title.ToLower().Contains(searchText))
                .ToList();

            foreach (Movie movie in filteredMovies)
            {
                Panel card = CreateMovieCard(movie);
                flpMovies.Controls.Add(card);
            }
        }

        private Panel CreateMovieCard(Movie movie)
        {
            Panel card = new Panel();

            card.Size = new Size(130, 220);
            card.Margin = new Padding(8);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Cursor = Cursors.Hand;

            PictureBox poster = new PictureBox();

            poster.Size = new Size(110, 150);
            poster.Location = new Point(9, 8);
            poster.SizeMode = PictureBoxSizeMode.Zoom;
            poster.BackColor = Color.LightGray;

            string posterPath = Path.Combine(
                Application.StartupPath,
                "MoviePosters",
                movie.PosterFile
            );

            if (File.Exists(posterPath))
            {
                try
                {
                    using (Image originalImage = Image.FromFile(posterPath))
                    {
                        poster.Image = new Bitmap(originalImage);
                    }
                }
                catch
                {
                    poster.Image = null;
                }
            }

            Label lblTitle = new Label();

            lblTitle.Text = movie.Title;
            lblTitle.Location = new Point(7, 163);
            lblTitle.Size = new Size(114, 30);
            lblTitle.Font = new Font("Arial", 8, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.AutoEllipsis = true;

            bool isOwned = loggedInAccount != null &&
                           loggedInAccount.Movies != null &&
                           loggedInAccount.Movies.Contains(movie.Title);

            Label lblPrice = new Label();

            lblPrice.Text = isOwned ? "OWNED" : "₱" + movie.Price.ToString("N2");
            lblPrice.Location = new Point(7, 193);
            lblPrice.Size = new Size(114, 20);
            lblPrice.Font = new Font("Arial", 8, FontStyle.Bold);
            lblPrice.TextAlign = ContentAlignment.MiddleCenter;
            lblPrice.ForeColor = isOwned ? Color.Green : Color.DarkBlue;

            card.Controls.Add(poster);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblPrice);

            card.Click += (sender, e) => SelectMovie(movie.Title, card);
            poster.Click += (sender, e) => OpenMovieDetails(movie.Title);
            lblTitle.Click += (sender, e) => SelectMovie(movie.Title, card);
            lblPrice.Click += (sender, e) => SelectMovie(movie.Title, card);

            return card;
        }

        private void SelectMovie(string movie, Panel selectedCard)
        {
            selectedMovie = movie;

            foreach (Control control in flpMovies.Controls)
            {
                if (control is Panel panel)
                {
                    panel.BackColor = Color.White;
                }
            }

            selectedCard.BackColor = Color.LightBlue;
        }


        private async void btnPurchase_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMovie))
            {
                MessageBox.Show("Please select a movie first.");
                return;
            }

            Movie movie = availableMovies.Find(
                m => m.Title == selectedMovie
            );

            if (movie == null)
            {
                MessageBox.Show("Movie not found.");
                return;
            }

            if (loggedInAccount.Movies.Contains(selectedMovie))
            {
                MessageBox.Show("You already own this movie.");
                return;
            }

            try
            {
                await movieApiService.PurchaseMovie(
                    loggedInAccount.AccountID,
                    movie.MovieID
                );

                loggedInAccount.Balance -= (int)movie.Price;
                loggedInAccount.Movies.Add(selectedMovie);

                MessageBox.Show("Movie purchased successfully!");

                selectedMovie = "";
                LoadMovies();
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


        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadMovies();
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            LoadMovies();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadMovies();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void BrowseMoviesForm_Load(object sender, EventArgs e)
        {
            await LoadMoviesFromAPI();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void MakeRoundedPanel(Panel panel, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(
                panel.Width - radius,
                0,
                radius,
                radius,
                270,
                90
            );
            path.AddArc(
                panel.Width - radius,
                panel.Height - radius,
                radius,
                radius,
                0,
                90
            );
            path.AddArc(
                0,
                panel.Height - radius,
                radius,
                radius,
                90,
                90
            );

            path.CloseFigure();

            panel.Region = new Region(path);
        }
    }
}
