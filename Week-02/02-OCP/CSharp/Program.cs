Console.OutputEncoding = System.Text.Encoding.UTF8;

if (args.Contains("--test"))
{
    PricingTest.Run();
    ReservationTest.Run();
    return;
}

var course = new Course("Java Advanced", 10000, 1);

var pricing = PricingTest.CreatePricingService();

var service = new ReservationService(course, pricing);

Console.WriteLine(
    "Ana " + service.Reserve(new Student("Ana", "STUDENT")));

Console.WriteLine(
    "Ben " + service.Reserve(new Student("Ben", "STANDARD")));

Console.WriteLine(service.Messages[0]);

Console.WriteLine(
    "Pagesat në centë [" +
    string.Join(", ", service.Charges) + "]");

Console.WriteLine("Vende të lira " + course.Seats);
