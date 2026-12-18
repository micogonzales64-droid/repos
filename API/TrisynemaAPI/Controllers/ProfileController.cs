
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TrisynemaAPI.Data;
using TrisynemaAPI.Models;
using TrisynemaAPI.Services;
using System.Security.Claims;

namespace TrisynemaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly DatabaseConnection databaseConnection =
            new DatabaseConnection();

        private readonly PasswordService passwordService =
            new PasswordService();

        // UPDATE PROFILE
        [HttpPut]
        public IActionResult UpdateProfile(ProfileUpdateRequest request)
        {
            // Get AccountID from JWT.
            string? accountIDClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(accountIDClaim, out int accountID))
            {
                return Unauthorized("Invalid account token.");
            }

            if (string.IsNullOrWhiteSpace(request.Username))
            {
                return BadRequest("Username is required.");
            }

            using (SqlConnection connection =
                   databaseConnection.GetConnection())
            {
                connection.Open();

                // Retrieve the stored password.
                string accountQuery = @"
                    SELECT Password
                    FROM Accounts
                    WHERE AccountID = @AccountID";

                string? storedPassword = null;

                using (SqlCommand command =
                       new SqlCommand(accountQuery, connection))
                {
                    command.Parameters.AddWithValue(
                        "@AccountID", accountID);

                    object? result = command.ExecuteScalar();

                    if (result != null)
                    {
                        storedPassword = result.ToString();
                    }
                }

                if (storedPassword == null)
                {
                    return NotFound("Account not found.");
                }

                // Verify current password if changing password.
                if (!string.IsNullOrWhiteSpace(request.NewPassword))
                {
                    if (string.IsNullOrWhiteSpace(request.CurrentPassword))
                    {
                        return Unauthorized(
                            "Current password is required.");
                    }

                    bool isHashed =
                        storedPassword.StartsWith("AQAAAA");

                    bool passwordCorrect = isHashed
                        ? passwordService.VerifyPassword(
                            storedPassword, request.CurrentPassword)
                        : storedPassword == request.CurrentPassword;

                    if (!passwordCorrect)
                    {
                        return Unauthorized(
                            "Current password is incorrect.");
                    }
                }

                // Check duplicate username.
                string usernameQuery = @"
                    SELECT COUNT(*)
                    FROM Accounts
                    WHERE Username = @Username
                    AND AccountID != @AccountID";

                using (SqlCommand command =
                       new SqlCommand(usernameQuery, connection))
                {
                    command.Parameters.AddWithValue(
                        "@Username", request.Username.Trim());

                    command.Parameters.AddWithValue(
                        "@AccountID", accountID);

                    int count = Convert.ToInt32(
                        command.ExecuteScalar());

                    if (count > 0)
                    {
                        return Conflict("Username already exists.");
                    }
                }

                // Hash the new password.
                string newPassword = "";

                if (!string.IsNullOrWhiteSpace(request.NewPassword))
                {
                    newPassword = passwordService.HashPassword(
                        request.NewPassword);
                }

                // Update profile and invalidate old tokens
                // when the password changes.
                string updateQuery = @"
                    UPDATE Accounts
                    SET Username = @Username,
                        Password = CASE
                            WHEN @NewPassword = ''
                            THEN Password
                            ELSE @NewPassword
                        END,
                        ProfileAvatar = @ProfileAvatar,
                        TokenVersion = CASE
                            WHEN @NewPassword = ''
                            THEN TokenVersion
                            ELSE TokenVersion + 1
                        END
                    WHERE AccountID = @AccountID";

                using (SqlCommand command =
                       new SqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue(
                        "@Username", request.Username.Trim());

                    command.Parameters.AddWithValue(
                        "@NewPassword", newPassword);

                    command.Parameters.AddWithValue(
                        "@ProfileAvatar", request.ProfileAvatar ?? "");

                    command.Parameters.AddWithValue(
                        "@AccountID", accountID);

                    command.ExecuteNonQuery();
                }
            }

            return Ok("Profile updated successfully!");
        }

        // DELETE ACCOUNT
        [HttpDelete("delete")]
        public IActionResult DeleteAccount(DeleteAccountRequest request)
        {
            // Get AccountID from JWT.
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

                // Retrieve the stored password.
                string checkQuery = @"
                    SELECT Password
                    FROM Accounts
                    WHERE AccountID = @AccountID";

                string? storedPassword = null;

                using (SqlCommand command =
                       new SqlCommand(checkQuery, connection))
                {
                    command.Parameters.AddWithValue(
                        "@AccountID", accountID);

                    object? result = command.ExecuteScalar();

                    if (result != null)
                    {
                        storedPassword = result.ToString();
                    }
                }

                if (string.IsNullOrEmpty(storedPassword))
                {
                    return Unauthorized(
                        "Incorrect account ID or password.");
                }

                // Verify current password.
                bool isHashed =
                    storedPassword.StartsWith("AQAAAA");

                bool passwordCorrect = isHashed
                    ? passwordService.VerifyPassword(
                        storedPassword, request.CurrentPassword)
                    : storedPassword == request.CurrentPassword;

                if (!passwordCorrect)
                {
                    return Unauthorized(
                        "Incorrect account ID or password.");
                }

                // Start database transaction.
                using (SqlTransaction transaction =
                       connection.BeginTransaction())
                {
                    try
                    {
                        // Delete purchased movies first.
                        string deleteMoviesQuery = @"
                            DELETE FROM PurchasedMovies
                            WHERE AccountID = @AccountID";

                        using (SqlCommand command =
                               new SqlCommand(
                                   deleteMoviesQuery,
                                   connection,
                                   transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@AccountID", accountID);

                            command.ExecuteNonQuery();
                        }

                        // Delete account.
                        string deleteAccountQuery = @"
                            DELETE FROM Accounts
                            WHERE AccountID = @AccountID";

                        using (SqlCommand command =
                               new SqlCommand(
                                   deleteAccountQuery,
                                   connection,
                                   transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@AccountID", accountID);

                            command.ExecuteNonQuery();
                        }

                        // Save both deletions.
                        transaction.Commit();

                        return Ok("Account deleted successfully!");
                    }
                    catch
                    {
                        // Undo both deletions if something fails.
                        transaction.Rollback();

                        return StatusCode(
                            500, "Account deletion failed.");
                    }
                }
            }
        }
    }
}
