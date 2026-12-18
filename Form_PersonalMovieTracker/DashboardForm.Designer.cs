
namespace Form_PersonalMovieTracker
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources =
                new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));

            lblWelcome = new Label();
            lblBalanceTitle = new Label();
            lblBalance = new Label();
            lblMoviesTitle = new Label();
            btnBrowseMovies = new Button();
            btnLogout = new Button();
            btnEditProfile = new Button();
            pictureBox1 = new PictureBox();
            pnlSidebar = new Panel();
            btnMyCollections = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pnlMain = new Panel();
            pnlProfile = new Panel();
            picProfile = new PictureBox();
            pnlCollection = new Panel();
            flpMovies = new FlowLayoutPanel();
            btnMovieStatistics = new Button();

            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProfile).BeginInit();
            pnlCollection.SuspendLayout();
            SuspendLayout();

            // lblWelcome
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Italic);
            lblWelcome.ForeColor = SystemColors.ButtonHighlight;
            lblWelcome.Location = new Point(114, 14);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(300, 86);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome!";
            lblWelcome.Click += lblWelcome_Click;

            // lblBalanceTitle
            lblBalanceTitle.AutoSize = true;
            lblBalanceTitle.BackColor = Color.Transparent;
            lblBalanceTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBalanceTitle.ForeColor = SystemColors.ButtonHighlight;
            lblBalanceTitle.Location = new Point(449, 14);
            lblBalanceTitle.Name = "lblBalanceTitle";
            lblBalanceTitle.Size = new Size(181, 28);
            lblBalanceTitle.TabIndex = 1;
            lblBalanceTitle.Text = "Account Balance: ";
            lblBalanceTitle.Click += lblBalanceTitle_Click;

            // lblBalance
            lblBalance.AutoSize = true;
            lblBalance.BackColor = Color.Transparent;
            lblBalance.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblBalance.ForeColor = Color.FromArgb(229, 9, 20);
            lblBalance.Location = new Point(479, 48);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(123, 38);
            lblBalance.TabIndex = 2;
            lblBalance.Text = "₱10,000";

            // lblMoviesTitle
            lblMoviesTitle.AutoSize = true;
            lblMoviesTitle.BackColor = Color.Transparent;
            lblMoviesTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblMoviesTitle.ForeColor = SystemColors.ButtonHighlight;
            lblMoviesTitle.Location = new Point(15, 8);
            lblMoviesTitle.Name = "lblMoviesTitle";
            lblMoviesTitle.Size = new Size(187, 25);
            lblMoviesTitle.TabIndex = 3;
            lblMoviesTitle.Text = "My Movie Collection";

            // btnBrowseMovies
            btnBrowseMovies.BackColor = Color.FromArgb(229, 9, 20);
            btnBrowseMovies.FlatAppearance.BorderSize = 0;
            btnBrowseMovies.FlatStyle = FlatStyle.Flat;
            btnBrowseMovies.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnBrowseMovies.ForeColor = Color.White;
            btnBrowseMovies.Location = new Point(20, 157);
            btnBrowseMovies.Name = "btnBrowseMovies";
            btnBrowseMovies.Size = new Size(160, 45);
            btnBrowseMovies.TabIndex = 5;
            btnBrowseMovies.Text = "Browse Movies";
            btnBrowseMovies.UseVisualStyleBackColor = false;
            btnBrowseMovies.Click += btnBrowseMovies_Click;

            // btnLogout
            btnLogout.BackColor = Color.FromArgb(69, 69, 69);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(20, 500);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(160, 45);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // btnEditProfile
            btnEditProfile.BackColor = Color.FromArgb(69, 69, 69);
            btnEditProfile.FlatAppearance.BorderSize = 0;
            btnEditProfile.FlatStyle = FlatStyle.Flat;
            btnEditProfile.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnEditProfile.ForeColor = Color.White;
            btnEditProfile.Location = new Point(20, 224);
            btnEditProfile.Name = "btnEditProfile";
            btnEditProfile.Size = new Size(160, 45);
            btnEditProfile.TabIndex = 7;
            btnEditProfile.Text = "Edit Profile";
            btnEditProfile.UseVisualStyleBackColor = false;
            btnEditProfile.Click += btnEditProfile_Click;

            // pictureBox1
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(175, 125);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;

            // pnlSidebar
            pnlSidebar.BackColor = Color.FromArgb(20, 20, 20);
            pnlSidebar.Controls.Add(btnMovieStatistics);
            pnlSidebar.Controls.Add(btnMyCollections);
            pnlSidebar.Controls.Add(flowLayoutPanel1);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnEditProfile);
            pnlSidebar.Controls.Add(pictureBox1);
            pnlSidebar.Controls.Add(btnBrowseMovies);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(200, 700);
            pnlSidebar.TabIndex = 9;

            // btnMyCollections
            btnMyCollections.BackColor = Color.DarkRed;
            btnMyCollections.FlatAppearance.BorderSize = 0;
            btnMyCollections.FlatStyle = FlatStyle.Flat;
            btnMyCollections.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnMyCollections.ForeColor = Color.White;
            btnMyCollections.Location = new Point(20, 288);
            btnMyCollections.Name = "btnMyCollections";
            btnMyCollections.Size = new Size(160, 45);
            btnMyCollections.TabIndex = 9;
            btnMyCollections.Text = "My Collections";
            btnMyCollections.UseVisualStyleBackColor = false;

            // flowLayoutPanel1
            flowLayoutPanel1.BackColor = Color.Maroon;
            flowLayoutPanel1.Dock = DockStyle.Right;
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(5, 700);
            flowLayoutPanel1.TabIndex = 6;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;

            // pnlMain
            pnlMain.BackColor = Color.FromArgb(15, 15, 15);
            pnlMain.Controls.Add(pnlProfile);
            pnlMain.Controls.Add(pnlCollection);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Name = "pnlMain";
            pnlMain.TabIndex = 10;
            pnlMain.Paint += pnlMain_Paint;

            // pnlProfile
            pnlProfile.BackColor = Color.FromArgb(30, 30, 30);
            pnlProfile.Controls.Add(picProfile);
            pnlProfile.Controls.Add(lblWelcome);
            pnlProfile.Controls.Add(lblBalanceTitle);
            pnlProfile.Controls.Add(lblBalance);
            pnlProfile.Location = new Point(30, 20);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Size = new Size(700, 130);
            pnlProfile.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlProfile.TabIndex = 0;

            // picProfile
            picProfile.BackColor = Color.Transparent;
            picProfile.Location = new Point(22, 24);
            picProfile.Name = "picProfile";
            picProfile.Size = new Size(71, 62);
            picProfile.SizeMode = PictureBoxSizeMode.Zoom;
            picProfile.TabIndex = 3;
            picProfile.TabStop = false;

            // pnlCollection
            pnlCollection.BackColor = Color.FromArgb(30, 30, 30);
            pnlCollection.Controls.Add(flpMovies);
            pnlCollection.Controls.Add(lblMoviesTitle);
            pnlCollection.Location = new Point(30, 190);
            pnlCollection.Name = "pnlCollection";
            pnlCollection.Size = new Size(750, 350);
            pnlCollection.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlCollection.TabIndex = 5;

            // flpMovies
            flpMovies.AutoScroll = true;
            flpMovies.BackColor = Color.FromArgb(30, 30, 30);
            flpMovies.Location = new Point(15, 40);
            flpMovies.Name = "flpMovies";
            flpMovies.Size = new Size(720, 290);
            flpMovies.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            flpMovies.TabIndex = 6;
            flpMovies.Paint += flpMovies_Paint;

            // btnMovieStatistics
            btnMovieStatistics.BackColor = Color.DarkRed;
            btnMovieStatistics.FlatAppearance.BorderSize = 0;
            btnMovieStatistics.FlatStyle = FlatStyle.Flat;
            btnMovieStatistics.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnMovieStatistics.ForeColor = Color.White;
            btnMovieStatistics.Location = new Point(20, 350);
            btnMovieStatistics.Name = "btnMovieStatistics";
            btnMovieStatistics.Size = new Size(160, 45);
            btnMovieStatistics.TabIndex = 10;
            btnMovieStatistics.Text = "Movie Statistics";
            btnMovieStatistics.UseVisualStyleBackColor = false;

            // DashboardForm
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 15, 15);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1000, 620);
            MinimumSize = new Size(1000, 620);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            DoubleBuffered = true;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TRISYNEMA";
            Load += DashboardForm_Load;

            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlSidebar.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            pnlProfile.ResumeLayout(false);
            pnlProfile.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProfile).EndInit();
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
        private PictureBox picProfile;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnMyCollections;
        private Button btnMovieStatistics;
    }
}
