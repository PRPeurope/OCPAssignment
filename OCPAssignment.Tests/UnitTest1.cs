using Xunit;
using OCPExample;

namespace OCPTests;

public class UnitTest1
{
    [Fact]
    public void BaseTest()
    {
        Customer c = new ("je moeder","Fake");
        Assert.Equal("je moeder",c.Name);
    }
}
