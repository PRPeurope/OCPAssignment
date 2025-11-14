using System;
using System.Collections.Generic;

namespace OCPExample
{
    public class Customer
    {
        public string Name { get; set; }
        public string MembershipType { get; set; }

        public Customer(string name, string membershipType)
        {
            Name = name;
            MembershipType = membershipType;
        }
    }

    public class DiscountCalculator
    {
        public double CalculateDiscount(Customer customer)
        {
            if (customer.MembershipType == "Regular")
            {
                return 0.05; // 5% discount
            }
            else if (customer.MembershipType == "Premium")
            {
                return 0.10; // 10% discount
            }
            else if (customer.MembershipType == "VIP")
            {
                return 0.20; // 20% discount
            }
            else
            {
                return 0.00; // No discount
            }
        }

    }
    public class MembershipCostCalculator
    {
        public double CalculateMembership(Customer customer, int months)
        {
            if (customer.MembershipType == "Regular")
            {
                return 400 * months;
            }
            else if (customer.MembershipType == "Premium")
            {
                return months < 12 ? 600 * months : (500 * months) + 200;
            }
            else if (customer.MembershipType == "VIP")
            {
                return months < 18 ? 900 * months : (550 * months) + 300;
            }
            else
            {
                return 0.00; // What Now? Is this even right?
            }
        }
    }
}
