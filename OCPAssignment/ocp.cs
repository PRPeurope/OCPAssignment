using System;
using System.Collections.Generic;

namespace OCPExample
{

    public abstract class Customer
    {
        public string Name { get; set; }
        public string MembershipType { get; set; }

        public abstract double CalculateDiscount();
        public abstract double CalculateMembership(int months);
    }

    public class Regular : Customer
    {
        public Regular(string name)
        {
            this.Name = name;
            this.MembershipType = "Regular";
        }
        public override double CalculateDiscount()
        {
            return 0.05;
        }

        public override double CalculateMembership(int months)
        {
            return 400 * months;
        }

    }

    public class Premium : Customer
    {
        public Premium(string name)
        {
            this.Name = name;
            this.MembershipType = "Premium";
        }
        public override double CalculateDiscount()
            {
            return 0.10;
            }

        public override double CalculateMembership(int months)
            {
                return months < 12 ? 600 * months : (500 * months) + 200;
            }
    }

    public class VIP : Customer
    {
        public VIP(string name)
        {
            this.Name = name;
            this.MembershipType = "VIP";
        }
        public override double CalculateDiscount()
        {
            return 0.20;
        }

        public override double CalculateMembership(int months)
        {
            return months < 18 ? 900 * months : (550 * months) + 300;
        }
    }
}
