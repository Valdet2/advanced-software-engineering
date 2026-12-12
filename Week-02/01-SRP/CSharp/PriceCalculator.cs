public class PriceCalculator
{
    public int CalculatePrice(Student student, Course course)
    {
        int fee = course.Fee;

        if (student.Plan == "STUDENT")
        {
            return (int)(fee * 90L / 100);
        }

        return fee;
    }
}