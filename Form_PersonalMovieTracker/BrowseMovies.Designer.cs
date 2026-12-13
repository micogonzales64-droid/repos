namespace Form_PersonalMovieTracker
{
    partial class BrowseMoviesForm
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
            lblTitle = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            lstMovies = new ListBox();
            lblMoviePrice = new Label();
            btnPurchase = new Button();
            btnBack = new Button();
            lblMovieDetailsTitle = new Label();
            lblMovieTitle = new Label();
            lblGenre = new Label();
            lblReleaseYear = new Label();
            lblDescription = new Label();
            lblMovieDescription = new Label();
            label7 = new Label();
            btnViewDetails = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ButtonHighlight;
            lblTitle.Location = new Point(12, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(210, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Browse Movies";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            lblSearch.ForeColor = SystemColors.ButtonHighlight;
            lblSearch.Location = new Point(12, 75);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(150, 28);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search Movies:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            txtSearch.ForeColor = SystemColors.ActiveCaptionText;
            txtSearch.Location = new Point(177, 75);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(447, 34);
            txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            btnSearch.ForeColor = SystemColors.ActiveCaptionText;
            btnSearch.Location = new Point(646, 75);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 37);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click_1;
            // 
            // lstMovies
            // 
            lstMovies.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            lstMovies.ForeColor = SystemColors.ActiveCaptionText;
            lstMovies.FormattingEnabled = true;
            lstMovies.Location = new Point(12, 141);
            lstMovies.Name = "lstMovies";
            lstMovies.Size = new Size(257, 228);
            lstMovies.TabIndex = 4;
            lstMovies.SelectedIndexChanged += lstMovies_SelectedIndexChanged;
            // 
            // lblMoviePrice
            // 
            lblMoviePrice.AutoSize = true;
            lblMoviePrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            lblMoviePrice.ForeColor = SystemColors.ButtonHighlight;
            lblMoviePrice.Location = new Point(12, 384);
            lblMoviePrice.Name = "lblMoviePrice";
            lblMoviePrice.Size = new Size(180, 28);
            lblMoviePrice.TabIndex = 5;
            lblMoviePrice.Text = "Movie Price: ₱100";
            // 
            // btnPurchase
            // 
            btnPurchase.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            btnPurchase.ForeColor = SystemColors.ActiveCaptionText;
            btnPurchase.Location = new Point(12, 426);
            btnPurchase.Name = "btnPurchase";
            btnPurchase.Size = new Size(136, 38);
            btnPurchase.TabIndex = 6;
            btnPurchase.Text = "Purchase";
            btnPurchase.UseVisualStyleBackColor = true;
            btnPurchase.Click += btnPurchase_Click;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            btnBack.ForeColor = SystemColors.ActiveCaptionText;
            btnBack.Location = new Point(154, 426);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(136, 38);
            btnBack.TabIndex = 7;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // lblMovieDetailsTitle
            // 
            lblMovieDetailsTitle.AutoSize = true;
            lblMovieDetailsTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMovieDetailsTitle.ForeColor = SystemColors.ButtonHighlight;
            lblMovieDetailsTitle.Location = new Point(330, 141);
            lblMovieDetailsTitle.Name = "lblMovieDetailsTitle";
            lblMovieDetailsTitle.Size = new Size(181, 31);
            lblMovieDetailsTitle.TabIndex = 8;
            lblMovieDetailsTitle.Text = "MOVIE DETAILS";
            // 
            // lblMovieTitle
            // 
            lblMovieTitle.AutoSize = true;
            lblMovieTitle.Font = new Font("Segoe UI", 10.8F);
            lblMovieTitle.ForeColor = SystemColors.ButtonHighlight;
            lblMovieTitle.Location = new Point(342, 198);
            lblMovieTitle.Name = "lblMovieTitle";
            lblMovieTitle.Size = new Size(107, 25);
            lblMovieTitle.TabIndex = 9;
            lblMovieTitle.Text = "Movie Title: ";
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.Font = new Font("Segoe UI", 10.8F);
            lblGenre.ForeColor = SystemColors.ButtonHighlight;
            lblGenre.Location = new Point(342, 244);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(62, 25);
            lblGenre.TabIndex = 10;
            lblGenre.Text = "Genre:";
            // 
            // lblReleaseYear
            // 
            lblReleaseYear.AutoSize = true;
            lblReleaseYear.Font = new Font("Segoe UI", 10.8F);
            lblReleaseYear.ForeColor = SystemColors.ButtonHighlight;
            lblReleaseYear.Location = new Point(342, 289);
            lblReleaseYear.Name = "lblReleaseYear";
            lblReleaseYear.Size = new Size(111, 25);
            lblReleaseYear.TabIndex = 11;
            lblReleaseYear.Text = "Release Year:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10.8F);
            lblDescription.ForeColor = SystemColors.ButtonHighlight;
            lblDescription.Location = new Point(347, 344);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(106, 25);
            lblDescription.TabIndex = 12;
            lblDescription.Text = "Description:";
            // 
            // lblMovieDescription
            // 
            lblMovieDescription.Font = new Font("Segoe UI", 10.8F);
            lblMovieDescription.ForeColor = SystemColors.ButtonHighlight;
            lblMovieDescription.Location = new Point(342, 386);
            lblMovieDescription.Name = "lblMovieDescription";
            lblMovieDescription.Size = new Size(369, 158);
            lblMovieDescription.TabIndex = 13;
            lblMovieDescription.Text = "Select movie to view details";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F);
            label7.ForeColor = SystemColors.ButtonHighlight;
            label7.Location = new Point(545, 487);
            label7.Name = "label7";
            label7.Size = new Size(0, 25);
            label7.TabIndex = 14;
            // 
            // btnViewDetails
            // 
            btnViewDetails.Location = new Point(747, 383);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(123, 29);
            btnViewDetails.TabIndex = 15;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = true;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // BrowseMoviesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(882, 553);
            Controls.Add(btnViewDetails);
            Controls.Add(label7);
            Controls.Add(lblMovieDescription);
            Controls.Add(lblDescription);
            Controls.Add(lblReleaseYear);
            Controls.Add(lblGenre);
            Controls.Add(lblMovieTitle);
            Controls.Add(lblMovieDetailsTitle);
            Controls.Add(btnBack);
            Controls.Add(btnPurchase);
            Controls.Add(lblMoviePrice);
            Controls.Add(lstMovies);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(lblTitle);
            Name = "BrowseMoviesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Browse Movies";
            Load += BrowseMoviesForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private ListBox lstMovies;
        private Label lblMoviePrice;
        private Button btnPurchase;
        private Button btnBack;
        private Label lblMovieDetailsTitle;
        private Label lblMovieTitle;
        private Label lblGenre;
        private Label lblReleaseYear;
        private Label lblDescription;
        private Label lblMovieDescription;
        private Label label7;
        private Button btnViewDetails;
    }
}