using Microsoft.VisualStudio.TestTools.UnitTesting;
using Exercice1; // adapte si besoin

namespace Exercice1.Tests
{
    [TestClass]
    public class GradingCalculatorTest
    {
        [TestMethod]
        public void GetGrade_Score95_Attendance90_ReturnsA()
        {
            // Arrange
            var calculator = new GradingCalculatorTest();
            calculator.Score = 95;
            calculator.AttendancePercentage = 90;

            // Act
            var result = calculator.GetGrade();

            // Assert
            Assert.AreEqual('A', result);
        }

        [TestMethod]
        public void GetGrade_Score85_Attendance90_ReturnsB()
        {
            // Arrange
            var calculator = new GradingCalculatorTest
            {
                Score = 85,
                AttendancePercentage = 90
            };

            // Act
            var result = calculator.GetGrade();

            // Assert
            Assert.AreEqual('B', result);
        }

        [TestMethod]
        public void GetGrade_Score50_Attendance90_ReturnsF()
        {
            // Arrange
            var calculator = new GradingCalculatorTest
            {
                Score = 50,
                AttendancePercentage = 90
            };

            // Act
            var result = calculator.GetGrade();

            // Assert
            Assert.AreEqual('F', result);
        }
    }
}
