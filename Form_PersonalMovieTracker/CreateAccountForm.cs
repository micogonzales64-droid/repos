
using System;
using System.Windows.Forms;
using Form_PersonalMovieTracker.API;
using System.Drawing.Drawing2D;
using System.IO;


namespace Form_PersonalMovieTracker
{
    public partial class CreateAccountForm : Form
    {
        private MovieApiService movieApiService = new MovieApiService();

        public CreateAccountForm()
        {
            InitializeComponent();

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

        private async void btnCreateAccount_Click(object sender, EventArgs e)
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

            try
            {
                await movieApiService.Register(username, password);

                MessageBox.Show(
                    "Account created successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Close();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Username already exists"))
                {
                    MessageBox.Show(
                        "Username already exists. Please choose another.",
                        "Registration Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    MessageBox.Show(
                        "Unable to create account: " + ex.Message,
                        "Registration Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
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


