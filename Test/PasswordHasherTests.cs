using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fitness_Tracker.Utils;
using System;

namespace Fitness_Tracker_Tests
{
    /// <summary>
    /// Test class for PasswordHasher utility functions
    /// Tests password hashing and verification with various inputs and edge cases
    /// </summary>
    [TestClass]
    public class PasswordHasherTests
    {
        [TestMethod]
        [TestCategory("PasswordHashing")]
        public void HashPassword_ValidPassword_ReturnsHashedString()
        {
            // Arrange
            string password = "NewTestPass456";
            
            // Act
            string hashedPassword = PasswordHasher.HashPassword(password);
            
            // Assert
            Assert.IsNotNull(hashedPassword, "Hashed password should not be null");
            Assert.IsTrue(hashedPassword.Contains("."), "Hashed password should contain salt separator");
            Assert.AreNotEqual(password, hashedPassword, "Hashed password should be different from original");
            
            string[] parts = hashedPassword.Split('.');
            Assert.AreEqual(2, parts.Length, "Hashed password should have exactly 2 parts (salt.hash)");
        }

        [TestMethod]
        [TestCategory("PasswordHashing")]
        public void HashPassword_SamePasswordTwice_ReturnsDifferentHashes()
        {
            // Arrange
            string password = "RepeatablePass789";
            
            // Act
            string hash1 = PasswordHasher.HashPassword(password);
            string hash2 = PasswordHasher.HashPassword(password);
            
            // Assert
            Assert.AreNotEqual(hash1, hash2, "Same password should produce different hashes due to random salt");
        }

        [TestMethod]
        [TestCategory("PasswordHashing")]
        public void HashPassword_EmptyPassword_ReturnsHash()
        {
            // Arrange
            string password = " ";
            
            // Act
            string hashedPassword = PasswordHasher.HashPassword(password);
            
            // Assert
            Assert.IsNotNull(hashedPassword, "Empty password should still produce a hash");
            Assert.IsTrue(hashedPassword.Contains("."), "Empty password hash should contain salt separator");
        }

        [TestMethod]
        [TestCategory("PasswordHashing")]
        public void HashPassword_NullPassword_ThrowsException()
        {
            // Arrange
            string password = null;
            
            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => 
                PasswordHasher.HashPassword(password),
                "Null password should throw ArgumentNullException");
        }

        [TestMethod]
        [TestCategory("PasswordHashing")]
        public void HashPassword_LongPassword_ReturnsHash()
        {
            // Arrange
            string password = "AnotherLongPasswordWithEvenMoreCharactersToTest1234567890!@#";
            
            // Act
            string hashedPassword = PasswordHasher.HashPassword(password);
            
            // Assert
            Assert.IsNotNull(hashedPassword, "Long password should produce a hash");
            Assert.IsTrue(hashedPassword.Contains("."), "Long password hash should contain salt separator");
        }

        [TestMethod]
        [TestCategory("PasswordHashing")]
        public void HashPassword_SpecialCharacters_ReturnsHash()
        {
            // Arrange
            string password = "!@#QWErty123$%^&*()_+";
            
            // Act
            string hashedPassword = PasswordHasher.HashPassword(password);
            
            // Assert
            Assert.IsNotNull(hashedPassword, "Password with special characters should produce a hash");
            Assert.IsTrue(hashedPassword.Contains("."), "Special character password hash should contain salt separator");
        }

        [TestMethod]
        [TestCategory("PasswordVerification")]
        public void VerifyPassword_CorrectPassword_ReturnsTrue()
        {
            // Arrange
            string password = "MySecretPass321";
            string hashedPassword = PasswordHasher.HashPassword(password);
            
            // Act
            bool result = PasswordHasher.VerifyPassword(password, hashedPassword);
            
            // Assert
            Assert.IsTrue(result, "Correct password should be verified successfully");
        }

        [TestMethod]
        [TestCategory("PasswordVerification")]
        public void VerifyPassword_IncorrectPassword_ReturnsFalse()
        {
            // Arrange
            string correctPassword = "MySecretPass321";
            string incorrectPassword = "NotMyPass654";
            string hashedPassword = PasswordHasher.HashPassword(correctPassword);
            
            // Act
            bool result = PasswordHasher.VerifyPassword(incorrectPassword, hashedPassword);
            
            // Assert
            Assert.IsFalse(result, "Incorrect password should fail verification");
        }

        [TestMethod]
        [TestCategory("PasswordVerification")]
        public void VerifyPassword_EmptyPassword_ReturnsFalse()
        {
            // Arrange
            string correctPassword = "RealPassword987";
            string emptyPassword = " ";
            string hashedPassword = PasswordHasher.HashPassword(correctPassword);
            
            // Act
            bool result = PasswordHasher.VerifyPassword(emptyPassword, hashedPassword);
            
            // Assert
            Assert.IsFalse(result, "Empty password should fail verification");
        }

