
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DataLogicLayer.Models;
using PersonalMovieTracker.BusinessLogic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using Form_PersonalMovieTracker.API;
using Form_PersonalMovieTracker.Models;

namespace Form_PersonalMovieTracker
{
    public partial class DashboardForm : Form
    {
        private Account loggedInAccount;
        private List<Account> accounts;
        private AccountService accountService = new AccountService();

        private MovieApiService movieApiService = new MovieApiService();
        private List<Movie> availableMovies = new List<Movie>();

        public DashboardForm(List<Account> accounts, Account account)
        {
            InitializeComponent();

            this.BackColor = Color.FromArgb(15, 15, 15);

            pnlMain.BackColor = Color.FromArgb(15, 15, 15);
            pnlSidebar.BackColor = Color.FromArgb(20, 20, 20);

            pnlProfile.BackColor = Color.FromArgb(30, 30, 30);
            pnlCollection.BackColor = Color.FromArgb(30, 30, 30);

            flpMovies.BackColor = Color.FromArgb(30, 30, 30);

            ApplyRoundedCorners(pnlProfile, 25);
            ApplyRoundedCorners(pnlCollection, 25);

            picProfile.SizeMode = PictureBoxSizeMode.Zoom;
            picProfile.Image = null;
            picProfile.BackColor = Color.FromArgb(229, 9, 20);
            picProfile.Cursor = Cursors.Hand;
            picProfile.Click += picProfile_Click;

            this.accounts = accounts;
            loggedInAccount = account;

            btnMyCollections.Click += btnMyCollections_Click;
            btnMovieStatistics.Click += btnMovieStatistics_Click;

            LoadDashboard();
        }

        // ROUNDED PANEL DESIGN
        private void ApplyRoundedCorners(Panel panel, int radius)
        {
            void UpdateCorners()
            {
                if (panel.Width <= 0 || panel.Height <= 0)
                    return;

                int diameter = Math.Min(radius * 2,
                    Math.Min(panel.Width, panel.Height));

                Rectangle bounds = new Rectangle(
                    0, 0, panel.Width - 1, panel.Height - 1);

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddArc(bounds.X, bounds.Y,
                        diameter, diameter, 180, 90);

                    path.AddArc(bounds.Right - diameter, bounds.Y,
                        diameter, diameter, 270, 90);

                    path.AddArc(bounds.Right - diameter,
                        bounds.Bottom - diameter,
                        diameter, diameter, 0, 90);

                    path.AddArc(bounds.X, bounds.Bottom - diameter,
                        diameter, diameter, 90, 90);

                    path.CloseFigure();

                    Region oldRegion = panel.Region;
                    panel.Region = new Region(path);
                    oldRegion?.Dispose();
                }

                panel.Invalidate();
            }

            panel.SizeChanged += (sender, e) => UpdateCorners();

            panel.Paint += (sender, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int diameter = Math.Min(radius * 2,
                    Math.Min(panel.Width, panel.Height));

                Rectangle bounds = new Rectangle(
                    0, 0, panel.Width - 1, panel.Height - 1);

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddArc(bounds.X, bounds.Y,
                        diameter, diameter, 180, 90);

                    path.AddArc(bounds.Right - diameter, bounds.Y,
                        diameter, diameter, 270, 90);

                    path.AddArc(bounds.Right - diameter,
                        bounds.Bottom - diameter,
                        diameter, diameter, 0, 90);

                    path.AddArc(bounds.X, bounds.Bottom - diameter,
                        diameter, diameter, 90, 90);

                    path.CloseFigure();

                    using (Pen borderPen = new Pen(
                        Color.FromArgb(55, 55, 55), 1.5f))
                    {
                        e.Graphics.DrawPath(borderPen, path);
                    }
                }
            };

