using System.Collections.Generic;

namespace DataLogicLayer.Models
{
    public class Account
    {
        public int AccountID { get; set; }
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public int Balance { get; set; } = 10000;
        public List<string> Movies { get; set; } = new List<string>();

        public string ProfileAvatar { get; set; } = "xmas_elf.png";
 
        public List<string> AvailableAvatars { get; set; } = new List<string>
        {
            "xmas_elf.png",
            "xmas_reindeer.png",
            "xmas_santa.png",
            "xmas_snowman.png"
        };
    }
}