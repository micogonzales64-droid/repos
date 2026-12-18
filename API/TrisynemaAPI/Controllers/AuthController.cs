
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TrisynemaAPI.Data;
using TrisynemaAPI.Models;
using TrisynemaAPI.Services;

namespace TrisynemaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly DatabaseConnection databaseConnection =
            new DatabaseConnection();

        private readonly PasswordService passwordService =
            new PasswordService();

        private readonly JwtService jwtService;

        public AuthController(IConfiguration configuration)
        {
            jwtService = new JwtService(configuration);
        }

        // LOGIN
        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(
                    "Username and password are required.");
            }

            LoginResponse? account = null;
            string? storedPassword = null;
            int tokenVersion = 1;

            using (SqlConnection connection =
                   databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT AccountID, Username, Password,
                           Balance, ProfileAvatar, TokenVersion
                    FROM Accounts
                    WHERE Username = @Username";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@Username", request.Username.Trim());

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            storedPassword =
                                reader["Password"].ToString();

                            tokenVersion =
                                Convert.ToInt32(reader["TokenVersion"]);

                            account = new LoginResponse
                            {
                                AccountID =
                                    Convert.ToInt32(reader["AccountID"]),

                                Username =
                                    reader["Username"].ToString() ?? "",

                                Balance =
                                    Convert.ToDecimal(reader["Balance"]),

                                ProfileAvatar =
                                    reader["ProfileAvatar"].ToString() ?? ""
                            };
                        }
                    }
                }

                if (account == null ||
                    string.IsNullOrEmpty(storedPassword))
                {
                    return Unauthorized(
                        "Invalid username or password.");
                }

                // Verify password.
                bool isHashed =
                    storedPassword.StartsWith("AQAAAA");

                bool passwordCorrect = isHashed
                    ? passwordService.VerifyPassword(
                        storedPassword, request.Password)
                    : storedPassword == request.Password;

                if (!passwordCorrect)
                {
                    return Unauthorized(
                        "Invalid username or password.");
                }

                // Upgrade old plaintext passwords.
                if (!isHashed)
                {
                    string newHash =
                        passwordService.HashPassword(request.Password);

                    string updateQuery = @"
                        UPDATE Accounts
                        SET Password = @Password
                        WHERE AccountID = @AccountID";

                    using (SqlCommand command =
                           new SqlCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Password", newHash);

                        command.Parameters.AddWithValue(
                            "@AccountID", account.AccountID);

                        command.ExecuteNonQuery();
                    }
                }

                // Load purchased movies.
                string movieQuery = @"
                    SELECT Movies.Title
                    FROM PurchasedMovies
                    INNER JOIN Movies
                        ON PurchasedMovies.MovieID = Movies.MovieID
                    WHERE PurchasedMovies.AccountID = @AccountID";

                using (SqlCommand command =
                       new SqlCommand(movieQuery, connection))
                {
                    command.Parameters.AddWithValue(
                        "@AccountID", account.AccountID);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            account.Movies.Add(
                                reader["Title"].ToString() ?? "");
                        }
                    }
                }
            }

            // Generate JWT with TokenVersion.
            account.Token = jwtService.GenerateToken(
                account.AccountID,
                account.Username,
                tokenVersion
            );

            return Ok(account);
        }

        // REGISTER
        [HttpPost("register")]
        public IActionResult Register(RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(
                    "Username and password are required.");
            }

            string hashedPassword =
                passwordService.HashPassword(request.Password);

            using (SqlConnection connection =
                   databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Accounts (Username, Password)
                    OUTPUT INSERTED.AccountID,
                           INSERTED.Username,
                           INSERTED.Balance,
                           INSERTED.ProfileAvatar
                    VALUES (@Username, @Password)";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@Username", request.Username.Trim());

                    command.Parameters.AddWithValue(
                        "@Password", hashedPassword);

                    try
                    {
                        using (SqlDataReader reader =
                               command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                RegisterResponse account =
                                    new RegisterResponse
                                    {
                                        AccountID =
                                            Convert.ToInt32(reader["AccountID"]),

                                        Username =
                                            reader["Username"].ToString() ?? "",

                                        Balance =
                                            Convert.ToDecimal(reader["Balance"]),

                                        ProfileAvatar =
                                            reader["ProfileAvatar"].ToString() ?? ""
                                    };

                                return Ok(account);
                            }
                        }
                    }
                    catch (SqlException ex)
                        when (ex.Number == 2627 || ex.Number == 2601)
                    {
                        return Conflict(
                            "Username already exists.");
                    }
                }
            }

            return StatusCode(
                500, "Unable to create account.");
        }
    }
}
