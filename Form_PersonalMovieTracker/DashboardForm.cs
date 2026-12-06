using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DataLogicLayer.Models;
using PersonalMovieTracker.BusinessLogic;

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
            lblWelcome.Text = "Welcome back, " + loggedInAccount.Username + "!";
            lblBalance.Text = "₱" + loggedInAccount.Balance.ToString("N2");

            lstMovies.Items.Clear();

            foreach (string movie in loggedInAccount.Movies)
            {
                lstMovies.Items.Add(movie);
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
    }
}


