using System;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Application.Interfaces;

namespace Infrastructure.Identity
{
    public class PasswordHasher : IPasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 10000;

        public string HashPassword(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] subkey = KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: Iterations,
                numBytesRequested: KeySize);

            var outputBytes = new byte[1 + SaltSize + KeySize];
            outputBytes[0] = 0x00; // format marker
            Buffer.BlockCopy(salt, 0, outputBytes, 1, SaltSize);
            Buffer.BlockCopy(subkey, 0, outputBytes, 1 + SaltSize, KeySize);

            return Convert.ToBase64String(outputBytes);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            try
            {
                byte[] decodedHashedPassword = Convert.FromBase64String(hashedPassword);

                if (decodedHashedPassword[0] != 0x00)
                {
                    return false;
                }

                byte[] salt = new byte[SaltSize];
                Buffer.BlockCopy(decodedHashedPassword, 1, salt, 0, SaltSize);

                byte[] expectedSubkey = new byte[KeySize];
                Buffer.BlockCopy(decodedHashedPassword, 1 + SaltSize, expectedSubkey, 0, KeySize);

                byte[] actualSubkey = KeyDerivation.Pbkdf2(
                    password: password,
                    salt: salt,
                    prf: KeyDerivationPrf.HMACSHA256,
                    iterationCount: Iterations,
                    numBytesRequested: KeySize);

                return CryptographicOperations.FixedTimeEquals(actualSubkey, expectedSubkey);
            }
            catch
            {
                return false;
            }
        }
    }
}
