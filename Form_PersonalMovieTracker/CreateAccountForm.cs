using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DataLogicLayer.Models;
using PersonalMovieTracker.BusinessLogic;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Form_PersonalMovieTracker
{
    public partial class CreateAccountForm : Form
    {
        private AccountService accountService = new AccountService();
        private List<Account> accounts;
        public CreateAccountForm()
        {
            InitializeComponent();

            accounts = accountService.LoadAccounts();

            txtPassword.PasswordChar = '*';
            txtConfirmPassword.PasswordChar = '*';
        }

        private void CreateAccountForm_Load(object sender, EventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.PasswordChar = '\0';
                txtConfirmPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';
                txtConfirmPassword.PasswordChar = '*';
            }
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (username == "" || password == "" || confirmPassword == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            bool created = accountService.CreateAccount(accounts, username, password);

            if (created)
            {
                accountService.SaveAccounts(accounts);

                MessageBox.Show("Account created successfully!");

                this.Close();
            }
            else
            {
                MessageBox.Show("Username already exists. Please choose another.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
