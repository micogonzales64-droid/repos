
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DataLogicLayer.Models;
using Form_PersonalMovieTracker.API;
using Form_PersonalMovieTracker.Models;

namespace Form_PersonalMovieTracker
{
    public partial class LoginForm : Form
    {
        private MovieApiService movieApiService = new MovieApiService();

        private List<Account> accounts = new List<Account>();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Logging in...";

            try
            {
                LoginResponse result =
                    await movieApiService.Login(username, password);

                if (result == null)
                {
                    MessageBox.Show("The API returned an empty response.");
                    return;
                }

                Account loggedInAccount = new Account
                {
                    AccountID = result.AccountID,
                    Username = result.Username,
                    Balance = (int)result.Balance,
                    ProfileAvatar = result.ProfileAvatar,
                    Movies = result.Movies
                };

                accounts.Clear();
                accounts.Add(loggedInAccount);

                MessageBox.Show(
                    "Login Successful! Welcome, " + username
                );

                DashboardForm dashboard =
                    new DashboardForm(accounts, loggedInAccount);

                this.Hide();
                dashboard.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Login failed.\n\nError details:\n" + ex.Message,
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnLogin.Enabled = true;
                    btnLogin.Text = "Login";
                }
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
