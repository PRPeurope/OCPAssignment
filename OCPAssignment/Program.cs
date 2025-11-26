using OCPExample;

namespace Program
{
    public class Program
    {
        public static void Main()
        {
            var customers = new List<Customer>
            {
                new Regular("Alice"),
                new Premium("Bob"),
                new VIP("Cathy")
            };

            foreach (var c in customers)
            {
                double discount = c.CalculateDiscount();
                Console.WriteLine($"{c.Name} ({c.MembershipType}) gets {discount * 100}% discount.");
            }

            foreach (var c in customers)
            {
                double membershipCost = c.CalculateMembership(12);
                Console.WriteLine($"{c.Name} ({c.MembershipType}) for 12 months costs {membershipCost}.");

                membershipCost = c.CalculateMembership(18);
                Console.WriteLine($"{c.Name} ({c.MembershipType}) for 18 months costs {membershipCost}.");

                membershipCost = c.CalculateMembership(24);
                Console.WriteLine($"{c.Name} ({c.MembershipType}) for 24 months costs {membershipCost}.");
            }
        }
    }
}
