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
            lstMovies.Size = new Size(413, 228);
            lstMovies.TabIndex = 4;
            // 
            // lblMoviePrice
            // 
            lblMoviePrice.AutoSize = true;
            lblMoviePrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            lblMoviePrice.ForeColor = SystemColors.ButtonHighlight;
            lblMoviePrice.Location = new Point(26, 391);
            lblMoviePrice.Name = "lblMoviePrice";
            lblMoviePrice.Size = new Size(180, 28);
            lblMoviePrice.TabIndex = 5;
            lblMoviePrice.Text = "Movie Price: ₱100";
            // 
            // btnPurchase
            // 
            btnPurchase.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            btnPurchase.ForeColor = SystemColors.ActiveCaptionText;
            btnPurchase.Location = new Point(26, 454);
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
            btnBack.Location = new Point(230, 454);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(157, 38);
            btnBack.TabIndex = 7;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // BrowseMoviesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(882, 553);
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
    }
}