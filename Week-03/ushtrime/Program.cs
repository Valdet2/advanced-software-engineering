using System;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        
        Shape[] shapes =
        {
            new Rectangle("e kuqe", 5, 4),
            new Square("e kalter", 4),
            new Circle("e gjelber", 3)
        };

        foreach (Shape s in shapes)
        {
            Console.WriteLine(
                string.Format(
                    CultureInfo.InvariantCulture,
                    "{0,-10} {1,-10} siperfaqja {2,8:F2}  perimetri {3,8:F2}",
                    s.GetType().Name,
                    s.GetColor(),
                    s.CalculateArea(),
                    s.CalculatePerimeter()
                )
            );
        }
    }
}
