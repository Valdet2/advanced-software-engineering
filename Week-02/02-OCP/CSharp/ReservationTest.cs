public static class ReservationTest
{
    static void Check(bool ok, string field)
    {
        if (!ok)
        {
            throw new Exception(field);
        }
    }

    public static void Run()
    {
        TestLastSeat();
        TestStaffReservation();

        Console.WriteLine("All reservation tests passed.");
    }

    private static void TestLastSeat()
    {
        var course = new Course("Java Advanced", 10000, 1);

        var service = new ReservationService(
            course,
            PricingTest.CreatePricingService());

        Check(
            service.Reserve(new Student("Ana", "STUDENT"))
                == "CONFIRMED",
            "Ana");

        Check(course.Seats == 0, "Kapaciteti");

        Check(
            service.Reserve(new Student("Ben", "STANDARD"))
                == "FULL",
            "Ben");

        Check(
            course.Seats == 0 && service.Rows.Count == 1,
            "Rezervimet");

        var reservation = service.Rows[0];

        Check(
            reservation.Student == "Ana" &&
            reservation.Course == course.Title &&
            reservation.Cents == 9000,
            "Rezervimi");

        Check(
            service.Charges.SequenceEqual(new[] { 9000 }),
            "Pagesat");

        Check(
            service.Messages.SequenceEqual(
                new[]
                {
                    "Ana, Java Advanced u konfirmua për 90,00 €"
                }),
            "Mesazhi");

        Console.WriteLine("Last seat test passed.");
    }

    private static void TestStaffReservation()
    {
        var course = new Course("Java Advanced", 12345, 1);

        var service = new ReservationService(
            course,
            PricingTest.CreatePricingService());

        Check(
            service.Reserve(new Student("Ema", "STAFF"))
                == "CONFIRMED",
            "STAFF reservation");

        Check(course.Seats == 0, "STAFF capacity");

        Check(
            service.Rows.Count == 1 &&
            service.Rows[0].Cents == 9258,
            "STAFF reservation price");

        Check(
            service.Charges.SequenceEqual(new[] { 9258 }),
            "STAFF payment");

        Check(
            service.Messages.SequenceEqual(
                new[]
                {
                    "Ema, Java Advanced u konfirmua për 92,58 €"
                }),
            "STAFF message");

        Console.WriteLine("STAFF reservation test passed.");
    }
}
