
namespace Form_PersonalMovieTracker.Models
{
    public class LoginResponse
    {
        public int AccountID { get; set; }
        public string Username { get; set; } = "";
        public decimal Balance { get; set; }
        public string ProfileAvatar { get; set; } = "";
        public List<string> Movies { get; set; } = new List<string>();
        public string Token { get; set; } = "";
    }
}