            UpdateCorners();
        }

        private void LoadDashboard()
        {
            if (loggedInAccount == null)
                return;

            lblWelcome.Text = "Welcome back, \n" + loggedInAccount.Username + "!";
            lblBalance.Text = "₱" + loggedInAccount.Balance.ToString("N2");

            LoadMoviePosters();

            string folderPath = Path.Combine(
                Application.StartupPath, "Movie Icons");

            string avatarFile = string.IsNullOrWhiteSpace(loggedInAccount.ProfileAvatar)
                ? "xmas_elf.png"
                : loggedInAccount.ProfileAvatar;

            string avatarPath = Path.Combine(folderPath, avatarFile);

            if (File.Exists(avatarPath))
            {
                if (picProfile.Image != null)
                {
                    picProfile.Image.Dispose();
                    picProfile.Image = null;
                }

                using (Image originalImage = Image.FromFile(avatarPath))
                {
                    picProfile.Image = new Bitmap(originalImage);
                }
            }
        }

        private async Task LoadMoviesFromAPI()
        {
            try
            {
                availableMovies = await movieApiService.GetMovies();

                MessageBox.Show(
                    "Successfully loaded " + availableMovies.Count +
                    " movies from the API!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("API Error: " + ex.Message);
            }
        }

        // LOAD MOVIE POSTERS WITH TITLES
        private void LoadMoviePosters()
        {
            foreach (Control control in flpMovies.Controls)
            {
                if (control is Panel card && card.Controls.Count > 0)
                {
                    foreach (Control child in card.Controls)
                    {
                        if (child is PictureBox pictureBox &&
                            pictureBox.Image != null)
                        {
                            pictureBox.Image.Dispose();
                        }
                    }
                }

                control.Dispose();
            }

            flpMovies.Controls.Clear();

            if (loggedInAccount == null || loggedInAccount.Movies == null)
                return;

            string folderPath = Path.Combine(
                Application.StartupPath, "MoviePosters");

            foreach (string movie in loggedInAccount.Movies)
            {
                string imagePath = "";

                switch (movie)
                {
                    case "Batman":
                        imagePath = Path.Combine(folderPath, "Batman.jpg");
                        break;

                    case "Avengers: Doomsday":
                        imagePath = Path.Combine(folderPath, "AvengersDoomsday.jpg");
                        break;

                    case "Spider-Man: Brand New Day":
                        imagePath = Path.Combine(folderPath, "SpiderManBrandNewDay.jpg");
                        break;

                    case "Xmen":
                        imagePath = Path.Combine(folderPath, "Xmen.jpg");
                        break;

                    case "Inception":
                        imagePath = Path.Combine(folderPath, "Inception.jpg");
                        break;

                    case "The Dark Knight":
                        imagePath = Path.Combine(folderPath, "TheDarkKnight.jpg");
                        break;

                    case "Jurassic Park":
                        imagePath = Path.Combine(folderPath, "JurassicPark.jpg");
                        break;

                    case "Avatar":
                        imagePath = Path.Combine(folderPath, "Avatar.jpg");
                        break;

                    case "Titanic":
                        imagePath = Path.Combine(folderPath, "Titanic.jpg");
                        break;

                    case "Deadpool & Wolverine":
                        imagePath = Path.Combine(folderPath, "DeadpoolWolverine.jpg");
                        break;

                    case "Inside Out 2":
                        imagePath = Path.Combine(folderPath, "Insideout2.jpg");
                        break;

                    case "John Wick":
                        imagePath = Path.Combine(folderPath, "JohnWick.jpg");
                        break;

                    case "Doctor Strange":
                        imagePath = Path.Combine(folderPath, "DoctorStrange.jpg");
                        break;
                }

                if (!File.Exists(imagePath))
                    continue;

                // Movie card
                Panel movieCard = new Panel();

                movieCard.Size = new Size(140, 225);
                movieCard.BackColor = Color.FromArgb(30, 30, 30);
                movieCard.Margin = new Padding(10);

                // Movie poster
                PictureBox poster = new PictureBox();

                poster.Size = new Size(120, 170);
                poster.Location = new Point(10, 0);
                poster.SizeMode = PictureBoxSizeMode.Zoom;
                poster.Cursor = Cursors.Hand;
                poster.Tag = movie;

                using (Image originalImage = Image.FromFile(imagePath))
                {
                    poster.Image = new Bitmap(originalImage);
                }

                poster.Click += MoviePoster_Click;

                // Movie title
                Label titleLabel = new Label();

                titleLabel.Text = movie;
                titleLabel.Location = new Point(5, 175);
                titleLabel.Size = new Size(130, 45);
                titleLabel.ForeColor = Color.White;
                titleLabel.BackColor = Color.Transparent;
                titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                titleLabel.TextAlign = ContentAlignment.TopCenter;
                titleLabel.Cursor = Cursors.Hand;
                titleLabel.Tag = movie;

                titleLabel.Click += MoviePoster_Click;

                movieCard.Controls.Add(poster);
                movieCard.Controls.Add(titleLabel);

                flpMovies.Controls.Add(movieCard);
            }
        }

        // OPEN MOVIE DETAILS WHEN POSTER OR TITLE IS CLICKED
        private void MoviePoster_Click(object sender, EventArgs e)
        {
            if (loggedInAccount == null || accounts == null)
                return;

            Control clickedControl = sender as Control;

            if (clickedControl == null || clickedControl.Tag == null)
                return;

            string selectedMovie = clickedControl.Tag.ToString();

            MovieDetailsForm detailsForm =
                new MovieDetailsForm(accounts, loggedInAccount, selectedMovie);

            this.Hide();

            detailsForm.ShowDialog();

            this.Show();

            LoadDashboard();
        }

        private void picProfile_Click(object sender, EventArgs e)
        {
            if (loggedInAccount == null || accounts == null)
                return;

            EditProfileForm editProfileForm =
                new EditProfileForm(accounts, loggedInAccount);

            this.Hide();

            DialogResult result = editProfileForm.ShowDialog();

            if (result == DialogResult.Abort)
            {
                this.Close();
                return;
            }

            this.Show();
            LoadDashboard();
        }

        private void lstMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private async void DashboardForm_Load(object sender, EventArgs e)
        {
            await LoadMoviesFromAPI();
        }

        private void btnBrowseMovies_Click(object sender, EventArgs e)
        {
            if (loggedInAccount == null)
            {
                MessageBox.Show("Dashboard account is NULL!");
                return;
            }

            if (accounts == null)
            {
                MessageBox.Show("Accounts list is NULL!");
                return;
            }

            MessageBox.Show("Account passed: " + loggedInAccount.Username);

            BrowseMoviesForm browseForm =
                new BrowseMoviesForm(accounts, loggedInAccount);

            this.Hide();
            browseForm.ShowDialog();
            this.Show();

            LoadDashboard();
        }

        private void btnMyCollections_Click(object sender, EventArgs e)
        {
            MyMovieCollectionForm collectionForm =
                new MyMovieCollectionForm();

            this.Hide();
            collectionForm.ShowDialog();
            this.Show();
        }

        private void btnMovieStatistics_Click(object sender, EventArgs e)
        {
            MovieStatisticsForm statisticsForm =
                new MovieStatisticsForm();

            this.Hide();
            statisticsForm.ShowDialog();
            this.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            movieApiService.ClearToken();
            this.Close();
        }

        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            if (loggedInAccount == null || accounts == null)
                return;

            EditProfileForm editProfileForm =
                new EditProfileForm(accounts, loggedInAccount);

            this.Hide();

            DialogResult result = editProfileForm.ShowDialog();

            if (result == DialogResult.Abort)
            {
                this.Close();
                return;
            }

            this.Show();
            LoadDashboard();
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
        }

        private void lblBalanceTitle_Click(object sender, EventArgs e)
        {
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {
        }

        private void flpMovies_Paint(object sender, PaintEventArgs e)
        {
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pnlMain_Resize(object sender, EventArgs e)
        {
            pnlProfile.Left =
                (pnlMain.ClientSize.Width - pnlProfile.Width) / 2;

            pnlCollection.Left =
                (pnlMain.ClientSize.Width - pnlCollection.Width) / 2;
        }
    }
}
