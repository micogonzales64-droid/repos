
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using TrisynemaAPI.Data;
using TrisynemaAPI.Models;

namespace TrisynemaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserMoviesController : ControllerBase
    {
        private readonly DatabaseConnection databaseConnection;

        public UserMoviesController()
        {
            databaseConnection = new DatabaseConnection();
        }

        private int GetAccountID()
        {
            return int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
            );
        }

        // GET: api/UserMovies
        [HttpGet]
        public async Task<IActionResult> GetMyMovies()
        {
            int accountID = GetAccountID();

            using SqlConnection connection =
                databaseConnection.GetConnection();

            await connection.OpenAsync();

            string query = @"
                SELECT UM.*, M.Title AS CatalogTitle
                FROM UserMovies UM
                LEFT JOIN Movies M ON UM.MovieID = M.MovieID
                WHERE UM.AccountID = @AccountID
                ORDER BY UM.DateAdded DESC";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AccountID", accountID);

            List<UserMovie> movies = new List<UserMovie>();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                string? customTitle =
                    reader["CustomTitle"] == DBNull.Value
                    ? null
                    : reader["CustomTitle"].ToString();

                string? catalogTitle =
                    reader["CatalogTitle"] == DBNull.Value
                    ? null
                    : reader["CatalogTitle"].ToString();

                movies.Add(new UserMovie
                {
                    UserMovieID = Convert.ToInt32(reader["UserMovieID"]),
                    AccountID = Convert.ToInt32(reader["AccountID"]),

                    MovieID = reader["MovieID"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["MovieID"]),

                    // Use the catalog title when CustomTitle is empty.
                    CustomTitle = customTitle ?? catalogTitle,

                    CustomPoster = reader["CustomPoster"] == DBNull.Value
                        ? null
                        : reader["CustomPoster"].ToString(),

                    Description = reader["Description"] == DBNull.Value
                        ? null
                        : reader["Description"].ToString(),

                    IsPurchased = Convert.ToBoolean(reader["IsPurchased"]),
                    IsWatched = Convert.ToBoolean(reader["IsWatched"]),
                    IsWatchLater = Convert.ToBoolean(reader["IsWatchLater"]),
                    IsFavorite = Convert.ToBoolean(reader["IsFavorite"]),

                    DateAdded = Convert.ToDateTime(reader["DateAdded"]),

                    DateWatched = reader["DateWatched"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(reader["DateWatched"])
                });
            }

            return Ok(movies);
        }

        // POST: api/UserMovies
        [HttpPost]
        public async Task<IActionResult> AddMovie(UserMovie movie)
        {
            int accountID = GetAccountID();

            bool hasCatalogMovie = movie.MovieID.HasValue;
            bool hasCustomTitle =
                !string.IsNullOrWhiteSpace(movie.CustomTitle);

            if (hasCatalogMovie == hasCustomTitle)
            {
                return BadRequest(
                    "Provide either a catalog MovieID or a custom movie title.");
            }

            if (movie.IsWatched && movie.IsWatchLater)
            {
                return BadRequest(
                    "A watched movie cannot also be marked as watch later.");
            }

            using SqlConnection connection =
                databaseConnection.GetConnection();

            await connection.OpenAsync();

            string query = @"
                INSERT INTO UserMovies
                (
                    AccountID,
                    MovieID,
                    CustomTitle,
                    CustomPoster,
                    Description,
                    IsWatched,
                    IsWatchLater,
                    IsFavorite,
                    DateWatched
                )
                VALUES
                (
                    @AccountID,
                    @MovieID,
                    @CustomTitle,
                    @CustomPoster,
                    @Description,
                    @IsWatched,
                    @IsWatchLater,
                    @IsFavorite,
                    @DateWatched
                )";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AccountID", accountID);

            command.Parameters.AddWithValue(
                "@MovieID", (object?)movie.MovieID ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@CustomTitle", (object?)movie.CustomTitle ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@CustomPoster", (object?)movie.CustomPoster ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@Description", (object?)movie.Description ?? DBNull.Value);

            command.Parameters.AddWithValue("@IsWatched", movie.IsWatched);
            command.Parameters.AddWithValue("@IsWatchLater", movie.IsWatchLater);
            command.Parameters.AddWithValue("@IsFavorite", movie.IsFavorite);

            command.Parameters.AddWithValue(
                "@DateWatched",
                movie.IsWatched ? DateTime.Now : DBNull.Value);

            await command.ExecuteNonQueryAsync();

            return Ok(new
            {
                message = "Movie added to your collection."
            });
        }

        // PUT: api/UserMovies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMovie(
            int id, UserMovie movie)
        {
            int accountID = GetAccountID();

            if ((movie.IsPurchased ? 1 : 0) +
                (movie.IsWatched ? 1 : 0) +
                (movie.IsWatchLater ? 1 : 0) +
                (movie.IsFavorite ? 1 : 0) > 1)
            {
                return BadRequest(
                    "Please select only one movie status.");
            }

            using SqlConnection connection =
                databaseConnection.GetConnection();

            await connection.OpenAsync();

            // Check that the movie belongs to this account.
            string checkQuery = @"
                SELECT MovieID
                FROM UserMovies
                WHERE UserMovieID = @ID
                AND AccountID = @AccountID";

            using SqlCommand checkCommand =
                new SqlCommand(checkQuery, connection);

            checkCommand.Parameters.AddWithValue("@ID", id);
            checkCommand.Parameters.AddWithValue("@AccountID", accountID);

            object? existingMovieID =
                await checkCommand.ExecuteScalarAsync();

            if (existingMovieID == null)
            {
                return NotFound("Movie not found in your collection.");
            }

            bool isCustomMovie = existingMovieID == DBNull.Value;

            if (isCustomMovie &&
                string.IsNullOrWhiteSpace(movie.CustomTitle))
            {
                return BadRequest("Movie title cannot be empty.");
            }

            // Only genuinely purchased catalog movies can be marked Purchased.
            if (movie.IsPurchased)
            {
                if (isCustomMovie)
                {
                    return BadRequest(
                        "Custom movies cannot be marked as purchased.");
                }

                string purchaseQuery = @"
                    SELECT COUNT(*)
                    FROM PurchasedMovies
                    WHERE AccountID = @AccountID
                    AND MovieID = @MovieID";

                using SqlCommand purchaseCommand =
                    new SqlCommand(purchaseQuery, connection);

                purchaseCommand.Parameters.AddWithValue(
                    "@AccountID", accountID);

                purchaseCommand.Parameters.AddWithValue(
                    "@MovieID", Convert.ToInt32(existingMovieID));

                int purchaseCount = Convert.ToInt32(
                    await purchaseCommand.ExecuteScalarAsync());

                if (purchaseCount == 0)
                {
                    return BadRequest(
                        "This movie does not have a purchase record.");
                }
            }

            string updateQuery = @"
                UPDATE UserMovies
                SET
                    CustomTitle =
                        CASE
                            WHEN MovieID IS NULL
                                THEN @CustomTitle
                            ELSE CustomTitle
                        END,

                    Description = @Description,
                    IsPurchased = @IsPurchased,
                    IsWatched = @IsWatched,
                    IsWatchLater = @IsWatchLater,
                    IsFavorite = @IsFavorite,

                    DateWatched =
                        CASE
                            WHEN @IsWatched = 1
                                THEN COALESCE(DateWatched, GETDATE())
                            ELSE NULL
                        END

                WHERE UserMovieID = @ID
                AND AccountID = @AccountID";

            using SqlCommand updateCommand =
                new SqlCommand(updateQuery, connection);

            updateCommand.Parameters.AddWithValue("@ID", id);
            updateCommand.Parameters.AddWithValue("@AccountID", accountID);

            updateCommand.Parameters.AddWithValue(
                "@CustomTitle",
                (object?)movie.CustomTitle ?? DBNull.Value);

            updateCommand.Parameters.AddWithValue(
                "@Description",
                (object?)movie.Description ?? DBNull.Value);

            updateCommand.Parameters.AddWithValue(
                "@IsPurchased", movie.IsPurchased);

            updateCommand.Parameters.AddWithValue(
                "@IsWatched", movie.IsWatched);

            updateCommand.Parameters.AddWithValue(
                "@IsWatchLater", movie.IsWatchLater);

            updateCommand.Parameters.AddWithValue(
                "@IsFavorite", movie.IsFavorite);

            int rows = await updateCommand.ExecuteNonQueryAsync();

            if (rows == 0)
            {
                return NotFound("Movie not found in your collection.");
            }

            return Ok(new
            {
                message = "Movie details updated successfully."
            });
        }

        // DELETE: api/UserMovies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            int accountID = GetAccountID();

            using SqlConnection connection =
                databaseConnection.GetConnection();

            await connection.OpenAsync();

            string query = @"
                DELETE FROM UserMovies
                WHERE UserMovieID = @ID
                AND AccountID = @AccountID";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", id);
            command.Parameters.AddWithValue("@AccountID", accountID);

            int rows = await command.ExecuteNonQueryAsync();

            if (rows == 0)
            {
                return NotFound("Movie not found in your collection.");
            }

            return Ok(new
            {
                message = "Movie removed from your collection."
            });
        }
    }
}
