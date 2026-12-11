using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PasswordManager.Core.Security
{
    /// <summary>
    /// Encryptor
    /// </summary>
    public static class Encryptor
    {
        // AES encryption key (32 bytes for AES-256)
        // In production, store this securely in configuration or key vault
        private static readonly string EncryptionKey = "YourSecureEncryptionKey32BytesLong!!";

        /// <summary>
        /// MD5 Hash (for non-sensitive data only)
        /// </summary>
        public static string Md5Hash(string text)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(text);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        /// <summary>
        /// Secure AES Encryption
        /// </summary>
        public static string AesEncrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return plainText;

            using (Aes aesAlg = Aes.Create())
            {
                // Derive key and IV from password using PBKDF2
                var key = new Rfc2898DeriveBytes(EncryptionKey,
                    Encoding.UTF8.GetBytes("YourSalt16Bytes"), 10000, HashAlgorithmName.SHA256);

                aesAlg.Key = key.GetBytes(32); // 256-bit key
                aesAlg.IV = key.GetBytes(16);  // 128-bit IV

                using (var encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV))
                using (var msEncrypt = new MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (var swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(plainText);
                    }

                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }

        /// <summary>
        /// Secure AES Decryption
        /// </summary>
        public static string AesDecrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return cipherText;

            try
            {
                using (Aes aesAlg = Aes.Create())
                {
                    // Derive key and IV from password using PBKDF2
                    var key = new Rfc2898DeriveBytes(EncryptionKey,
                        Encoding.UTF8.GetBytes("YourSalt16Bytes"), 10000, HashAlgorithmName.SHA256);

                    aesAlg.Key = key.GetBytes(32);
                    aesAlg.IV = key.GetBytes(16);

                    using (var decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV))
                    using (var msDecrypt = new MemoryStream(Convert.FromBase64String(cipherText)))
                    using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    using (var srDecrypt = new StreamReader(csDecrypt))
                    {
                        return srDecrypt.ReadToEnd();
                    }
                }
            }
            catch
            {
                return string.Empty; // Or throw exception based on your requirements
            }
        }

        /// <summary>
        /// Secure password hashing using PBKDF2
        /// </summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return password;

            // Generate salt
            byte[] salt;
            new RNGCryptoServiceProvider().GetBytes(salt = new byte[16]);

            // Create the Rfc2898DeriveBytes and get the hash value
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(20);

            // Combine salt and password bytes
            byte[] hashBytes = new byte[36];
            Array.Copy(salt, 0, hashBytes, 0, 16);
            Array.Copy(hash, 0, hashBytes, 16, 20);

            return Convert.ToBase64String(hashBytes);
        }

        /// <summary>
        /// Verify hashed password
        /// </summary>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hashedPassword))
                return false;

            try
            {
                // Extract the bytes
                byte[] hashBytes = Convert.FromBase64String(hashedPassword);

                // Get the salt
                byte[] salt = new byte[16];
                Array.Copy(hashBytes, 0, salt, 0, 16);

                // Compute the hash on the password the user entered
                var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
                byte[] hash = pbkdf2.GetBytes(20);

                // Compare the results
                for (int i = 0; i < 20; i++)
                {
                    if (hashBytes[i + 16] != hash[i])
                        return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Generate secure random string for passwords
        /// </summary>
        public static string GenerateSecurePassword(int length = 16)
        {
            const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*()_-+=[{]};:>|./?";

            using (var rng = new RNGCryptoServiceProvider())
            {
                var byteBuffer = new byte[length];
                rng.GetBytes(byteBuffer);

                var chars = new char[length];
                for (int i = 0; i < length; i++)
                {
                    chars[i] = validChars[byteBuffer[i] % validChars.Length];
                }

                return new string(chars);
            }
        }
    }
}
