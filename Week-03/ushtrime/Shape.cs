public abstract class Shape
{
    protected string color;

    public Shape(string color)
    {
        this.color = color;
    }

    public string GetColor()
    {
        return color;
    }

    // Cdo forme e ka formulen e vet.
    public abstract double CalculateArea();

    public abstract double CalculatePerimeter();
}
