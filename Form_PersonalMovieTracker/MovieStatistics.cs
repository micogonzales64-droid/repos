
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Form_PersonalMovieTracker.API;
using Form_PersonalMovieTracker.Models;

namespace Form_PersonalMovieTracker
{
    public partial class MovieStatisticsForm : Form
    {
        private readonly MovieApiService movieApiService;
        private List<UserMovie> userMovies = new List<UserMovie>();

        public MovieStatisticsForm()
        {
            InitializeComponent();

            movieApiService = new MovieApiService();

            Load += MovieStatisticsForm_Load;

            btnRefresh.Click += btnRefresh_Click;
            btnBack.Click += btnBack_Click;

            pnlStatistics.Paint += pnlStatistics_Paint;
            pnlProgress.Paint += pnlProgress_Paint;

            pnlStatistics.BackColor = Color.FromArgb(25, 25, 25);
            pnlProgress.BackColor = Color.FromArgb(25, 25, 25);
        }

        private async void MovieStatisticsForm_Load(
            object? sender, EventArgs e)
        {
            await LoadStatistics();
        }

        private async Task LoadStatistics()
        {
            try
            {
                btnRefresh.Enabled = false;

                userMovies = await movieApiService.GetUserMovies();

                int totalMovies = userMovies.Count;
                int purchased = userMovies.Count(m => m.IsPurchased);
                int watched = userMovies.Count(m => m.IsWatched);
                int favorites = userMovies.Count(m => m.IsFavorite);
                int watchLater = userMovies.Count(m => m.IsWatchLater);

                lblTotalMovies.Text = "Total Movies: " + totalMovies;
                lblPurchased.Text = "Purchased: " + purchased;
                lblWatched.Text = "Watched: " + watched;
                lblFavorites.Text = "Favorites: " + favorites;
                lblWatchLater.Text = "Watch Later: " + watchLater;

                // Refresh both chart panels
                pnlStatistics.Invalidate();
                pnlProgress.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load movie statistics.\n\n" + ex.Message,
                    "TRISYNEMA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

        // BAR CHART AND DONUT CHART
        private void pnlStatistics_Paint(
            object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(pnlStatistics.BackColor);

            int purchased = userMovies.Count(m => m.IsPurchased);
            int watched = userMovies.Count(m => m.IsWatched);
            int favorites = userMovies.Count(m => m.IsFavorite);
            int watchLater = userMovies.Count(m => m.IsWatchLater);

            string[] categories =
            {
                "Purchased",
                "Watched",
                "Favorites",
                "Watch Later"
            };

            int[] values =
            {
                purchased,
                watched,
                favorites,
                watchLater
            };

            DrawBarChart(graphics, categories, values);
            DrawDonutChart(graphics, values);
        }

        // HORIZONTAL BAR CHART
        private void DrawBarChart(
            Graphics graphics,
            string[] categories,
            int[] values)
        {
            using Font titleFont =
                new Font("Segoe UI", 11, FontStyle.Bold);

            using Font textFont =
                new Font("Segoe UI", 9, FontStyle.Regular);

            using Brush textBrush =
                new SolidBrush(Color.White);

            using Brush barBrush =
                new SolidBrush(Color.FromArgb(229, 9, 20));

            using Brush backgroundBrush =
                new SolidBrush(Color.FromArgb(55, 55, 55));

            graphics.DrawString(
                "COLLECTION BREAKDOWN",
                titleFont,
                textBrush,
                15,
                15);

            int maximum = Math.Max(1, values.Max());

            int startY = 65;
            int barX = 105;
            int barWidth = 190;
            int barHeight = 18;

            for (int i = 0; i < categories.Length; i++)
            {
                int y = startY + (i * 45);

                graphics.DrawString(
                    categories[i],
                    textFont,
                    textBrush,
                    15,
                    y);

                graphics.FillRectangle(
                    backgroundBrush,
                    barX,
                    y,
                    barWidth,
                    barHeight);

                int filledWidth =
                    (int)(barWidth * ((double)values[i] / maximum));

                if (filledWidth > 0)
                {
                    graphics.FillRectangle(
                        barBrush,
                        barX,
                        y,
                        filledWidth,
                        barHeight);
                }

                graphics.DrawString(
                    values[i].ToString(),
                    textFont,
                    textBrush,
                    barX + barWidth + 8,
                    y);
            }
        }

        // DONUT CHART
        private void DrawDonutChart(
            Graphics graphics,
            int[] values)
        {
            using Font titleFont =
                new Font("Segoe UI", 11, FontStyle.Bold);

            using Font centerFont =
                new Font("Segoe UI", 15, FontStyle.Bold);

            using Font legendFont =
                new Font("Segoe UI", 8, FontStyle.Regular);

            using Brush textBrush =
                new SolidBrush(Color.White);

            Color[] colors =
            {
                Color.FromArgb(229, 9, 20),
                Color.FromArgb(70, 130, 180),
                Color.FromArgb(255, 190, 60),
                Color.FromArgb(100, 180, 120)
            };

            string[] categories =
            {
                "Purchased",
                "Watched",
                "Favorites",
                "Watch Later"
            };

            int total = values.Sum();

            graphics.DrawString(
                "STATUS DISTRIBUTION",
                titleFont,
                textBrush,
                345,
                15);

            Rectangle donutArea =
                new Rectangle(355, 65, 145, 145);

            if (total > 0)
            {
                float startAngle = -90;

                for (int i = 0; i < values.Length; i++)
                {
                    if (values[i] <= 0)
                        continue;

                    float sweepAngle =
                        (float)values[i] / total * 360f;

                    using SolidBrush sliceBrush =
                        new SolidBrush(colors[i]);

                    graphics.FillPie(
                        sliceBrush,
                        donutArea,
                        startAngle,
                        sweepAngle);

                    startAngle += sweepAngle;
                }
            }
            else
            {
                using SolidBrush emptyBrush =
                    new SolidBrush(Color.FromArgb(65, 65, 65));

                graphics.FillEllipse(
                    emptyBrush,
                    donutArea);
            }

            using SolidBrush centerBrush =
                new SolidBrush(pnlStatistics.BackColor);

            Rectangle centerArea =
                new Rectangle(390, 100, 75, 75);

            graphics.FillEllipse(
                centerBrush,
                centerArea);

            string totalText = total.ToString();

            SizeF textSize =
                graphics.MeasureString(totalText, centerFont);

            graphics.DrawString(
                totalText,
                centerFont,
                textBrush,
                427 - (textSize.Width / 2),
                125 - (textSize.Height / 2));

            for (int i = 0; i < categories.Length; i++)
            {
                int y = 75 + (i * 37);

                using SolidBrush legendBrush =
                    new SolidBrush(colors[i]);

                graphics.FillRectangle(
                    legendBrush,
                    510,
                    y,
                    12,
                    12);

                string percentage = total == 0
                    ? "0%"
                    : Math.Round(
                        (double)values[i] / total * 100) + "%";

                graphics.DrawString(
                    categories[i] + " " + percentage,
                    legendFont,
                    textBrush,
                    528,
                    y - 2);
            }
        }

        // RADIAL WATCHING PROGRESS CHART
        private void pnlProgress_Paint(
            object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(pnlProgress.BackColor);

            int totalMovies = userMovies.Count;
            int watchedMovies = userMovies.Count(m => m.IsWatched);

            float percentage = totalMovies == 0
                ? 0
                : (float)watchedMovies / totalMovies * 100;

            using Font titleFont =
                new Font("Segoe UI", 11, FontStyle.Bold);

            using Font percentageFont =
                new Font("Segoe UI", 20, FontStyle.Bold);

            using Font detailFont =
                new Font("Segoe UI", 9, FontStyle.Regular);

            using Brush whiteBrush =
                new SolidBrush(Color.White);

            using Brush grayBrush =
                new SolidBrush(Color.Gray);

            graphics.DrawString(
                "WATCHING PROGRESS",
                titleFont,
                whiteBrush,
                15,
                12);

            Rectangle circle =
                new Rectangle(65, 50, 110, 110);

            using Pen backgroundPen =
                new Pen(Color.FromArgb(65, 65, 65), 12);

            using Pen progressPen =
                new Pen(Color.FromArgb(229, 9, 20), 12);

            backgroundPen.StartCap = LineCap.Round;
            backgroundPen.EndCap = LineCap.Round;

            progressPen.StartCap = LineCap.Round;
            progressPen.EndCap = LineCap.Round;

            graphics.DrawArc(
                backgroundPen,
                circle,
                -90,
                360);

            if (percentage > 0)
            {
                graphics.DrawArc(
                    progressPen,
                    circle,
                    -90,
                    percentage * 3.6f);
            }

            string percentageText =
                Math.Round(percentage) + "%";

            SizeF textSize =
                graphics.MeasureString(
                    percentageText,
                    percentageFont);

            graphics.DrawString(
                percentageText,
                percentageFont,
                whiteBrush,
                120 - textSize.Width / 2,
                105 - textSize.Height / 2);

            string details =
                watchedMovies + " of " +
                totalMovies + " movies watched";

            SizeF detailSize =
                graphics.MeasureString(details, detailFont);

            graphics.DrawString(
                details,
                detailFont,
                grayBrush,
                (pnlProgress.Width - detailSize.Width) / 2,
                175);
        }

        // REFRESH STATISTICS
        private async void btnRefresh_Click(
            object? sender, EventArgs e)
        {
            await LoadStatistics();
        }

        // BACK BUTTON
        private void btnBack_Click(
            object? sender, EventArgs e)
        {
            Close();
        }
    }
}
