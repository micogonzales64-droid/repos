
namespace TrisynemaAPI.Models
{
    public class ProfileUpdateRequest
    {
        public int AccountID { get; set; }
        public string Username { get; set; } = "";
        public string CurrentPassword { get; set; } = "";
        public string NewPassword { get; set; } = "";
        public string ProfileAvatar { get; set; } = "";
    }
}
