
namespace DipLab;

public static class Program
{
    static void Check(bool ok, string message)
    {
        if (!ok)
            throw new InvalidOperationException(message);
    }

    static string StudentScreen(IBooking access) =>
        access.Reserve(new Student("Student1", "STUDENT"));

    static int AdminScreen(IAdministration access) => access.Count();

    private sealed class DecliningPayment : IPaymentPort
    {
        public List<int> Attempts { get; } = new();

        public bool Charge(int cents)
        {
            Attempts.Add(cents);
            return false;
        }
    }

    public static void Main()
    {
        // Testi i parë: pagesa normale me Card
        var card = new Card();
        var service = new ReservationService(card);

        var course = service.Course;
        var store = service.Store;
        var sms = service.Notifier;

        string first = StudentScreen(service);

        string second = service.Reserve(
            new Student("Student2", "STANDARD")
        );

        Console.WriteLine(
            $"Student1 {first} Student2 {second} [{string.Join(", ", card.Charges)}]"
        );

        Check(
            first == "CONFIRMED" && second == "FULL",
            "Kapaciteti"
        );

        Check(
            card.Charges.SequenceEqual(new[] { 9000 }) &&
            course.Seats == 0,
            "Pagesa"
        );

        Check(
            store.Rows.Count == 1 &&
            store.Rows[0].Student == "Student1",
            "Ruajtja"
        );

        Check(
            sms.Messages.SequenceEqual(new[]
            {
                "Student1, Java Advanced u konfirmua për 90,00 €"
            }),
            "SMS"
        );

        // Testi i dytë: refuzimi i një pagese të vlefshme
        var decliningPayment = new DecliningPayment();
        var declineService = new ReservationService(decliningPayment);

        string declined = declineService.Reserve(
            new Student("Student3", "STANDARD")
        );

        Console.WriteLine(
            $"Student3 {declined} [{string.Join(", ", decliningPayment.Attempts)}]"
        );

        Check(
            declined == "DECLINED",
            "Refuzimi i pagesës së vlefshme"
        );

        Check(
            decliningPayment.Attempts.SequenceEqual(new[] { 10000 }),
            "Pagesa e vlefshme duhet të provohet"
        );

        Check(
            declineService.Course.Seats == 1 &&
            declineService.Store.Rows.Count == 0 &&
            declineService.Notifier.Messages.Count == 0,
            "Refuzimi nuk duhet të krijojë rezervim"
        );

        Console.WriteLine("Te gjitha kontrollet kaluan me sukses.");
    }
}
