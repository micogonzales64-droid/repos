using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DataLogicLayer.Models;
using PersonalMovieTracker.BusinessLogic;

namespace Form_PersonalMovieTracker
{
    public partial class EditProfileForm : Form
    {

        private Account loggedInAccount;
        private List<Account> accounts;
        private AccountService accountService = new AccountService();
        public EditProfileForm(List<Account> accounts, Account account)
        {
            InitializeComponent();

            this.accounts = accounts;
            loggedInAccount = account;

            txtUsername.Text = loggedInAccount.Username;

            txtCurrentPassword.PasswordChar = '*';
            txtNewPassword.PasswordChar = '*';
            txtConfirmPassword.PasswordChar = '*';
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void EditProfileForm_Load(object sender, EventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtCurrentPassword.PasswordChar = '\0';
                txtNewPassword.PasswordChar = '\0';
                txtConfirmPassword.PasswordChar = '\0';
            }
            else
            {
                txtCurrentPassword.PasswordChar = '*';
                txtNewPassword.PasswordChar = '*';
                txtConfirmPassword.PasswordChar = '*';
            }
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            string newUsername = txtUsername.Text.Trim();
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (newUsername == "" || currentPassword == "")
            {
                MessageBox.Show("Please fill in your username and current password.");
                return;
            }

            if (currentPassword != loggedInAccount.Password)
            {
                MessageBox.Show("Current password is incorrect.");
                return;
            }

            foreach (Account account in accounts)
            {
                if (account != loggedInAccount &&
                    account.Username.Equals(newUsername, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Username already exists.");
                    return;
                }
            }

            if (newPassword == "" || confirmPassword == "")
            {
                MessageBox.Show("Please enter and confirm your new password.");
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("New passwords do not match.");
                return;
            }

            loggedInAccount.Password = newPassword;

            loggedInAccount.Username = newUsername;

            accountService.SaveAccounts(accounts);

            MessageBox.Show("Profile updated successfully!");

            this.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete your account? This action cannot be undone.",
                "Delete Account",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.No)
            {
                return;
            }

            string currentPassword = txtCurrentPassword.Text;

            if (currentPassword != loggedInAccount.Password)
            {
                MessageBox.Show("Incorrect current password.");
                return;
            }

            accounts.Remove(loggedInAccount);

            accountService.SaveAccounts(accounts);

            MessageBox.Show("Your account has been deleted.");

            this.DialogResult = DialogResult.Abort;
            this.Close();
        }
    }
}

