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

    [Fact]
    public void Test_Discount_Regular()
    {
        Customer c = new ("Jake", "Regular");
        Assert.Equal(0.05,c.CalculateDiscount());
    }

    [Fact]
    public void Test_MembershipCost_Regular()
    {
        Customer c = new ("Jake", "Regular");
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
        Customer c = new ("Jake", "VIP");
        DiscountCalculator discount = new();
        Assert.Equal(0.20,discount.CalculateDiscount(c));
    }

    [Fact]
    public void Test_MembershipCost_VIP()
    {
        Customer c = new ("Jake", "VIP");
        MembershipCostCalculator membershipCost = new();
        Assert.Equal(5400,membershipCost.CalculateMembership(c,6));
        Assert.Equal(10800,membershipCost.CalculateMembership(c,12));
        Assert.Equal(10200,membershipCost.CalculateMembership(c,18));
    }
}
