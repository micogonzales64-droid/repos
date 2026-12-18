
namespace Form_PersonalMovieTracker
{
    partial class MyMovieCollectionForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblMovieName = new Label();
            lblDescription = new Label();
            btnAddMovie = new Button();
            btnClear = new Button();
            btnBack = new Button();
            lblAddMovie = new Label();
            dgvMyMovies = new DataGridView();
            pnlAddMovie = new Panel();
            cmbMovieStatus = new ComboBox();
            txtDescription = new TextBox();
            txtMovieTitle = new TextBox();
            pnlCollection = new Panel();
            lblCollectionTitle = new Label();
            lblTitle = new Label();
            lblTotalMovies = new Label();
            lblSubtitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMyMovies).BeginInit();
            pnlAddMovie.SuspendLayout();
            pnlCollection.SuspendLayout();
            SuspendLayout();

            // FORM
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(12, 12, 12);
            ClientSize = new Size(1200, 800);
            MinimumSize = new Size(1200, 800);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            Text = "TRISYNEMA - My Movie Collection";

            // TITLE
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(40, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "My Movie Collection";

            // SUBTITLE
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(150, 150, 150);
            lblSubtitle.Location = new Point(44, 80);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Manage and organize your personal movie library.";

            // ADD MOVIE PANEL
            pnlAddMovie.BackColor = Color.FromArgb(25, 25, 25);
            pnlAddMovie.Location = new Point(40, 135);
            pnlAddMovie.Name = "pnlAddMovie";
            pnlAddMovie.Size = new Size(330, 490);
            pnlAddMovie.TabIndex = 12;

            // ADD MOVIE TITLE
            lblAddMovie.AutoSize = true;
            lblAddMovie.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblAddMovie.ForeColor = Color.White;
            lblAddMovie.Location = new Point(22, 22);
            lblAddMovie.Name = "lblAddMovie";
            lblAddMovie.Text = "Add Movie";

            // MOVIE NAME LABEL
            lblMovieName.AutoSize = true;
            lblMovieName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMovieName.ForeColor = Color.White;
            lblMovieName.Location = new Point(22, 85);
            lblMovieName.Name = "lblMovieName";
            lblMovieName.Text = "Movie Title";

            // MOVIE TITLE INPUT
            txtMovieTitle.BackColor = Color.FromArgb(40, 40, 40);
            txtMovieTitle.BorderStyle = BorderStyle.FixedSingle;
            txtMovieTitle.Font = new Font("Segoe UI", 10F);
            txtMovieTitle.ForeColor = Color.White;
            txtMovieTitle.Location = new Point(22, 115);
            txtMovieTitle.Name = "txtMovieTitle";
            txtMovieTitle.Size = new Size(285, 30);
            txtMovieTitle.TabIndex = 11;

            // DESCRIPTION LABEL
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDescription.ForeColor = Color.White;
            lblDescription.Location = new Point(22, 165);
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Description";

            // DESCRIPTION INPUT
            txtDescription.BackColor = Color.FromArgb(40, 40, 40);
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.ForeColor = Color.White;
            txtDescription.Location = new Point(22, 195);
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(285, 125);
            txtDescription.TabIndex = 12;

            // STATUS COMBOBOX
            cmbMovieStatus.BackColor = Color.FromArgb(40, 40, 40);
            cmbMovieStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMovieStatus.FlatStyle = FlatStyle.Flat;
            cmbMovieStatus.Font = new Font("Segoe UI", 10F);
            cmbMovieStatus.ForeColor = Color.White;
            cmbMovieStatus.Location = new Point(22, 365);
            cmbMovieStatus.Name = "cmbMovieStatus";
            cmbMovieStatus.Size = new Size(285, 30);
            cmbMovieStatus.TabIndex = 13;

            // ADD BUTTON
            btnAddMovie.BackColor = Color.FromArgb(190, 25, 35);
            btnAddMovie.FlatStyle = FlatStyle.Flat;
            btnAddMovie.FlatAppearance.BorderSize = 0;
            btnAddMovie.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddMovie.ForeColor = Color.White;
            btnAddMovie.Location = new Point(22, 425);
            btnAddMovie.Name = "btnAddMovie";
            btnAddMovie.Size = new Size(175, 40);
            btnAddMovie.Text = "Add Movie";
            btnAddMovie.UseVisualStyleBackColor = false;
            btnAddMovie.Cursor = Cursors.Hand;

            // CLEAR BUTTON
            btnClear.BackColor = Color.FromArgb(55, 55, 55);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(207, 425);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 40);
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Cursor = Cursors.Hand;

            // BACK BUTTON
            btnBack.BackColor = Color.FromArgb(35, 35, 35);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(22, 660);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(110, 38);
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Cursor = Cursors.Hand;

            // COLLECTION PANEL
            pnlCollection.BackColor = Color.FromArgb(25, 25, 25);
            pnlCollection.Location = new Point(400, 135);
            pnlCollection.Name = "pnlCollection";
            pnlCollection.Size = new Size(760, 490);
            pnlCollection.TabIndex = 13;

            // COLLECTION TITLE
            lblCollectionTitle.AutoSize = true;
            lblCollectionTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblCollectionTitle.ForeColor = Color.White;
            lblCollectionTitle.Location = new Point(25, 22);
            lblCollectionTitle.Name = "lblCollectionTitle";
            lblCollectionTitle.Text = "Your Collection";

            // TOTAL MOVIES
            lblTotalMovies.AutoSize = true;
            lblTotalMovies.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalMovies.ForeColor = Color.FromArgb(220, 45, 55);
            lblTotalMovies.Location = new Point(25, 450);
            lblTotalMovies.Name = "lblTotalMovies";
            lblTotalMovies.Text = "Total Movies: 0";

            // MOVIE GRID
            dgvMyMovies.AllowUserToAddRows = false;
            dgvMyMovies.AllowUserToDeleteRows = false;
            dgvMyMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMyMovies.BackgroundColor = Color.FromArgb(25, 25, 25);
            dgvMyMovies.BorderStyle = BorderStyle.None;
            dgvMyMovies.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMyMovies.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvMyMovies.ColumnHeadersHeight = 45;
            dgvMyMovies.EnableHeadersVisualStyles = false;
            dgvMyMovies.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);
            dgvMyMovies.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMyMovies.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvMyMovies.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(40, 40, 40);
            dgvMyMovies.DefaultCellStyle.BackColor = Color.FromArgb(25, 25, 25);
            dgvMyMovies.DefaultCellStyle.ForeColor = Color.White;
            dgvMyMovies.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvMyMovies.DefaultCellStyle.SelectionBackColor = Color.FromArgb(65, 30, 32);
            dgvMyMovies.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvMyMovies.DefaultCellStyle.Padding = new Padding(5);
            dgvMyMovies.GridColor = Color.FromArgb(50, 50, 50);
            dgvMyMovies.Location = new Point(25, 75);
            dgvMyMovies.MultiSelect = false;
            dgvMyMovies.Name = "dgvMyMovies";
            dgvMyMovies.ReadOnly = true;
            dgvMyMovies.RowHeadersVisible = false;
            dgvMyMovies.RowTemplate.Height = 42;
            dgvMyMovies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyMovies.Size = new Size(710, 355);
            dgvMyMovies.TabIndex = 11;

            // ADD CONTROLS
            pnlAddMovie.Controls.Add(lblAddMovie);
            pnlAddMovie.Controls.Add(lblMovieName);
            pnlAddMovie.Controls.Add(txtMovieTitle);
            pnlAddMovie.Controls.Add(lblDescription);
            pnlAddMovie.Controls.Add(txtDescription);
            pnlAddMovie.Controls.Add(cmbMovieStatus);
            pnlAddMovie.Controls.Add(btnAddMovie);
            pnlAddMovie.Controls.Add(btnClear);

            pnlCollection.Controls.Add(lblCollectionTitle);
            pnlCollection.Controls.Add(dgvMyMovies);
            pnlCollection.Controls.Add(lblTotalMovies);

            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlAddMovie);
            Controls.Add(pnlCollection);
            Controls.Add(btnBack);

            ((System.ComponentModel.ISupportInitialize)dgvMyMovies).EndInit();
            pnlAddMovie.ResumeLayout(false);
            pnlAddMovie.PerformLayout();
            pnlCollection.ResumeLayout(false);
            pnlCollection.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMovieName;
        private Label lblDescription;
        private Button btnAddMovie;
        private Button btnClear;
        private Button btnBack;
        private Label lblAddMovie;
        private DataGridView dgvMyMovies;
        private Panel pnlAddMovie;
        private Panel pnlCollection;
        private Label lblCollectionTitle;
        private Label lblTitle;
        private TextBox txtDescription;
        private TextBox txtMovieTitle;
        private ComboBox cmbMovieStatus;
        private Label lblTotalMovies;
        private Label lblSubtitle;
    }
}
