public class PercentageDiscountPolicy : IPricingPolicy
{
    public string Plan { get; }

    public int DiscountPercent { get; }

    public PercentageDiscountPolicy(string plan, int discountPercent)
    {
        if (string.IsNullOrWhiteSpace(plan))
        {
            throw new ArgumentException(
                "Plan name cannot be empty.",
                nameof(plan));
        }

        if (discountPercent < 0 || discountPercent > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(discountPercent),
                "Discount must be between 0 and 100.");
        }

        Plan = plan;
        DiscountPercent = discountPercent;
    }

    public int Calculate(int fee)
    {
        if (fee < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(fee),
                "Fee cannot be negative.");
        }

        return (int)((long)fee * (100 - DiscountPercent) / 100);
    }
}
