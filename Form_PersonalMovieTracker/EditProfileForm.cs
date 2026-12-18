
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DataLogicLayer.Models;
using Form_PersonalMovieTracker.API;

namespace Form_PersonalMovieTracker
{
    public partial class EditProfileForm : Form
    {
        private Account loggedInAccount;
        private List<Account> accounts;
        private MovieApiService movieApiService = new MovieApiService();

        public EditProfileForm(List<Account> accounts, Account account)
        {
            InitializeComponent();

            this.accounts = accounts;
            loggedInAccount = account;

            txtUsername.Text = loggedInAccount.Username;

            txtCurrentPassword.PasswordChar = '*';
            txtNewPassword.PasswordChar = '*';
            txtConfirmPassword.PasswordChar = '*';

            string folderPath = Path.Combine(
                Application.StartupPath, "Movie Icons");

            picAvatar1.Image = Image.FromFile(
                Path.Combine(folderPath, "xmas_elf.png"));

            picAvatar2.Image = Image.FromFile(
                Path.Combine(folderPath, "xmas_reindeer.png"));

            picAvatar3.Image = Image.FromFile(
                Path.Combine(folderPath, "xmas_santa.png"));

            picAvatar4.Image = Image.FromFile(
                Path.Combine(folderPath, "xmas_snowman.png"));

            string avatarPath = Path.Combine(
                folderPath, loggedInAccount.ProfileAvatar);

            picCurrentAvatar.Image = Image.FromFile(avatarPath);

            picAvatar1.Click += picAvatar1_Click;
            picAvatar2.Click += picAvatar2_Click;
            picAvatar3.Click += picAvatar3_Click;
            picAvatar4.Click += picAvatar4_Click;
        }

        private void picAvatar1_Click(object sender, EventArgs e)
        {
            SelectAvatar("xmas_elf.png");
        }

        private void picAvatar2_Click(object sender, EventArgs e)
        {
            SelectAvatar("xmas_reindeer.png");
        }

        private void picAvatar3_Click(object sender, EventArgs e)
        {
            SelectAvatar("xmas_santa.png");
        }

        private void picAvatar4_Click(object sender, EventArgs e)
        {
            SelectAvatar("xmas_snowman.png");
        }

        private void SelectAvatar(string avatarFile)
        {
            string folderPath = Path.Combine(
                Application.StartupPath, "Movie Icons");

            loggedInAccount.ProfileAvatar = avatarFile;

            string avatarPath = Path.Combine(folderPath, avatarFile);

            if (picCurrentAvatar.Image != null)
            {
                picCurrentAvatar.Image.Dispose();
            }

            using (Image originalImage = Image.FromFile(avatarPath))
            {
                picCurrentAvatar.Image = new Bitmap(originalImage);
            }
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

        private async void btnSaveChanges_Click(object sender, EventArgs e)
        {
            string newUsername = txtUsername.Text.Trim();
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (newUsername == "")
            {
                MessageBox.Show("Please enter your username.");
                return;
            }

            if (newPassword != "" || confirmPassword != "")
            {
                if (currentPassword == "")
                {
                    MessageBox.Show(
                        "Please enter your current password to change it.");
                    return;
                }

                if (newPassword == "" || confirmPassword == "")
                {
                    MessageBox.Show(
                        "Please enter and confirm your new password.");
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    MessageBox.Show("New passwords do not match.");
                    return;
                }
            }

            try
            {
                await movieApiService.UpdateProfile(
                    loggedInAccount.AccountID,
                    newUsername,
                    currentPassword,
                    newPassword,
                    loggedInAccount.ProfileAvatar
                );

                loggedInAccount.Username = newUsername;

                if (newPassword != "")
                {
                    loggedInAccount.Password = newPassword;
                }

                MessageBox.Show("Profile updated successfully!");

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message.Contains("Username already exists")
                        ? "Username already exists."
                        : ex.Message,
                    "Update Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnDeleteAccount_Click(object sender, EventArgs e)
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

            if (currentPassword == "")
            {
                MessageBox.Show("Please enter your current password.");
                return;
            }

            try
            {
                await movieApiService.DeleteAccount(
                    loggedInAccount.AccountID,
                    currentPassword
                );

                accounts.Remove(loggedInAccount);

                // Clear JWT token after account deletion
                movieApiService.ClearToken();

                MessageBox.Show("Your account has been deleted.");

                this.DialogResult = DialogResult.Abort;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message.Contains("Incorrect account ID or password")
                        ? "Incorrect current password."
                        : ex.Message,
                    "Delete Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}
