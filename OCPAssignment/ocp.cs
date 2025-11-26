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

}
