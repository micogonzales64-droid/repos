
namespace TrisynemaAPI.Models
{
    public class DeleteAccountRequest
    {
        public int AccountID { get; set; }
        public string CurrentPassword { get; set; } = "";
    }
}
