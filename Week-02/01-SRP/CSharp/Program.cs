public class Program
{
    public static void Main()
    {
        Course course = new Course(
            "C# Programming",
            10000,
            5
        );

        Student student = new Student(
            "Ardi",
            "STUDENT"
        );

        SeatAvailabilityService seatService =
            new SeatAvailabilityService();

        PriceCalculator priceCalculator =
            new PriceCalculator();

        PaymentService paymentService =
            new PaymentService();

        ReservationRepository reservationRepository =
            new ReservationRepository();

        NotificationService notificationService =
            new NotificationService();

        ReservationService reservationService =
            new ReservationService(
                course,
                seatService,
                priceCalculator,
                paymentService,
                reservationRepository,
                notificationService
            );

        string result = reservationService.Reserve(student);

        Console.WriteLine(result);

        Console.WriteLine("\n--- PAYMENTS ---");

        foreach (int charge in paymentService.Charges)
        {
            Console.WriteLine(charge);
        }

        Console.WriteLine("\n--- RESERVATIONS ---");

        foreach (Reservation reservation in reservationRepository.Rows)
        {
            Console.WriteLine(
                $"{reservation.StudentName} - " +
                $"{reservation.CourseTitle} - " +
                $"{reservation.Total}"
            );
        }

        Console.WriteLine("\n--- MESSAGES ---");

        foreach (string message in notificationService.Messages)
        {
            Console.WriteLine(message);
        }

        Console.WriteLine($"\nSeats remaining: {course.Seats}");
    }
}