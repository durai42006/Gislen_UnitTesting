using BankApp;

namespace XUnitTest
{
    public class UnitTest1
    {
        [Trait("category", "sample")]
        [Theory]
        [InlineData("Hello")]
        public void DisplayOutput_PassString_SameInputString(string input)
        {
            //Arrange 
            Program bank = new Program();

            // Act
            var actual = bank.DisplayOutput(input);

            // Assertion
            Assert.Equal(input, actual);
        }
    }
}