namespace ProjectName.Tests;

public sealed class Class1Tests
{
    [Fact]
    public void Greet_ValidName_ReturnsGreetingWithName()
    {
        var sut = new Class1("Hello");

        var result = sut.Greet("World");

        Assert.Equal("Hello, World!", result);
    }

    [Fact]
    public void Greet_BlankName_Throws()
    {
        var sut = new Class1("Hello");

        Assert.Throws<ArgumentException>(() => sut.Greet(" "));
    }
}
