
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class Testime
{
    [TestMethod]
    public void TestRectangle()
    {
        Rectangle r = new Rectangle("Red", 5, 4);

        Assert.AreEqual(20.0, r.CalculateArea(), 0.001);
        Assert.AreEqual(18.0, r.CalculatePerimeter(), 0.001);
        Assert.AreEqual("Red", r.GetColor());
    }

    [TestMethod]
    public void TestSquare()
    {
        Square s = new Square("Blue", 4);

        Assert.AreEqual(16.0, s.CalculateArea(), 0.001);
        Assert.AreEqual(16.0, s.CalculatePerimeter(), 0.001);
        Assert.AreEqual("Blue", s.GetColor());
    }

    [TestMethod]
    public void TestCircle()
    {
        Circle c = new Circle("Green", 3);

        Assert.AreEqual(Math.PI * 9, c.CalculateArea(), 0.001);
        Assert.AreEqual(2 * Math.PI * 3, c.CalculatePerimeter(), 0.001);
        Assert.AreEqual("Green", c.GetColor());
    }
}
