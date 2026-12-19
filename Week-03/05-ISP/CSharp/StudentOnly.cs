namespace IspLab;

public sealed class StudentOnly : IBooking
{
    public string Reserve(Student student) => "TEST";
    // public void AddSeats(int number) => throw new NotSupportedException();
    // public int Count() => throw new NotSupportedException();
}
