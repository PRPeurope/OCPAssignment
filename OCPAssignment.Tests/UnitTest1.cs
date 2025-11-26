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
    public void Test_Discount_Default()
    {
        Customer c = new ("Jake", "Fake");
        DiscountCalculator discount = new();
        Assert.Equal(0.00,discount.CalculateDiscount(c));
    }

    [Fact]
    public void Test_MembershipCost_Default()
    {
        Customer c = new ("Jake", "Fake");
        MembershipCostCalculator membershipCost = new();
        Assert.Equal(0.00,membershipCost.CalculateMembership(c,6));
        Assert.Equal(0.00,membershipCost.CalculateMembership(c,12));
        Assert.Equal(0.00,membershipCost.CalculateMembership(c,18));
    }

    [Fact]
    public void Test_Discount_Regular()
    {
        Customer c = new ("Jake", "Regular");
        DiscountCalculator discount = new();
        Assert.Equal(0.05,discount.CalculateDiscount(c));
    }

    [Fact]
    public void Test_MembershipCost_Regular()
    {
        Customer c = new ("Jake", "Regular");
        MembershipCostCalculator membershipCost = new();
        Assert.Equal(2400,membershipCost.CalculateMembership(c,6));
        Assert.Equal(4800,membershipCost.CalculateMembership(c,12));
        Assert.Equal(7200,membershipCost.CalculateMembership(c,18));
    }

    [Fact]
    public void Test_Discount_Premium()
    {
        Customer c = new ("Jake", "Premium");
        DiscountCalculator discount = new();
        Assert.Equal(0.10,discount.CalculateDiscount(c));
    }

    [Fact]
    public void Test_MembershipCost_Premium()
    {
        Customer c = new ("Jake", "Premium");
        MembershipCostCalculator membershipCost = new();
        Assert.Equal(3600,membershipCost.CalculateMembership(c,6));
        Assert.Equal(6200,membershipCost.CalculateMembership(c,12));
        Assert.Equal(9200,membershipCost.CalculateMembership(c,18));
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
