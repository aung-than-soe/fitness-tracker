using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fitness_Tracker.Utils;
using System;

namespace Fitness_Tracker_Tests
{
    /// <summary>
    /// Test class for IsNumber utility function
    /// Tests number validation with various inputs including edge cases and invalid data
    /// </summary>
    [TestClass]
    public class IsNumberTests
    {
        [TestMethod]
        [TestCategory("ValidNumbers")]
        public void IsNumberOrNot_ValidSingleDigit_ReturnsTrue()
        {
            // Arrange
            string input = "7";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsTrue(result, "Single digit should be recognized as number");
        }

        [TestMethod]
        [TestCategory("ValidNumbers")]
        public void IsNumberOrNot_ValidMultipleDigits_ReturnsTrue()
        {
            // Arrange
            string input = "67890";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsTrue(result, "Multiple digits should be recognized as number");
        }

        [TestMethod]
        [TestCategory("ValidNumbers")]
        public void IsNumberOrNot_Zero_ReturnsTrue()
        {
            // Arrange
            string input = "00";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsTrue(result, "Zero should be recognized as number");
        }

        [TestMethod]
        [TestCategory("ValidNumbers")]
        public void IsNumberOrNot_LeadingZeros_ReturnsTrue()
        {
            // Arrange
            string input = "00056";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsTrue(result, "Numbers with leading zeros should be recognized as numbers");
        }

        [TestMethod]
        [TestCategory("ValidNumbers")]
        public void IsNumberOrNot_LargeNumber_ReturnsTrue()
        {
            // Arrange
            string input = "987654321098765";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsTrue(result, "Large numbers should be recognized as numbers");
        }

        [TestMethod]
        [TestCategory("InvalidInputs")]
        public void IsNumberOrNot_NullInput_ReturnsFalse()
        {
            // Arrange
            string input = null;
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Null input should return false");
        }

        [TestMethod]
        [TestCategory("InvalidInputs")]
        public void IsNumberOrNot_EmptyString_ReturnsFalse()
        {
            // Arrange
            string input = "";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Empty string should return false");
        }

        [TestMethod]
        [TestCategory("InvalidInputs")]
        public void IsNumberOrNot_WhitespaceOnly_ReturnsFalse()
        {
            // Arrange
            string input = "\t\t";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Whitespace-only string should return false");
        }

        [TestMethod]
        [TestCategory("InvalidInputs")]
        public void IsNumberOrNot_SingleLetter_ReturnsFalse()
        {
            // Arrange
            string input = "z";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Single letter should return false");
        }

        [TestMethod]
        [TestCategory("InvalidInputs")]
        public void IsNumberOrNot_MultipleLetters_ReturnsFalse()
        {
            // Arrange
            string input = "xyz";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Multiple letters should return false");
        }

        [TestMethod]
        [TestCategory("InvalidInputs")]
        public void IsNumberOrNot_MixedLettersAndNumbers_ReturnsFalse()
        {
            // Arrange
            string input = "456def";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Mixed letters and numbers should return false");
        }

        [TestMethod]
        [TestCategory("InvalidInputs")]
        public void IsNumberOrNot_NumbersWithLetters_ReturnsFalse()
        {
            // Arrange
            string input = "b789";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Numbers preceded by letters should return false");
        }

        [TestMethod]
        [TestCategory("InvalidInputs")]
        public void IsNumberOrNot_DecimalNumber_ReturnsFalse()
        {
            // Arrange
            string input = "56.78";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Decimal numbers should return false (only integers accepted)");
        }

        [TestMethod]
        [TestCategory("InvalidInputs")]
        public void IsNumberOrNot_NegativeNumber_ReturnsFalse()
        {
            // Arrange
            string input = "-456";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Negative numbers should return false (minus sign not a digit)");
        }

        [TestMethod]
        [TestCategory("InvalidInputs")]
        public void IsNumberOrNot_PositiveSignNumber_ReturnsFalse()
        {
            // Arrange
            string input = "+789";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Numbers with positive sign should return false (plus sign not a digit)");
        }

        [TestMethod]
        [TestCategory("InvalidInputs")]
        public void IsNumberOrNot_SpecialCharacters_ReturnsFalse()
        {
            // Arrange
            string[] specialInputs = { "456@", "#789", "!000", "*111", "222$", "333%", "^444", "555&", "(666)", "777[", "]888" };
            
            foreach (string input in specialInputs)
            {
                // Act
                bool result = IsNumber.IsNumberOrNot(input);
                
                // Assert
                Assert.IsFalse(result, $"Input with special characters '{input}' should return false");
            }
        }

