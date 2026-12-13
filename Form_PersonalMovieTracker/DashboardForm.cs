using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DataLogicLayer.Models;
using PersonalMovieTracker.BusinessLogic;
using System.Drawing;
using System.IO;

namespace Form_PersonalMovieTracker
{
    public partial class DashboardForm : Form
    {
        private Account loggedInAccount;
        private List<Account> accounts;
        private AccountService accountService = new AccountService();

        public DashboardForm(List<Account> accounts, Account account)
        {
            InitializeComponent();

            this.accounts = accounts;
            loggedInAccount = account;

            LoadDashboard();
        }

        private void LoadDashboard()
        {
            lblWelcome.Text = "Welcome back, \n" + loggedInAccount.Username + "!";
            lblBalance.Text = "₱" + loggedInAccount.Balance.ToString("N2");

            LoadMoviePosters();
        }

        private void LoadMoviePosters()
        {
            flpMovies.Controls.Clear();

            string folderPath = Path.Combine(Application.StartupPath, "MoviePosters");

            foreach (string movie in loggedInAccount.Movies)
            {
                PictureBox poster = new PictureBox();

                poster.Width = 120;
                poster.Height = 170;
                poster.SizeMode = PictureBoxSizeMode.Zoom;
                poster.Margin = new Padding(10);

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

                if (File.Exists(imagePath))
                {
                    poster.Image = Image.FromFile(imagePath);
                    flpMovies.Controls.Add(poster);
                }
            }
        }

        private void lstMovies_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void btnBrowseMovies_Click(object sender, EventArgs e)
        {
            BrowseMoviesForm browseForm = new BrowseMoviesForm(accounts, loggedInAccount);
            this.Hide();
            browseForm.ShowDialog();
            this.Show();

            LoadDashboard();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEditProfile_Click(object sender, EventArgs e)
        {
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
    }
}


