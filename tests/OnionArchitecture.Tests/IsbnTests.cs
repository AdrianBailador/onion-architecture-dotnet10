using OnionArchitecture.Domain;
using Xunit;

namespace OnionArchitecture.Tests;

public class IsbnTests
{
    [Theory]
    [InlineData("0306406152")]
    [InlineData("978-0-306-40615-7")]
    public void Accepts_10_or_13_digit_values(string value)
    {
        var isbn = new Isbn(value);

        Assert.True(isbn.Value.Length is 10 or 13);
    }

    [Fact]
    public void Strips_hyphens_before_validating_length()
    {
        var isbn = new Isbn("978-0-306-40615-7");

        Assert.Equal("9780306406157", isbn.Value);
    }

    [Fact]
    public void Rejects_a_value_with_the_wrong_length()
    {
        Assert.Throws<ArgumentException>(() => new Isbn("12345"));
    }
}
