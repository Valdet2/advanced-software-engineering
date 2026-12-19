public interface IPricingPolicy
{
    string Plan { get; }

    int Calculate(int fee);
}
