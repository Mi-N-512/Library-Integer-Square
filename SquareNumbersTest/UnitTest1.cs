using SquareNumbersTest;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Xunit;

namespace SquareNumbersTest
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            //Arrange
            int num = 5;
            int expectedres = 25;
            //Act
            int actualres = SquareNumber.Program.GetSquareNumber(num);
            //Assert
            Assert.Equal(expectedres, actualres);
        }
    }
}