        [TestMethod]
        [TestCategory("PasswordVerification")]
        public void VerifyPassword_NullPassword_ThrowsException()
        {
            // Arrange
            string correctPassword = "RealPassword987";
            string nullPassword = null;
            string hashedPassword = PasswordHasher.HashPassword(correctPassword);
            
            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => 
                PasswordHasher.VerifyPassword(nullPassword, hashedPassword),
                "Null password should throw ArgumentNullException");
        }

        [TestMethod]
        [TestCategory("PasswordVerification")]
        public void VerifyPassword_InvalidHashFormat_ReturnsFalse()
        {
            // Arrange
            string password = "NewTestPass456";
            string invalidHash = "NoDotSeparatorHash";
            
            // Act
            bool result = PasswordHasher.VerifyPassword(password, invalidHash);
            
            // Assert
            Assert.IsFalse(result, "Invalid hash format should return false");
        }

        [TestMethod]
        [TestCategory("PasswordVerification")]
        public void VerifyPassword_HashWithMultipleDots_ReturnsFalse()
        {
            // Arrange
            string password = "NewTestPass456";
            string invalidHash = "salt.hash.more";
            
            // Act
            bool result = PasswordHasher.VerifyPassword(password, invalidHash);
            
            // Assert
            Assert.IsFalse(result, "Hash with multiple dots should return false");
        }

        [TestMethod]
        [TestCategory("PasswordVerification")]
        public void VerifyPassword_EmptyHashParts_ReturnsFalse()
        {
            // Arrange
            string password = "NewTestPass456";
            string invalidHash = ".";
            
            // Act
            bool result = PasswordHasher.VerifyPassword(password, invalidHash);
            
            // Assert
            Assert.IsFalse(result, "Hash with empty parts should return false");
        }

        [TestMethod]
        [TestCategory("PasswordVerification")]
        public void VerifyPassword_InvalidBase64Salt_ThrowsException()
        {
            // Arrange
            string password = "NewTestPass456";
            string invalidHash = "BadBase64$$$.validhashpart";
            
            // Act & Assert
            Assert.ThrowsException<FormatException>(() => 
                PasswordHasher.VerifyPassword(password, invalidHash),
                "Invalid base64 salt should throw FormatException");
        }

        [TestMethod]
        [TestCategory("PasswordVerification")]
        public void VerifyPassword_InvalidBase64Hash_ThrowsException()
        {
            // Arrange
            string password = "NewTestPass456";
            // Create a valid salt but invalid hash
            string validSalt = Convert.ToBase64String(new byte[16]);
            string invalidHash = validSalt + ".BadBase64$$$";
            
            // Act & Assert
            Assert.ThrowsException<FormatException>(() => 
                PasswordHasher.VerifyPassword(password, invalidHash),
                "Invalid base64 hash should throw FormatException");
        }

        [TestMethod]
        [TestCategory("PasswordVerification")]
        public void VerifyPassword_CaseSensitive_ReturnsFalse()
        {
            // Arrange
            string password = "CaseSensitivePASS";
            string wrongCasePassword = "casesensitivepass";
            string hashedPassword = PasswordHasher.HashPassword(password);
            
            // Act
            bool result = PasswordHasher.VerifyPassword(wrongCasePassword, hashedPassword);
            
            // Assert
            Assert.IsFalse(result, "Password verification should be case sensitive");
        }

        [TestMethod]
        [TestCategory("Security")]
        public void HashPassword_MultipleCallsProduceDifferentSalts()
        {
            // Arrange
            string password = "SaltTestPass!@#";
            
            // Act
            string hash1 = PasswordHasher.HashPassword(password);
            string hash2 = PasswordHasher.HashPassword(password);
            string hash3 = PasswordHasher.HashPassword(password);
            
            // Extract salts
            string salt1 = hash1.Split('.')[0];
            string salt2 = hash2.Split('.')[0];
            string salt3 = hash3.Split('.')[0];
            
            // Assert
            Assert.AreNotEqual(salt1, salt2, "Different hash calls should produce different salts");
            Assert.AreNotEqual(salt2, salt3, "Different hash calls should produce different salts");
            Assert.AreNotEqual(salt1, salt3, "Different hash calls should produce different salts");
        }

        [TestMethod]
        [TestCategory("Integration")]
        public void HashAndVerify_CompleteWorkflow_WorksCorrectly()
        {
            // Arrange
            string[] testPasswords = {
                "AlphaPass1",
                "BetaP@ss2!",
                "98765",
                "b",
                "SuperLongPasswordForTestingPurposes09876!@#$$%"
            };
            
            foreach (string password in testPasswords)
            {
                // Act
                string hashed = PasswordHasher.HashPassword(password);
                bool verificationResult = PasswordHasher.VerifyPassword(password, hashed);
                
                // Assert
                Assert.IsTrue(verificationResult, $"Complete workflow should work for password: {password}");
            }
        }
    }
}
