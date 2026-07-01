using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace Capstone.Handler
{
    public class PasswordHandler
    {
        private const int SaltSize = 16; 
        private const int KeySize = 32;  
        private const int Iterations = 10000;

        public static string HashPassword(string password)
        {
            using var rng = RandomNumberGenerator.Create();
            byte[] salt = new byte[SaltSize];
            rng.GetBytes(salt);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            byte[] key = pbkdf2.GetBytes(KeySize);

            var result = new byte[SaltSize + KeySize];
            Buffer.BlockCopy(salt, 0, result, 0, SaltSize);
            Buffer.BlockCopy(key, 0, result, SaltSize, KeySize);


            return Convert.ToBase64String(result);
        }

        public static bool VerifyPassword(string hashedPassword, string providedPassword)
        {
            byte[] fullHash = Convert.FromBase64String(hashedPassword);

            byte[] salt = new byte[SaltSize];
            Buffer.BlockCopy(fullHash, 0, salt, 0, SaltSize);

            using var pbkdf2 = new Rfc2898DeriveBytes(providedPassword, salt, Iterations, HashAlgorithmName.SHA256);
            byte[] inputKey = pbkdf2.GetBytes(KeySize);

            for (int i = 0; i < KeySize; i++)
            {
                if (fullHash[i + SaltSize] != inputKey[i])
                    
                    return false;
            }

            return true;
        }

    }
}
