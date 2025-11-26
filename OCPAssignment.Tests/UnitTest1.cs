using Xunit;
using OCPExample;

namespace OCPTests;

public class UnitTest1
{
    [Fact]
    public void Test_New_Regular()
    {
        Regular c = new ("Jake");
        Assert.Equal("Jake",c.Name);
        Assert.Equal("Regular",c.MembershipType);
    }

    [Fact]
    public void Test_New_Regular()
    {
        Premium c = new ("Jake");
        Assert.Equal("Jake",c.Name);
        Assert.Equal("Premium",c.MembershipType);
    }
    
    [Fact]
    public void Test_New_VIP()
    {
        VIP c = new ("Jake");
        Assert.Equal("Jake",c.Name);
        Assert.Equal("VIP",c.MembershipType);
    }

    [Fact]
    public void Test_Discount_Regular()
    {
        Regular c = new ("Jake");
        Assert.Equal(0.05,c.CalculateDiscount());
    }

    [Fact]
    public void Test_MembershipCost_Regular()
    {
        Regular c = new ("Jake");
        Assert.Equal(2400,c.CalculateMembership(6));
        Assert.Equal(4800,c.CalculateMembership(12));
        Assert.Equal(7200,c.CalculateMembership(18));
    }

    [Fact]
    public void Test_Discount_Premium()
    {
        Premium c = new ("Jake");
        Assert.Equal(0.10,c.CalculateDiscount());
    }

    [Fact]
    public void Test_MembershipCost_Premium()
    {
        Premium c = new ("Jake");
        Assert.Equal(3600,c.CalculateMembership(6));
        Assert.Equal(6200,c.CalculateMembership(12));
        Assert.Equal(9200,c.CalculateMembership(18));
    }

    [Fact]
    public void Test_Discount_VIP()
    {
        VIP c = new ("Jake");
        Assert.Equal(0.20,c.CalculateDiscount());
    }

    [Fact]
    public void Test_MembershipCost_VIP()
    {
        VIP c = new ("Jake");
        Assert.Equal(5400,c.CalculateMembership(6));
        Assert.Equal(10800,c.CalculateMembership(12));
        Assert.Equal(10200,c.CalculateMembership(18));
    }
}
