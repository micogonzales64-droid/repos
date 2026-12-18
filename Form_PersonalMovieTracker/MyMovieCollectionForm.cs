
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using Form_PersonalMovieTracker.API;
using Form_PersonalMovieTracker.Models;

namespace Form_PersonalMovieTracker
{
    public partial class MyMovieCollectionForm : Form
    {
        private readonly MovieApiService movieApiService;
        private List<UserMovie> userMovies = new List<UserMovie>();
        private bool isLoading = false;

        public MyMovieCollectionForm()
        {
            InitializeComponent();

            movieApiService = new MovieApiService();

            txtMovieTitle.BringToFront();
            txtDescription.BringToFront();

            ConfigureStatusComboBox();
            ConfigureMovieGrid();
            ApplyMinimalistDesign();

            btnAddMovie.Click += btnAddMovie_Click;
            btnClear.Click += btnClear_Click;
            btnBack.Click += btnBack_Click;

            dgvMyMovies.CellValueChanged += dgvMyMovies_CellValueChanged;

            dgvMyMovies.CurrentCellDirtyStateChanged +=
                dgvMyMovies_CurrentCellDirtyStateChanged;

            dgvMyMovies.CellContentClick += dgvMyMovies_CellContentClick;

            dgvMyMovies.DataError += (s, e) =>
            {
                e.ThrowException = false;
            };

            Load += MyMovieCollectionForm_Load;
            Resize += MyMovieCollectionForm_Resize;
        }

        // MINIMALIST DESIGN
        private void ApplyMinimalistDesign()
        {
            BackColor = Color.FromArgb(18, 18, 18);

            pnlAddMovie.BackColor = Color.FromArgb(30, 30, 30);
            pnlCollection.BackColor = Color.FromArgb(30, 30, 30);

            lblTitle.ForeColor = Color.FromArgb(245, 245, 245);
            lblSubtitle.ForeColor = Color.FromArgb(155, 155, 155);

            lblAddMovie.ForeColor = Color.White;
            lblCollectionTitle.ForeColor = Color.White;
            lblMovieName.ForeColor = Color.FromArgb(220, 220, 220);
            lblDescription.ForeColor = Color.FromArgb(220, 220, 220);

            lblTotalMovies.ForeColor = Color.FromArgb(200, 65, 75);
            lblTotalMovies.BackColor = Color.FromArgb(30, 30, 30);

            StyleTextBox(txtMovieTitle);
            StyleTextBox(txtDescription);

            cmbMovieStatus.BackColor = Color.FromArgb(42, 42, 42);
            cmbMovieStatus.ForeColor = Color.White;
            cmbMovieStatus.FlatStyle = FlatStyle.Flat;

            StyleButton(
                btnAddMovie,
                Color.FromArgb(170, 42, 52),
                Color.FromArgb(195, 55, 65)
            );

            StyleButton(
                btnClear,
                Color.FromArgb(48, 48, 48),
                Color.FromArgb(65, 65, 65)
            );

            StyleButton(
                btnBack,
                Color.FromArgb(48, 48, 48),
                Color.FromArgb(65, 65, 65)
            );

            ApplyRoundedCorners(pnlAddMovie, 12);
            ApplyRoundedCorners(pnlCollection, 12);

            ApplyRoundedCorners(btnAddMovie, 10);
            ApplyRoundedCorners(btnClear, 10);
            ApplyRoundedCorners(btnBack, 10);
        }

        private void StyleTextBox(TextBox textBox)
        {
            textBox.BackColor = Color.FromArgb(42, 42, 42);
            textBox.ForeColor = Color.White;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = new Font("Segoe UI", 10F);
        }

        private void StyleButton(
            Button button,
            Color normalColor,
            Color hoverColor)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = normalColor;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;

            button.MouseEnter += (s, e) =>
            {
                button.BackColor = hoverColor;
            };

            button.MouseLeave += (s, e) =>
            {
                button.BackColor = normalColor;
            };
        }

        private void ApplyRoundedCorners(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0)
                return;

            using GraphicsPath path = new GraphicsPath();

            int diameter = radius * 2;

            path.AddArc(0, 0, diameter, diameter, 180, 90);
            path.AddArc(
                control.Width - diameter,
                0,
                diameter,
                diameter,
                270,
                90
            );

