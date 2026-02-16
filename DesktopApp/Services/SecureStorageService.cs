using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;

namespace DesktopApp.Services
{
    /// <summary>
    /// Stores secrets encrypted with DPAPI, tied to the current Windows/Microsoft user login.
    /// On domain-joined machines (Active Directory / Azure AD), the encryption key is derived
    /// from the user's Microsoft credentials — only they can decrypt the data.
    /// </summary>
    public class SecureStorageService
    {
        private readonly ILogger<SecureStorageService> _logger;
        private readonly string _storageDirectory;

        public SecureStorageService(ILogger<SecureStorageService> logger)
        {
            _logger = logger;
            _storageDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DocRequestForm",
                "credentials"
            );
            Directory.CreateDirectory(_storageDirectory);
        }

        /// <summary>
        /// Stores a secret value encrypted with DPAPI (CurrentUser scope).
        /// Only the Windows user who stored it can retrieve it.
        /// </summary>
        public void StoreSecret(string key, string value)
        {
            try
            {
                var plainBytes = Encoding.UTF8.GetBytes(value);
                var encryptedBytes = ProtectedData.Protect(plainBytes, null, DataProtectionScope.CurrentUser);
                var filePath = GetFilePath(key);
                File.WriteAllBytes(filePath, encryptedBytes);
                _logger.LogInformation("Secret '{Key}' stored securely", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to store secret '{Key}'", key);
                throw;
            }
        }

        /// <summary>
        /// Retrieves and decrypts a secret. Returns null if not found or decryption fails.
        /// </summary>
        public string? GetSecret(string key)
        {
            var filePath = GetFilePath(key);
            if (!File.Exists(filePath))
            {
                _logger.LogDebug("Secret '{Key}' not found in secure storage", key);
                return null;
            }

            try
            {
                var encryptedBytes = File.ReadAllBytes(filePath);
                var plainBytes = ProtectedData.Unprotect(encryptedBytes, null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(plainBytes);
            }
            catch (CryptographicException ex)
            {
                _logger.LogWarning(ex, "Failed to decrypt secret '{Key}' — may have been stored by a different user", key);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving secret '{Key}'", key);
                return null;
            }
        }

        /// <summary>
        /// Checks whether a secret exists in secure storage.
        /// </summary>
        public bool HasSecret(string key)
        {
            return File.Exists(GetFilePath(key));
        }

        /// <summary>
        /// Removes a secret from secure storage.
        /// </summary>
        public void RemoveSecret(string key)
        {
            var filePath = GetFilePath(key);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                _logger.LogInformation("Secret '{Key}' removed from secure storage", key);
            }
        }

        private string GetFilePath(string key)
        {
            // Sanitize key to be a valid filename
            var safeKey = string.Join("_", key.Split(Path.GetInvalidFileNameChars()));
            return Path.Combine(_storageDirectory, $"{safeKey}.dat");
        }
    }
}
