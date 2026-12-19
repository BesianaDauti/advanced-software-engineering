public class Rectangle : Shape
{
    public double width;
    public double height;

    public Rectangle(string color, double width, double height)
    {
        super(color);
        this.width = width;
        this.height = height;
    }
    public double calculateArea()
    {
        return width * height;
    }
    public double calculatePerimeter()
    {
        return width + height;
    }
}