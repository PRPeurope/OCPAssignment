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

}
