using Xunit;

namespace OCPTests;

public class UnitTest1
{
    [Fact]
    public void BaseTest()
    {
        Customer c = new ("je moeder","Fake");
        Assert.Equal(c.Name,"je moeder");
    }
}