            path.AddArc(
                control.Width - diameter,
                control.Height - diameter,
                diameter,
                diameter,
                0,
                90
            );

            path.AddArc(
                0,
                control.Height - diameter,
                diameter,
                diameter,
                90,
                90
            );

            path.CloseFigure();

            Region oldRegion = control.Region;
            control.Region = new Region(path);
            oldRegion?.Dispose();
        }

        private void MyMovieCollectionForm_Resize(object? sender, EventArgs e)
        {
            ApplyRoundedCorners(pnlAddMovie, 12);
            ApplyRoundedCorners(pnlCollection, 12);

            ApplyRoundedCorners(btnAddMovie, 10);
            ApplyRoundedCorners(btnClear, 10);
            ApplyRoundedCorners(btnBack, 10);
        }

        private void ConfigureStatusComboBox()
        {
            cmbMovieStatus.Items.Clear();
            cmbMovieStatus.Items.Add("Watched");
            cmbMovieStatus.Items.Add("Favorite");
            cmbMovieStatus.Items.Add("Watch Later");

            cmbMovieStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMovieStatus.SelectedIndex = 2;
        }

        private async void MyMovieCollectionForm_Load(
            object? sender, EventArgs e)
        {
            MyMovieCollectionForm_Resize(sender, e);
            await LoadUserMovies();
        }

        private void ConfigureMovieGrid()
        {
            dgvMyMovies.AutoGenerateColumns = false;
            dgvMyMovies.Columns.Clear();

            dgvMyMovies.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvMyMovies.ReadOnly = false;

            dgvMyMovies.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colUserMovieID",
                HeaderText = "ID",
                DataPropertyName = "UserMovieID",
                Visible = false,
                ReadOnly = true
            });

            dgvMyMovies.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTitle",
                HeaderText = "Movie Title",
                DataPropertyName = "CustomTitle",
                FillWeight = 150,
                ReadOnly = true
            });

            DataGridViewComboBoxColumn statusColumn =
                new DataGridViewComboBoxColumn
                {
                    Name = "colStatus",
                    HeaderText = "Status",
                    FillWeight = 110,
                    DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox,
                    DisplayStyleForCurrentCellOnly = false,
                    FlatStyle = FlatStyle.Standard,
                    ReadOnly = false,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };

            statusColumn.Items.AddRange(
                "Purchased",
                "Watched",
                "Favorite",
                "Watch Later"
            );

            dgvMyMovies.Columns.Add(statusColumn);

            dgvMyMovies.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colEdit",
                HeaderText = "Edit",
                Text = "Edit",
                UseColumnTextForButtonValue = true,
                FillWeight = 70
            });

            dgvMyMovies.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colDetails",
                HeaderText = "Details",
                Text = "View",
                UseColumnTextForButtonValue = true,
                FillWeight = 70
            });

            dgvMyMovies.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colDelete",
                HeaderText = "Action",
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                FillWeight = 70
            });

            dgvMyMovies.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvMyMovies.AllowUserToAddRows = false;
            dgvMyMovies.RowHeadersVisible = false;

            dgvMyMovies.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvMyMovies.BackgroundColor = Color.FromArgb(30, 30, 30);
            dgvMyMovies.BorderStyle = BorderStyle.None;
            dgvMyMovies.GridColor = Color.FromArgb(48, 48, 48);
            dgvMyMovies.EnableHeadersVisualStyles = false;

            dgvMyMovies.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(42, 42, 42);

            dgvMyMovies.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvMyMovies.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvMyMovies.DefaultCellStyle.BackColor =
                Color.FromArgb(30, 30, 30);

            dgvMyMovies.DefaultCellStyle.ForeColor = Color.White;

            dgvMyMovies.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(65, 38, 40);

            dgvMyMovies.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvMyMovies.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);

            dgvMyMovies.RowTemplate.Height = 42;
            dgvMyMovies.ColumnHeadersHeight = 45;
        }

        private async Task LoadUserMovies()
        {
            try
            {
                isLoading = true;

                userMovies = await movieApiService.GetUserMovies();

                lblTotalMovies.Text =
                    "Total Movies: " + userMovies.Count;

                dgvMyMovies.DataSource = null;
                dgvMyMovies.DataSource = userMovies;

                foreach (DataGridViewRow row in dgvMyMovies.Rows)
                {
                    UserMovie? movie =
                        row.DataBoundItem as UserMovie;

                    if (movie == null)
                        continue;

                    row.Cells["colStatus"].Value =
                        GetMovieStatus(movie);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load your movie collection.\n\n" + ex.Message,
                    "TRISYNEMA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                isLoading = false;
            }
        }

        private string GetMovieStatus(UserMovie movie)
        {
            if (movie.IsPurchased)
                return "Purchased";

            if (movie.IsWatched)
                return "Watched";

            if (movie.IsFavorite)
                return "Favorite";

            return "Watch Later";
        }

        private void SetMovieStatus(UserMovie movie, string status)
        {
            movie.IsPurchased = status == "Purchased";
            movie.IsWatched = status == "Watched";
            movie.IsFavorite = status == "Favorite";
            movie.IsWatchLater = status == "Watch Later";
        }

        private void dgvMyMovies_CurrentCellDirtyStateChanged(
            object? sender, EventArgs e)
        {
            if (dgvMyMovies.IsCurrentCellDirty &&
                dgvMyMovies.CurrentCell is DataGridViewComboBoxCell)
            {
                dgvMyMovies.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        private async void dgvMyMovies_CellValueChanged(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (isLoading || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvMyMovies.Columns[e.ColumnIndex].Name != "colStatus")
                return;

            UserMovie? movie =
                dgvMyMovies.Rows[e.RowIndex].DataBoundItem as UserMovie;

            if (movie == null)
                return;

            string selectedStatus =
                Convert.ToString(
                    dgvMyMovies.Rows[e.RowIndex]
                        .Cells["colStatus"].Value) ?? "";

            SetMovieStatus(movie, selectedStatus);

            try
            {
                await movieApiService.UpdateUserMovie(movie);
                await LoadUserMovies();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update movie status.\n\n" + ex.Message,
                    "TRISYNEMA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                await LoadUserMovies();
            }
        }

        private async void btnAddMovie_Click(
            object? sender, EventArgs e)
        {
            string movieTitle = txtMovieTitle.Text.Trim();
            string description = txtDescription.Text.Trim();

            string selectedStatus =
                cmbMovieStatus.SelectedItem?.ToString()
                ?? "Watch Later";

            if (string.IsNullOrWhiteSpace(movieTitle))
            {
                MessageBox.Show(
                    "Please enter a movie title.",
                    "Missing Movie Title",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtMovieTitle.Focus();
                return;
            }

            UserMovie newMovie = new UserMovie
            {
                MovieID = null,
                CustomTitle = movieTitle,
                Description = description
            };

            SetMovieStatus(newMovie, selectedStatus);

            try
            {
                await movieApiService.AddUserMovie(newMovie);

                MessageBox.Show(
                    "Movie added to your collection!",
                    "TRISYNEMA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ClearFields();
                await LoadUserMovies();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to add movie.\n\n" + ex.Message,
                    "TRISYNEMA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtMovieTitle.Clear();
            txtDescription.Clear();
            cmbMovieStatus.SelectedIndex = 2;
            txtMovieTitle.Focus();
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private async void dgvMyMovies_CellContentClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string columnName =
                dgvMyMovies.Columns[e.ColumnIndex].Name;

            UserMovie? movie =
                dgvMyMovies.Rows[e.RowIndex].DataBoundItem as UserMovie;

            if (movie == null)
                return;

            if (columnName == "colEdit")
            {
                bool isCatalogMovie = movie.MovieID.HasValue;

                using Form editForm = new Form
                {
                    Text = "Edit Movie Details",
                    Size = new Size(420, 390),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                Label lblTitle = new Label
                {
                    Text = "Movie Title",
                    Left = 20,
                    Top = 20,
                    AutoSize = true
                };

                TextBox txtEditTitle = new TextBox
                {
                    Left = 20,
                    Top = 45,
                    Width = 360,
                    Text = movie.CustomTitle ?? "",
                    ReadOnly = isCatalogMovie
                };

                Label lblDescription = new Label
                {
                    Text = "Description",
                    Left = 20,
                    Top = 85,
                    AutoSize = true
                };

                TextBox txtEditDescription = new TextBox
                {
                    Left = 20,
                    Top = 110,
                    Width = 360,
                    Height = 110,
                    Multiline = true,
                    ScrollBars = ScrollBars.Vertical,
                    Text = movie.Description ?? "",
                    ReadOnly = isCatalogMovie
                };

                Label lblStatus = new Label
                {
                    Text = "Movie Status",
                    Left = 20,
                    Top = 235,
                    AutoSize = true
                };

                ComboBox cmbEditStatus = new ComboBox
                {
                    Left = 20,
                    Top = 260,
                    Width = 360,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };

                if (isCatalogMovie)
                {
                    cmbEditStatus.Items.AddRange(new object[]
                    {
                        "Purchased",
                        "Watched",
                        "Favorite",
                        "Watch Later"
                    });
                }
                else
                {
                    cmbEditStatus.Items.AddRange(new object[]
                    {
                        "Watched",
                        "Favorite",
                        "Watch Later"
                    });
                }

                cmbEditStatus.SelectedItem = GetMovieStatus(movie);

                Button btnSave = new Button
                {
                    Text = "Save Changes",
                    Left = 20,
                    Top = 305,
                    Width = 170,
                    Height = 35
                };

                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    Left = 210,
                    Top = 305,
                    Width = 170,
                    Height = 35,
                    DialogResult = DialogResult.Cancel
                };

                editForm.Controls.Add(lblTitle);
                editForm.Controls.Add(txtEditTitle);
                editForm.Controls.Add(lblDescription);
                editForm.Controls.Add(txtEditDescription);
                editForm.Controls.Add(lblStatus);
                editForm.Controls.Add(cmbEditStatus);
                editForm.Controls.Add(btnSave);
                editForm.Controls.Add(btnCancel);

                editForm.CancelButton = btnCancel;

                btnSave.Click += async (saveSender, saveEvent) =>
                {
                    if (!isCatalogMovie &&
                        string.IsNullOrWhiteSpace(txtEditTitle.Text))
                    {
                        MessageBox.Show(
                            "Movie title cannot be empty.",
                            "TRISYNEMA",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        txtEditTitle.Focus();
                        return;
                    }

                    string selectedStatus =
                        cmbEditStatus.SelectedItem?.ToString()
                        ?? GetMovieStatus(movie);

                    if (!isCatalogMovie)
                    {
                        movie.CustomTitle = txtEditTitle.Text.Trim();
                        movie.Description = txtEditDescription.Text.Trim();
                    }

                    SetMovieStatus(movie, selectedStatus);

                    try
                    {
                        btnSave.Enabled = false;

                        await movieApiService.UpdateUserMovie(movie);

                        MessageBox.Show(
                            "Movie details updated successfully!",
                            "TRISYNEMA",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        editForm.Close();
                        await LoadUserMovies();
                    }
                    catch (Exception ex)
                    {
                        btnSave.Enabled = true;

                        MessageBox.Show(
                            "Unable to update movie details.\n\n" + ex.Message,
                            "TRISYNEMA",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );

                        await LoadUserMovies();
                    }
                };

                editForm.ShowDialog(this);
                return;
            }

            if (columnName == "colDetails")
            {
                string details =
                    "MOVIE DETAILS\n\n" +
                    "Title: " + movie.CustomTitle + "\n\n" +
                    "Description: " +
                    (string.IsNullOrWhiteSpace(movie.Description)
                        ? "No description available."
                        : movie.Description) + "\n\n" +
                    "Status: " + GetMovieStatus(movie) + "\n\n" +
                    "Date Added: " +
                    movie.DateAdded.ToString("MMMM dd, yyyy");

                MessageBox.Show(
                    details,
                    "TRISYNEMA - Movie Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            if (columnName == "colDelete")
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to remove this movie?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes)
                    return;

                try
                {
                    await movieApiService.DeleteUserMovie(movie.UserMovieID);

                    MessageBox.Show(
                        "Movie removed from your collection.",
                        "TRISYNEMA",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    await LoadUserMovies();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to delete movie.\n\n" + ex.Message,
                        "TRISYNEMA",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }
    }
}
