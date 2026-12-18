
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TrisynemaAPI.Data;
using TrisynemaAPI.Models;

namespace TrisynemaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MoviesController : ControllerBase
    {
        private readonly DatabaseConnection databaseConnection =
            new DatabaseConnection();

        [HttpGet]
        public IActionResult GetMovies()
        {
            List<Movie> movies = new List<Movie>();

            using (SqlConnection connection =
                   databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT MovieID, Title, Description,
                           PosterFile, Price
                    FROM Movies";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            movies.Add(new Movie
                            {
                                MovieID = Convert.ToInt32(reader["MovieID"]),
                                Title = reader["Title"].ToString() ?? "",
                                Description = reader["Description"].ToString() ?? "",
                                PosterFile = reader["PosterFile"].ToString() ?? "",
                                Price = Convert.ToDecimal(reader["Price"])
                            });
                        }
                    }
                }
            }

            return Ok(movies);
        }
    }
}
