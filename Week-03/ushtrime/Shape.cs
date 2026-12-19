public abstract class Shape
{
    public string color;

    public Shape(string color)
    {
        this.color = color;
    }

    public abstract double calculateArea();
    public abstract double calculatePerimeter();
}