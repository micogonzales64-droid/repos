
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Form_PersonalMovieTracker.Models;

namespace Form_PersonalMovieTracker.API
{
    public class MovieApiService
    {
        private readonly HttpClient httpClient;
        private static string jwtToken = "";

        public MovieApiService()
        {
            httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://192.168.100.35:5234/")
            };
        }

        // SET JWT TOKEN
        private void AddAuthorizationHeader()
        {
            httpClient.DefaultRequestHeaders.Authorization = null;

            if (!string.IsNullOrEmpty(jwtToken))
            {
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", jwtToken);
            }
        }

        // CLEAR JWT TOKEN
        public void ClearToken()
        {
            jwtToken = "";
            httpClient.DefaultRequestHeaders.Authorization = null;
        }

        // GET MOVIES
        public async Task<List<Movie>> GetMovies()
        {
            AddAuthorizationHeader();

            HttpResponseMessage response =
                await httpClient.GetAsync("api/Movies");

            response.EnsureSuccessStatusCode();

            string json =
                await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<List<Movie>>(json)
                   ?? new List<Movie>();
        }

        // PURCHASE MOVIE
        public async Task<string> PurchaseMovie(int accountID, int movieID)
        {
            AddAuthorizationHeader();

            var purchaseRequest = new
            {
                AccountID = accountID,
                MovieID = movieID
            };

            string json = JsonConvert.SerializeObject(purchaseRequest);

            StringContent content = new StringContent(
                json, Encoding.UTF8, "application/json");

            HttpResponseMessage response =
                await httpClient.PostAsync("api/Purchases", content);

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException("Purchase failed: " + result);
            }

            return result;
        }

        // LOGIN
        public async Task<LoginResponse> Login(string username, string password)
        {
            var loginRequest = new
            {
                Username = username,
                Password = password
            };

            string json = JsonConvert.SerializeObject(loginRequest);

            StringContent content = new StringContent(
                json, Encoding.UTF8, "application/json");

            HttpResponseMessage response =
                await httpClient.PostAsync("api/Auth/login", content);

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(result);
            }

            LoginResponse loginResponse =
                JsonConvert.DeserializeObject<LoginResponse>(result)
                ?? throw new Exception("Unable to read login response.");

            jwtToken = loginResponse.Token;

            return loginResponse;
        }

        // REGISTER
        public async Task<RegisterResponse> Register(string username, string password)
        {
            var registerRequest = new
            {
                Username = username,
                Password = password
            };

            string json = JsonConvert.SerializeObject(registerRequest);

            StringContent content = new StringContent(
                json, Encoding.UTF8, "application/json");

            HttpResponseMessage response =
                await httpClient.PostAsync("api/Auth/register", content);

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(result);
            }

            return JsonConvert.DeserializeObject<RegisterResponse>(result)
                   ?? throw new Exception("Unable to read registration response.");
        }

        // UPDATE PROFILE
        public async Task<string> UpdateProfile(
            int accountID,
            string username,
            string currentPassword,
            string newPassword,
            string profileAvatar)
        {
            AddAuthorizationHeader();

            var profileRequest = new
            {
                AccountID = accountID,
                Username = username,
                CurrentPassword = currentPassword,
                NewPassword = newPassword,
                ProfileAvatar = profileAvatar
            };

            string json = JsonConvert.SerializeObject(profileRequest);

            StringContent content = new StringContent(
                json, Encoding.UTF8, "application/json");

            HttpResponseMessage response =
                await httpClient.PutAsync("api/Profile", content);

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(result);
            }

            return result;
        }

        // DELETE ACCOUNT
        public async Task<string> DeleteAccount(
            int accountID,
            string currentPassword)
        {
            AddAuthorizationHeader();

            var deleteRequest = new
            {
                AccountID = accountID,
                CurrentPassword = currentPassword
            };

            string json = JsonConvert.SerializeObject(deleteRequest);

            StringContent content = new StringContent(
                json, Encoding.UTF8, "application/json");

            HttpRequestMessage request = new HttpRequestMessage(
                HttpMethod.Delete, "api/Profile/delete");

            request.Content = content;

            HttpResponseMessage response =
                await httpClient.SendAsync(request);

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(result);
            }

            return result;
        }

        // =====================================
        // PERSONAL MOVIE COLLECTION
        // =====================================

        // GET USER MOVIES
        public async Task<List<UserMovie>> GetUserMovies()
        {
            AddAuthorizationHeader();

            HttpResponseMessage response =
                await httpClient.GetAsync("api/UserMovies");

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(result);
            }

            return JsonConvert.DeserializeObject<List<UserMovie>>(result)
                   ?? new List<UserMovie>();
        }

        // ADD USER MOVIE
        public async Task<string> AddUserMovie(UserMovie movie)
        {
            AddAuthorizationHeader();

            string json = JsonConvert.SerializeObject(movie);

            StringContent content = new StringContent(
                json, Encoding.UTF8, "application/json");

            HttpResponseMessage response =
                await httpClient.PostAsync("api/UserMovies", content);

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(result);
            }

            return result;
        }

        // UPDATE USER MOVIE
        public async Task<string> UpdateUserMovie(UserMovie movie)
        {
            AddAuthorizationHeader();

            string json = JsonConvert.SerializeObject(movie);

            StringContent content = new StringContent(
                json, Encoding.UTF8, "application/json");

            HttpResponseMessage response =
                await httpClient.PutAsync(
                    $"api/UserMovies/{movie.UserMovieID}", content);

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(result);
            }

            return result;
        }

        // DELETE USER MOVIE
        public async Task<string> DeleteUserMovie(int userMovieID)
        {
            AddAuthorizationHeader();

            HttpResponseMessage response =
                await httpClient.DeleteAsync(
                    $"api/UserMovies/{userMovieID}");

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(result);
            }

            return result;
        }
    }
}
