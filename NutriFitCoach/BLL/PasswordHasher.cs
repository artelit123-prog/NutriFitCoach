using System.Security.Cryptography;
using System.Text;

namespace NutriFitCoach.BLL
{
    /// <summary>
    /// Безпечне зберігання паролів: PBKDF2 (SHA-256, 100 000 ітерацій) + випадкова сіль 16 байт.
    /// У БД потрапляють лише хеш і сіль — сам пароль ніде не зберігається.
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100_000;

        public static (string Hash, string Salt) HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt,
                                                    Iterations, HashAlgorithmName.SHA256, HashSize);
            return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
        }

        public static bool Verify(string password, string storedHash, string storedSalt)
        {
            byte[] salt = Convert.FromBase64String(storedSalt);
            byte[] expected = Convert.FromBase64String(storedHash);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt,
                                                      Iterations, HashAlgorithmName.SHA256, HashSize);

            // Порівняння за сталий час — захист від атак за часом відповіді
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
    }
}
