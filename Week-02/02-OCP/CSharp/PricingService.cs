public class PricingService
{
    private readonly Dictionary<string, IPricingPolicy> policies;

    public PricingService(IEnumerable<IPricingPolicy> policies)
    {
        ArgumentNullException.ThrowIfNull(policies);

        this.policies = new Dictionary<string, IPricingPolicy>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var policy in policies)
        {
            ArgumentNullException.ThrowIfNull(policy);

            if (!this.policies.TryAdd(policy.Plan, policy))
            {
                throw new ArgumentException(
                    $"A pricing policy for '{policy.Plan}' already exists.",
                    nameof(policies));
            }
        }
    }

    public int Price(string? plan, int fee)
    {
        if (fee < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(fee),
                "Fee cannot be negative.");
        }

        if (plan != null &&
            policies.TryGetValue(plan, out var policy))
        {
            return policy.Calculate(fee);
        }

        return fee;
    }
}
