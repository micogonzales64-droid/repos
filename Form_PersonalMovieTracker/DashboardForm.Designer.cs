namespace Form_PersonalMovieTracker
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblWelcome = new Label();
            lblBalanceTitle = new Label();
            lblBalance = new Label();
            lblMoviesTitle = new Label();
            lstMovies = new ListBox();
            btnBrowseMovies = new Button();
            btnLogout = new Button();
            btnEditProfile = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold | FontStyle.Italic);
            lblWelcome.ForeColor = SystemColors.ButtonHighlight;
            lblWelcome.Location = new Point(22, 20);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(109, 25);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome!";
            // 
            // lblBalanceTitle
            // 
            lblBalanceTitle.AutoSize = true;
            lblBalanceTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold | FontStyle.Italic);
            lblBalanceTitle.ForeColor = SystemColors.ButtonHighlight;
            lblBalanceTitle.Location = new Point(22, 94);
            lblBalanceTitle.Name = "lblBalanceTitle";
            lblBalanceTitle.Size = new Size(141, 25);
            lblBalanceTitle.TabIndex = 1;
            lblBalanceTitle.Text = "Your Balance";
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold | FontStyle.Italic);
            lblBalance.ForeColor = SystemColors.ButtonHighlight;
            lblBalance.Location = new Point(39, 141);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(92, 25);
            lblBalance.TabIndex = 2;
            lblBalance.Text = "₱500.00";
            // 
            // lblMoviesTitle
            // 
            lblMoviesTitle.AutoSize = true;
            lblMoviesTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold | FontStyle.Italic);
            lblMoviesTitle.ForeColor = SystemColors.ButtonHighlight;
            lblMoviesTitle.Location = new Point(24, 203);
            lblMoviesTitle.Name = "lblMoviesTitle";
            lblMoviesTitle.Size = new Size(207, 25);
            lblMoviesTitle.TabIndex = 3;
            lblMoviesTitle.Text = "My Movie Collection";
            // 
            // lstMovies
            // 
            lstMovies.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold | FontStyle.Italic);
            lstMovies.ForeColor = SystemColors.ActiveCaptionText;
            lstMovies.FormattingEnabled = true;
            lstMovies.Location = new Point(24, 243);
            lstMovies.Name = "lstMovies";
            lstMovies.Size = new Size(472, 204);
            lstMovies.TabIndex = 4;
            lstMovies.SelectedIndexChanged += lstMovies_SelectedIndexChanged;
            // 
            // btnBrowseMovies
            // 
            btnBrowseMovies.Location = new Point(24, 488);
            btnBrowseMovies.Name = "btnBrowseMovies";
            btnBrowseMovies.Size = new Size(172, 29);
            btnBrowseMovies.TabIndex = 5;
            btnBrowseMovies.Text = "Browse Movies";
            btnBrowseMovies.UseVisualStyleBackColor = true;
            btnBrowseMovies.Click += btnBrowseMovies_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(254, 488);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 29);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnEditProfile
            // 
            btnEditProfile.Location = new Point(670, 31);
            btnEditProfile.Name = "btnEditProfile";
            btnEditProfile.Size = new Size(186, 29);
            btnEditProfile.TabIndex = 7;
            btnEditProfile.Text = "Edit Profile";
            btnEditProfile.UseVisualStyleBackColor = true;
            btnEditProfile.Click += btnEditProfile_Click;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(882, 553);
            Controls.Add(btnEditProfile);
            Controls.Add(btnLogout);
            Controls.Add(btnBrowseMovies);
            Controls.Add(lstMovies);
            Controls.Add(lblMoviesTitle);
            Controls.Add(lblBalance);
            Controls.Add(lblBalanceTitle);
            Controls.Add(lblWelcome);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personal Movie Tracker";
            Load += DashboardForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Label lblBalanceTitle;
        private Label lblBalance;
        private Label lblMoviesTitle;
        private ListBox lstMovies;
        private Button btnBrowseMovies;
        private Button btnLogout;
        private Button btnEditProfile;
    }
}