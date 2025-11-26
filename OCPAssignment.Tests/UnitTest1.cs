using Xunit;
using OCPExample;

namespace OCPTests;

public class UnitTest1
{
    [Fact]
    public void Test_Customer_Name()
    {
        Customer c = new ("Jake","Fake");
        Assert.Equal("Jake",c.Name);
    }

}
