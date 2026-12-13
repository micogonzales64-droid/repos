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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            lblWelcome = new Label();
            lblBalanceTitle = new Label();
            lblBalance = new Label();
            lblMoviesTitle = new Label();
            btnBrowseMovies = new Button();
            btnLogout = new Button();
            btnEditProfile = new Button();
            pictureBox1 = new PictureBox();
            pnlSidebar = new Panel();
            pnlMain = new Panel();
            pnlProfile = new Panel();
            pnlCollection = new Panel();
            flpMovies = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlProfile.SuspendLayout();
            pnlCollection.SuspendLayout();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = SystemColors.ButtonHighlight;
            lblWelcome.Location = new Point(21, 21);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(250, 86);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome!";
            lblWelcome.Click += lblWelcome_Click;
            // 
            // lblBalanceTitle
            // 
            lblBalanceTitle.AutoSize = true;
            lblBalanceTitle.BackColor = Color.Transparent;
            lblBalanceTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBalanceTitle.ForeColor = SystemColors.ButtonHighlight;
            lblBalanceTitle.Location = new Point(340, 21);
            lblBalanceTitle.Name = "lblBalanceTitle";
            lblBalanceTitle.Size = new Size(181, 28);
            lblBalanceTitle.TabIndex = 1;
            lblBalanceTitle.Text = "Account Balance: ";
            lblBalanceTitle.Click += lblBalanceTitle_Click;
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.BackColor = Color.Transparent;
            lblBalance.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBalance.ForeColor = Color.FromArgb(229, 9, 20);
            lblBalance.Location = new Point(378, 65);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(123, 38);
            lblBalance.TabIndex = 2;
            lblBalance.Text = "₱10,000";
            // 
            // lblMoviesTitle
            // 
            lblMoviesTitle.AutoSize = true;
            lblMoviesTitle.BackColor = Color.FromArgb(34, 34, 34);
            lblMoviesTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMoviesTitle.ForeColor = SystemColors.ButtonHighlight;
            lblMoviesTitle.Location = new Point(3, 5);
            lblMoviesTitle.Name = "lblMoviesTitle";
            lblMoviesTitle.Size = new Size(187, 25);
            lblMoviesTitle.TabIndex = 3;
            lblMoviesTitle.Text = "My Movie Collection";
            // 
            // btnBrowseMovies
            // 
            btnBrowseMovies.BackColor = Color.FromArgb(229, 9, 20);
            btnBrowseMovies.FlatAppearance.BorderSize = 0;
            btnBrowseMovies.FlatStyle = FlatStyle.Flat;
            btnBrowseMovies.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnBrowseMovies.ForeColor = Color.White;
            btnBrowseMovies.Location = new Point(15, 161);
            btnBrowseMovies.Name = "btnBrowseMovies";
            btnBrowseMovies.Size = new Size(150, 45);
            btnBrowseMovies.TabIndex = 5;
            btnBrowseMovies.Text = "Browse Movies";
            btnBrowseMovies.UseVisualStyleBackColor = false;
            btnBrowseMovies.Click += btnBrowseMovies_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(69, 69, 69);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(15, 487);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(150, 45);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnEditProfile
            // 
            btnEditProfile.BackColor = Color.FromArgb(69, 69, 69);
            btnEditProfile.FlatAppearance.BorderSize = 0;
            btnEditProfile.FlatStyle = FlatStyle.Flat;
            btnEditProfile.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnEditProfile.ForeColor = Color.White;
            btnEditProfile.Location = new Point(15, 229);
            btnEditProfile.Name = "btnEditProfile";
            btnEditProfile.Size = new Size(150, 45);
            btnEditProfile.TabIndex = 7;
            btnEditProfile.Text = "Edit Profile";
            btnEditProfile.UseVisualStyleBackColor = false;
            btnEditProfile.Click += btnEditProfile_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(175, 125);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(20, 20, 20);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnEditProfile);
            pnlSidebar.Controls.Add(pictureBox1);
            pnlSidebar.Controls.Add(btnBrowseMovies);
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(181, 600);
            pnlSidebar.TabIndex = 9;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.Transparent;
            pnlMain.Controls.Add(pnlProfile);
            pnlMain.Controls.Add(pnlCollection);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(882, 553);
            pnlMain.TabIndex = 10;
            pnlMain.Paint += pnlMain_Paint;
            // 
            // pnlProfile
            // 
            pnlProfile.BackColor = Color.FromArgb(34, 34, 34);
            pnlProfile.Controls.Add(lblWelcome);
            pnlProfile.Controls.Add(lblBalanceTitle);
            pnlProfile.Controls.Add(lblBalance);
            pnlProfile.Location = new Point(206, 7);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Size = new Size(650, 130);
            pnlProfile.TabIndex = 0;
            // 
            // pnlCollection
            // 
            pnlCollection.BackColor = Color.FromArgb(34, 34, 34);
            pnlCollection.Controls.Add(flpMovies);
            pnlCollection.Controls.Add(lblMoviesTitle);
            pnlCollection.Location = new Point(206, 161);
            pnlCollection.Name = "pnlCollection";
            pnlCollection.Size = new Size(650, 371);
            pnlCollection.TabIndex = 5;
            // 
            // flpMovies
            // 
            flpMovies.AutoScroll = true;
            flpMovies.Location = new Point(3, 30);
            flpMovies.Name = "flpMovies";
            flpMovies.Size = new Size(650, 359);
            flpMovies.TabIndex = 6;
            flpMovies.Paint += flpMovies_Paint;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(882, 553);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlMain);
            DoubleBuffered = true;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personal Movie Tracker";
            Load += DashboardForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlSidebar.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            pnlProfile.ResumeLayout(false);
            pnlProfile.PerformLayout();
            pnlCollection.ResumeLayout(false);
            pnlCollection.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblWelcome;
        private Label lblBalanceTitle;
        private Label lblBalance;
        private Label lblMoviesTitle;
        private Button btnBrowseMovies;
        private Button btnLogout;
        private Button btnEditProfile;
        private PictureBox pictureBox1;
        private Panel pnlSidebar;
        private Panel pnlMain;
        private Panel pnlProfile;
        private Panel pnlCollection;
        private FlowLayoutPanel flpMovies;
    }
}