namespace DipLab;

public sealed class Seats:ISeats
{
    public bool Available(Course course) => course.Seats > 0;
    public void Take(Course course) => course.Seats--;
}
