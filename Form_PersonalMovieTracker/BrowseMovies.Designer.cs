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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BrowseMoviesForm));
            lblTitle = new Label();
            lblSearch = new Label();
            btnSearch = new Button();
            btnPurchase = new Button();
            btnBack = new Button();
            label7 = new Label();
            pnlSearch = new Panel();
            flpMovies = new FlowLayoutPanel();
            txtSearch = new TextBox();
            pnlSearch.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ButtonHighlight;
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(173, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "TRISYNEMA";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.BackColor = Color.FromArgb(64, 64, 64);
            lblSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            lblSearch.ForeColor = SystemColors.ButtonHighlight;
            lblSearch.Location = new Point(14, 11);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(153, 28);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "What to watch";
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            btnSearch.ForeColor = SystemColors.ActiveCaptionText;
            btnSearch.Location = new Point(728, 42);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 37);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click_1;
            // 
            // btnPurchase
            // 
            btnPurchase.BackColor = Color.Maroon;
            btnPurchase.FlatAppearance.BorderSize = 0;
            btnPurchase.FlatStyle = FlatStyle.Flat;
            btnPurchase.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            btnPurchase.ForeColor = SystemColors.Control;
            btnPurchase.Location = new Point(109, 487);
            btnPurchase.Name = "btnPurchase";
            btnPurchase.Size = new Size(136, 38);
            btnPurchase.TabIndex = 6;
            btnPurchase.Text = "Purchase";
            btnPurchase.UseVisualStyleBackColor = false;
            btnPurchase.Click += btnPurchase_Click;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            btnBack.ForeColor = SystemColors.ActiveCaptionText;
            btnBack.Location = new Point(266, 487);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(136, 38);
            btnBack.TabIndex = 7;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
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
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.FromArgb(64, 64, 64);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Location = new Point(18, 53);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(852, 95);
            pnlSearch.TabIndex = 16;
            pnlSearch.Paint += panel1_Paint;
            // 
            // flpMovies
            // 
            flpMovies.AutoScroll = true;
            flpMovies.Location = new Point(18, 184);
            flpMovies.Name = "flpMovies";
            flpMovies.Padding = new Padding(10);
            flpMovies.Size = new Size(852, 263);
            flpMovies.TabIndex = 17;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(24, 50);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(679, 27);
            txtSearch.TabIndex = 4;
            // 
            // BrowseMoviesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 20, 20);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(882, 553);
            Controls.Add(flpMovies);
            Controls.Add(label7);
            Controls.Add(btnBack);
            Controls.Add(btnPurchase);
            Controls.Add(lblTitle);
            Controls.Add(pnlSearch);
            Name = "BrowseMoviesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Browse Movies";
            Load += BrowseMoviesForm_Load;
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSearch;
        private Button btnSearch;
        private Button btnPurchase;
        private Button btnBack;
        private Label label7;
        private Panel pnlSearch;
        private FlowLayoutPanel flpMovies;
        private TextBox txtSearch;
    }
}