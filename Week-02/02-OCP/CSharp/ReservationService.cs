using System.Data;
using System.Data.SqlTypes;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

interface IPolicy
{
    int price(int fee);
}
public class ReservationService
{
    
    private readonly Course course;
    private readonly Pricing pricing;
    private readonly Sms sms;
    private readonly MemoryStorage memoryStorage;

    // public List<int> Charges { get; } = new();
    // public List<Reservation> Rows { get; } = new();
    public List<string> Messages { get; } = new();

    public ReservationService(Course course, Pricing pricing, Sms sms, MemoryStorage memoryStorage)
    {
        this.course = course;
        this.pricing = pricing;
        this.sms = sms;
        this.memoryStorage = memoryStorage;
    }

    public string Reserve(Student student)
    {
        // if (course.Seats <= 0) return "FULL";
        // int total = student.Plan == "STUDENT" ? (int)(fee * 90L / 100) : fee;
        // Charges.Add(total);
        // course.Seats--;
        // Rows.Add(new Reservation(student.Name, course.Title, total));
        // string price = $"{total / 100},{total % 100:D2} €";
        // Messages.Add($"{student.Name}, {course.Title} u konfirmua për {price}");
        // return "CONFIRMED";

        if (course.Seats <= 0) return "FULL";

        int total = pricing.Calculate(course, student);
        course.Seats--;
        storage.Save(student, course, total);
        Messages.Add(sms.Confirmation(student, course, pricing.Format(total)));
        return "CONFIRMED";
    }
}

public class Pricing
{
    public int Calculate(Course course, Student student)
    {
        int fee = course.Fee;
        student.Plan == "STUDENT" ? (int)(fee * 90L / 100) : fee;
    }

    public string Format(int total) => $"{total / 100},{total % 100:D2} €";
    
}

public class Sms
{
    public string Confirmation(Student student, Course course, string price) =>
        $"{student.Name}, {course.Title} u konfirmua për {price}";
}

public class MemoryStorage
{
    public List<Reservation> Rows { get; } = new();

    public void save(Reservation r)
    {
        rows.add(r);
    }

    public int count(){ return rows.size(); }
}