
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using DataLogicLayer.Models;

namespace PersonalMovieTracker.DataAccess
{
    public class AccountRepository
    {
        private readonly DatabaseConnection databaseConnection =
            new DatabaseConnection();

        public int CreateAccount(Account account)
        {
            using (SqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Accounts
                        (Username, Password, Balance, ProfileAvatar)
                    OUTPUT INSERTED.AccountID
                    VALUES
                        (@Username, @Password, @Balance, @ProfileAvatar)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", account.Username);
                    command.Parameters.AddWithValue("@Password", account.Password);
                    command.Parameters.AddWithValue("@Balance", account.Balance);
                    command.Parameters.AddWithValue("@ProfileAvatar", account.ProfileAvatar);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public List<Account> LoadAccounts()
        {
            List<Account> accounts = new List<Account>();

            using (SqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT AccountID, Username, Password,
                           Balance, ProfileAvatar
                    FROM Accounts";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Account account = new Account
                        {
                            AccountID = Convert.ToInt32(reader["AccountID"]),
                            Username = reader["Username"].ToString(),
                            Password = reader["Password"].ToString(),
                            Balance = Convert.ToInt32(reader["Balance"]),
                            ProfileAvatar = reader["ProfileAvatar"].ToString()
                        };

                        accounts.Add(account);
                    }
                }

                foreach (Account account in accounts)
                {
                    string movieQuery = @"
                        SELECT Movies.Title
                        FROM PurchasedMovies
                        INNER JOIN Movies
                            ON PurchasedMovies.MovieID = Movies.MovieID
                        WHERE PurchasedMovies.AccountID = @AccountID";

                    using (SqlCommand movieCommand = new SqlCommand(movieQuery, connection))
                    {
                        movieCommand.Parameters.AddWithValue("@AccountID", account.AccountID);

                        using (SqlDataReader movieReader = movieCommand.ExecuteReader())
                        {
                            while (movieReader.Read())
                            {
                                account.Movies.Add(movieReader["Title"].ToString());
                            }
                        }
                    }
                }
            }

            return accounts;
        }

        public void SaveAccounts(List<Account> accounts)
        {
            using (SqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();

                foreach (Account account in accounts)
                {
                    string query = @"
                        UPDATE Accounts
                        SET Username = @Username,
                            Password = @Password,
                            Balance = @Balance,
                            ProfileAvatar = @ProfileAvatar
                        WHERE AccountID = @AccountID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", account.Username);
                        command.Parameters.AddWithValue("@Password", account.Password);
                        command.Parameters.AddWithValue("@Balance", account.Balance);
                        command.Parameters.AddWithValue("@ProfileAvatar", account.ProfileAvatar);
                        command.Parameters.AddWithValue("@AccountID", account.AccountID);

                        command.ExecuteNonQuery();
                    }

                    foreach (string movie in account.Movies)
                    {
                        string movieQuery = @"
                            IF NOT EXISTS (
                                SELECT 1
                                FROM PurchasedMovies
                                INNER JOIN Movies
                                    ON PurchasedMovies.MovieID = Movies.MovieID
                                WHERE PurchasedMovies.AccountID = @AccountID
                                  AND Movies.Title = @Title
                            )
                            BEGIN
                                INSERT INTO PurchasedMovies (AccountID, MovieID)
                                SELECT @AccountID, MovieID
                                FROM Movies
                                WHERE Title = @Title
                            END";

                        using (SqlCommand movieCommand = new SqlCommand(movieQuery, connection))
                        {
                            movieCommand.Parameters.AddWithValue("@AccountID", account.AccountID);
                            movieCommand.Parameters.AddWithValue("@Title", movie);

                            movieCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
    public void DeleteAccount(int accountID)
        {
            using (SqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            DELETE FROM PurchasedMovies
            WHERE AccountID = @AccountID;

            DELETE FROM Accounts
            WHERE AccountID = @AccountID;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AccountID", accountID);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}

