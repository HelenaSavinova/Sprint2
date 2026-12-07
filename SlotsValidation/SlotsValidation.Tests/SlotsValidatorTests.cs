namespace SlotsValidation.Tests;

[TestClass]
public class SlotsValidatorTests
{
    [TestMethod]
    public void IsValidSlots_EmptyString_ReturnsTrue()
    {
        // Arrange
        var validator = new SlotsValidator();

        string slots = "";

        // Act
        bool result = validator.IsValidSlots(slots);

        // Assert
        Assert.IsTrue(result);
    }
}