public static class PricingTest
{
    public static void Run()
    {
        var pricing = CreatePricingService();

        Verify(pricing, "STANDARD", 10000, 10000);
        Verify(pricing, "STUDENT", 10000, 9000);
        Verify(pricing, "PROFESSOR", 10000, 8000);
        Verify(pricing, "ALUMNI", 10000, 8500);
        Verify(pricing, "STAFF", 10000, 7500);
        Verify(pricing, "OTHER", 10000, 10000);

        Verify(pricing, "STUDENT", 10001, 9000);
        Verify(pricing, "STAFF", 12345, 9258);

        Verify(pricing, "staff", 10000, 7500);

        Console.WriteLine("All pricing tests passed.");
    }

    public static PricingService CreatePricingService()
    {
        return new PricingService(
            new IPricingPolicy[]
            {
                new PercentageDiscountPolicy("STUDENT", 10),
                new PercentageDiscountPolicy("PROFESSOR", 20),
                new PercentageDiscountPolicy("ALUMNI", 15),
                new PercentageDiscountPolicy("STAFF", 25)
            });
    }

    private static void Verify(
        PricingService pricing,
        string plan,
        int fee,
        int expected)
    {
        int actual = pricing.Price(plan, fee);

        if (actual != expected)
        {
            throw new Exception(
                $"{plan} expected {expected}, got {actual}");
        }

        Console.WriteLine(
            $"{plan} ({fee}) = {actual} OK");
    }
}
