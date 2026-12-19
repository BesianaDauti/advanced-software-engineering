public class Circle : Shape
{
    public double radius;

    public Circle(string color, double radius)
    {
        super(color);
        this.radius = radius;
    }

    public double calculateArea()
    {
        return 3.14 * Math.Pow(radius, 2);
    }
    public double calculatePerimeter()
    {
        return 2 * 3.14 * radius;
    }
}