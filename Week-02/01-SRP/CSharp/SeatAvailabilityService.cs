public class SeatAvailabilityService
{
    public bool HasAvailableSeats(Course course)
    {
        return course.Seats > 0;
    }

    public void ReserveSeat(Course course)
    {
        course.Seats--;
    }
}