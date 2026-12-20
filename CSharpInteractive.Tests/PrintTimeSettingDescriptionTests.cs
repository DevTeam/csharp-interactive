namespace CSharpInteractive.Tests;

public class PrintTimeSettingDescriptionTests
{
    [Fact]
    public void ShouldProvideKey()
    {
        // Given
        var description = new PrintTimeSettingDescription();

        // When

        // Then
        description.SettingType.ShouldBe(typeof(PrintTime));
        description.Key.ShouldBe("time");
        description.IsVisible.ShouldBeTrue();
    }
}
