csharp
public class Reservation
{
    public string StudentName { get; set; }
    public string CourseTitle { get; set; }
    public int Total { get; set; }

    public Reservation(string studentName, string courseTitle, int total)
    {
        StudentName = studentName;
        CourseTitle = courseTitle;
        Total = total;
    }
}