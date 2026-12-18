
using Microsoft.AspNetCore.Identity;

namespace TrisynemaAPI.Services
{
    public class PasswordService
    {
        private readonly PasswordHasher<string> passwordHasher =
            new PasswordHasher<string>();

        public string HashPassword(string password)
        {
            return passwordHasher.HashPassword(
                "TRISYNEMA",
                password
            );
        }

        public bool VerifyPassword(
            string storedPassword,
            string enteredPassword)
        {
            var result = passwordHasher.VerifyHashedPassword(
                "TRISYNEMA",
                storedPassword,
                enteredPassword
            );

            return result != PasswordVerificationResult.Failed;
        }
    }
}
