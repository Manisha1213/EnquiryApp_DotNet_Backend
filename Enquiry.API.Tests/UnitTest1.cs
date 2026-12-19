namespace Enquiry.API.Tests;

public class UnitTest1
{
  [Fact]
  public void Test1_Pass()
  {
    // Arrange
    int expected = 10;

    // Act
    int actual = 5 + 5;

    // Assert
    Assert.Equal(expected, actual);
  }
}
