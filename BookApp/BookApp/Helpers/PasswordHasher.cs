using System;
using System.Text; //для хешування
using System.Security.Cryptography;//256

namespace BookApp.Helpers
{
   public class PasswordHasher
   {
        public string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())//перетворює текст у набір байтів фіксованої довжини.
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder stringBuilder = new StringBuilder();

                for (int i = 0; i < bytes.Length; i++) stringBuilder.Append(bytes[i].ToString("x2"));

                return stringBuilder.ToString();
            }
        }

    }
}
