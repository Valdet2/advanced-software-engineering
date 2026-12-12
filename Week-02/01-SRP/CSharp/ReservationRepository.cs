public class ReservationRepository
{
    public List<Reservation> Rows { get; } = new();

    public void AddReservation(Reservation reservation)
    {
        Rows.Add(reservation);
    }
}