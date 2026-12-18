
namespace Form_PersonalMovieTracker
{
    partial class MovieStatisticsForm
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
            lblFormTitle = new Label();
            lblTotalMovies = new Label();
            lblPurchased = new Label();
            lblWatched = new Label();
            lblFavorites = new Label();
            lblWatchLater = new Label();
            pnlStatistics = new Panel();
            pnlProgress = new Panel();
            btnRefresh = new Button();
            btnBack = new Button();
            SuspendLayout();

            // lblFormTitle
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.White;
            lblFormTitle.Location = new Point(30, 25);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(400, 41);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Movie Statistics & Insights";

            // lblTotalMovies
            lblTotalMovies.AutoSize = true;
            lblTotalMovies.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalMovies.ForeColor = Color.White;
            lblTotalMovies.Location = new Point(30, 92);
            lblTotalMovies.Name = "lblTotalMovies";
            lblTotalMovies.Size = new Size(130, 25);
            lblTotalMovies.TabIndex = 1;
            lblTotalMovies.Text = "Total Movies: 0";

            // lblPurchased
            lblPurchased.AutoSize = true;
            lblPurchased.Font = new Font("Segoe UI", 10F);
            lblPurchased.ForeColor = Color.White;
            lblPurchased.Location = new Point(30, 137);
            lblPurchased.Name = "lblPurchased";
            lblPurchased.Size = new Size(105, 23);
            lblPurchased.TabIndex = 2;
            lblPurchased.Text = "Purchased: 0";

            // lblWatched
            lblWatched.AutoSize = true;
            lblWatched.Font = new Font("Segoe UI", 10F);
            lblWatched.ForeColor = Color.White;
            lblWatched.Location = new Point(30, 176);
            lblWatched.Name = "lblWatched";
            lblWatched.Size = new Size(95, 23);
            lblWatched.TabIndex = 3;
            lblWatched.Text = "Watched: 0";

            // lblFavorites
            lblFavorites.AutoSize = true;
            lblFavorites.Font = new Font("Segoe UI", 10F);
            lblFavorites.ForeColor = Color.White;
            lblFavorites.Location = new Point(30, 222);
            lblFavorites.Name = "lblFavorites";
            lblFavorites.Size = new Size(95, 23);
            lblFavorites.TabIndex = 4;
            lblFavorites.Text = "Favorites: 0";

            // lblWatchLater
            lblWatchLater.AutoSize = true;
            lblWatchLater.Font = new Font("Segoe UI", 10F);
            lblWatchLater.ForeColor = Color.White;
            lblWatchLater.Location = new Point(30, 260);
            lblWatchLater.Name = "lblWatchLater";
            lblWatchLater.Size = new Size(115, 23);
            lblWatchLater.TabIndex = 5;
            lblWatchLater.Text = "Watch Later: 0";

            // pnlStatistics
            pnlStatistics.BackColor = Color.FromArgb(25, 25, 25);
            pnlStatistics.Location = new Point(200, 100);
            pnlStatistics.Name = "pnlStatistics";
            pnlStatistics.Size = new Size(750, 260);
            pnlStatistics.TabIndex = 6;

            // pnlProgress
            pnlProgress.BackColor = Color.FromArgb(25, 25, 25);
            pnlProgress.Location = new Point(30, 350);
            pnlProgress.Name = "pnlProgress";
            pnlProgress.Size = new Size(220, 220);
            pnlProgress.TabIndex = 7;

            // btnRefresh
            btnRefresh.BackColor = Color.FromArgb(229, 9, 20);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.Location = new Point(30, 300);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 38);
            btnRefresh.TabIndex = 8;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;

            // btnBack
            btnBack.BackColor = Color.FromArgb(55, 55, 55);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.ForeColor = Color.White;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.Location = new Point(150, 300);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 38);
            btnBack.TabIndex = 9;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;

            // MovieStatisticsForm
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 15, 15);
            ClientSize = new Size(1000, 650);
            Controls.Add(btnBack);
            Controls.Add(btnRefresh);
            Controls.Add(pnlProgress);
            Controls.Add(pnlStatistics);
            Controls.Add(lblWatchLater);
            Controls.Add(lblFavorites);
            Controls.Add(lblWatched);
            Controls.Add(lblPurchased);
            Controls.Add(lblTotalMovies);
            Controls.Add(lblFormTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MovieStatisticsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TRISYNEMA - Movie Statistics";

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFormTitle;
        private Label lblTotalMovies;
        private Label lblPurchased;
        private Label lblWatched;
        private Label lblFavorites;
        private Label lblWatchLater;
        private Panel pnlStatistics;
        private Panel pnlProgress;
        private Button btnRefresh;
        private Button btnBack;
    }
}