        [TestMethod]
        [TestCategory("InvalidInputs")]
        public void IsNumberOrNot_NumbersWithSpaces_ReturnsFalse()
        {
            // Arrange
            string input = "4 5 6";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Numbers with spaces should return false");
        }

        [TestMethod]
        [TestCategory("InvalidInputs")]
        public void IsNumberOrNot_LeadingOrTrailingSpaces_ReturnsFalse()
        {
            // Arrange
            string[] spacedInputs = { " 456", "789 ", " 101 " };
            
            foreach (string input in spacedInputs)
            {
                // Act
                bool result = IsNumber.IsNumberOrNot(input);
                
                // Assert
                Assert.IsFalse(result, $"Input with spaces '{input}' should return false");
            }
        }

        [TestMethod]
        [TestCategory("EdgeCases")]
        public void IsNumberOrNot_UnicodeDigits_ReturnsFalse()
        {
            // Arrange
            string input = "４５６"; // Full-width digits (Unicode)
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Unicode digits should return false (only ASCII 0-9 accepted)");
        }

        [TestMethod]
        [TestCategory("EdgeCases")]
        public void IsNumberOrNot_HexadecimalNumbers_ReturnsFalse()
        {
            // Arrange
            string[] hexInputs = { "0x789", "FEDCBA", "789FED" };
            
            foreach (string input in hexInputs)
            {
                // Act
                bool result = IsNumber.IsNumberOrNot(input);
                
                // Assert
                Assert.IsFalse(result, $"Hexadecimal input '{input}' should return false");
            }
        }

        [TestMethod]
        [TestCategory("EdgeCases")]
        public void IsNumberOrNot_ScientificNotation_ReturnsFalse()
        {
            // Arrange
            string input = "2e10";
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Scientific notation should return false");
        }

        [TestMethod]
        [TestCategory("BoundaryTesting")]
        public void IsNumberOrNot_BoundaryDigits_ReturnsCorrectResults()
        {
            // Test boundary characters around digits (ASCII values)
            // '0' = 48, '9' = 57
            // '/' = 47 (just before '0')
            // ':' = 58 (just after '9')
            
            // Arrange & Act & Assert
            Assert.IsFalse(IsNumber.IsNumberOrNot("-"), "Character before '0' should return false");
            Assert.IsTrue(IsNumber.IsNumberOrNot("1"), "Character '1' should return true");
            Assert.IsTrue(IsNumber.IsNumberOrNot("8"), "Character '8' should return true");
            Assert.IsFalse(IsNumber.IsNumberOrNot(";"), "Character after '9' should return false");
        }

        [TestMethod]
        [TestCategory("PerformanceTesting")]
        public void IsNumberOrNot_VeryLongValidNumber_ReturnsTrue()
        {
            // Arrange
            string input = new string('9', 500); // 500 digit number
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsTrue(result, "Very long valid number should return true");
        }

        [TestMethod]
        [TestCategory("PerformanceTesting")]
        public void IsNumberOrNot_VeryLongInvalidString_ReturnsFalse()
        {
            // Arrange
            string input = new string('b', 500); // 500 character string
            
            // Act
            bool result = IsNumber.IsNumberOrNot(input);
            
            // Assert
            Assert.IsFalse(result, "Very long invalid string should return false");
        }

        [TestMethod]
        [TestCategory("RealWorldScenarios")]
        public void IsNumberOrNot_CommonUserInputs_ReturnsExpectedResults()
        {
            // Arrange - Common inputs users might enter
            var testCases = new (string input, bool expected)[]
            {
                ("456", true),           // Valid number
                ("11", true),            // Zero
                ("000", true),           // Multiple zeros
                ("abc", false),          // Letters
                ("\t", false),          // Tab
                ("34.56", false),        // Decimal
                ("-9", false),           // Negative
                ("+8", false),           // Positive sign
                ("8lb", false),          // Number with unit
                ("num42", false),        // Text with number
                ("2,000", false),        // Number with comma
                ("456-789", false),      // Phone number format
                ("34/56", false),        // Date format
                ("456.789.123", false),  // IP-like format
                ("2e20", false),         // Scientific notation
            };
            
            foreach (var (input, expected) in testCases)
            {
                // Act
                bool result = IsNumber.IsNumberOrNot(input);
                
                // Assert
                Assert.AreEqual(expected, result, $"Input '{input}' should return {expected}");
            }
        }
    }
}
