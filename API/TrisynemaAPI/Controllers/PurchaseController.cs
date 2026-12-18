
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TrisynemaAPI.Data;
using TrisynemaAPI.Models;
using System.Security.Claims;

namespace TrisynemaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PurchasesController : ControllerBase
    {
        private readonly DatabaseConnection databaseConnection =
            new DatabaseConnection();

        [HttpPost]
        public IActionResult PurchaseMovie(PurchaseRequest request)
        {
            string? accountIDClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(accountIDClaim, out int accountID))
            {
                return Unauthorized("Invalid account token.");
            }

            using (SqlConnection connection =
                   databaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                       connection.BeginTransaction())
                {
                    try
                    {
                        // Get account balance.
                        string accountQuery = @"
                            SELECT Balance
                            FROM Accounts WITH (UPDLOCK, HOLDLOCK)
                            WHERE AccountID = @AccountID";

                        decimal balance;

                        using (SqlCommand command =
                               new SqlCommand(accountQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@AccountID", accountID);

                            object? result = command.ExecuteScalar();

                            if (result == null)
                            {
                                transaction.Rollback();
                                return NotFound("Account not found.");
                            }

                            balance = Convert.ToDecimal(result);
                        }

                        // Get movie price.
                        string movieQuery = @"
                            SELECT Price
                            FROM Movies
                            WHERE MovieID = @MovieID";

                        decimal price;

                        using (SqlCommand command =
                               new SqlCommand(movieQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@MovieID", request.MovieID);

                            object? result = command.ExecuteScalar();

                            if (result == null)
                            {
                                transaction.Rollback();
                                return NotFound("Movie not found.");
                            }

                            price = Convert.ToDecimal(result);
                        }

                        // Check existing purchase.
                        string ownershipQuery = @"
                            SELECT COUNT(*)
                            FROM PurchasedMovies
                            WHERE AccountID = @AccountID
                            AND MovieID = @MovieID";

                        using (SqlCommand command =
                               new SqlCommand(ownershipQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@AccountID", accountID);

                            command.Parameters.AddWithValue(
                                "@MovieID", request.MovieID);

                            int count = Convert.ToInt32(
                                command.ExecuteScalar());

                            if (count > 0)
                            {
                                transaction.Rollback();
                                return Conflict(
                                    "You already own this movie.");
                            }
                        }

                        // Check balance.
                        if (balance < price)
                        {
                            transaction.Rollback();
                            return BadRequest("Insufficient balance.");
                        }

                        // Deduct balance.
                        string updateQuery = @"
                            UPDATE Accounts
                            SET Balance = Balance - @Price
                            WHERE AccountID = @AccountID";

                        using (SqlCommand command =
                               new SqlCommand(updateQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Price", price);
                            command.Parameters.AddWithValue(
                                "@AccountID", accountID);

                            command.ExecuteNonQuery();
                        }

                        // Save purchase history.
                        string insertPurchaseQuery = @"
                            INSERT INTO PurchasedMovies
                            (AccountID, MovieID)
                            VALUES
                            (@AccountID, @MovieID)";

                        using (SqlCommand command =
                               new SqlCommand(
                                   insertPurchaseQuery,
                                   connection,
                                   transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@AccountID", accountID);

                            command.Parameters.AddWithValue(
                                "@MovieID", request.MovieID);

                            command.ExecuteNonQuery();
                        }

                        // Add purchased movie to UserMovies.
                        string insertCollectionQuery = @"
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
                                IsPurchased,
                                DateWatched
                            )
                            SELECT
                                @AccountID,
                                MovieID,
                                NULL,
                                NULL,
                                Description,
                                0,
                                0,
                                0,
                                1,
                                NULL
                            FROM Movies
                            WHERE MovieID = @MovieID";

                        using (SqlCommand command =
                               new SqlCommand(
                                   insertCollectionQuery,
                                   connection,
                                   transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@AccountID", accountID);

                            command.Parameters.AddWithValue(
                                "@MovieID", request.MovieID);

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        return Ok(
                            "Movie purchased and added to your collection!");
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // Transaction may already be completed.
                        }

                        return StatusCode(
                            500, "Purchase failed: " + ex.Message);
                    }
                }
            }
        }
    }
}
