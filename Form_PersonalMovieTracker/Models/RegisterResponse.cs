
namespace Form_PersonalMovieTracker.Models
{
    public class RegisterResponse
    {
        public int AccountID { get; set; }
        public string Username { get; set; } = "";
        public decimal Balance { get; set; }
        public string ProfileAvatar { get; set; } = "";
    }
}
