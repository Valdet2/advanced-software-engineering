public class ReservationService
{
    private readonly Course course;
    private readonly SeatAvailabilityService seatService;
    private readonly PriceCalculator priceCalculator;
    private readonly PaymentService paymentService;
    private readonly ReservationRepository reservationRepository;
    private readonly Sms sms;

    public ReservationService(
        Course course,
        SeatAvailabilityService seatService,
        PriceCalculator priceCalculator,
        PaymentService paymentService,
        ReservationRepository reservationRepository,
        Sms sms)
    {
        this.course = course;
        this.seatService = seatService;
        this.priceCalculator = priceCalculator;
        this.paymentService = paymentService;
        this.reservationRepository = reservationRepository;
        this.sms = sms;
    }

    public string Reserve(Student student)
    {
        if (!seatService.HasAvailableSeats(course))
            return "FULL";

        int total = priceCalculator.CalculatePrice(student, course);

        paymentService.AddPayment(total);
        seatService.ReserveSeat(course);

        var reservation = new Reservation(
            student.Name,
            course.Title,
            total
        );

        reservationRepository.AddReservation(reservation);

        sms.SendConfirmation(student, course, total);

        return "CONFIRMED";
    }
}