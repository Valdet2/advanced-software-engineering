public sealed class RetryNotifier : INotifier
{
    private readonly INotifier next;

    public RetryNotifier(INotifier next) 
    {
        this.next = next;
    }

    public void Send(string to, string msg)
    {
        try
        {
            next.Send(to, msg);
        }
        catch (TemporaryFailure)
        {
             next.Send(to, msg);
        }
    }
}
