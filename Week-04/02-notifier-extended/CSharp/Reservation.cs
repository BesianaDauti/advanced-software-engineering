public sealed class Reservation
{
    public string Student { get; }
    public string Course { get; }
    public string Email { get; }
    public string Phone { get; }
    public bool Mail { get; }
    public bool Sms { get; }
    public bool Priority { get; }

    private Reservation(string student, string course, string email,
        string phone, bool mail, bool sms, bool priority)
    {
        Student = student?.Trim();
        Course = course?.Trim();
        Email = email;
        Phone = phone;
        Mail = mail;
        Sms = sms;
        Priority = priority;
    }

    public sealed class Builder
    {
        private readonly string student, course;
        private string email, phone;
        private bool mail, sms, priority;

        public Builder(string student, string course)
        {
            this.student = student;
            this.course = course;
        }

        public Builder Email(string v) { email = v; return this; }
        public Builder Phone(string v) { phone = v; return this; }
        public Builder EmailEnabled(bool v) { mail = v; return this; }
        public Builder SmsEnabled(bool v) { sms = v; return this; }
        public Builder Priority(bool v) { priority = v; return this; }

        public Reservation Build()
        {
            // TODO 1: kontrollo fushat dhe kanalet. Përdor ArgumentException.
            if (string.IsNullOrWhiteSpace(student) || string.IsNullOrWhiteSpace(course))
                throw new ArgumentException("Studenti dhe kursi jane te detyrueshm.");

            if (!mail && !sms)
                throw new ArgumentException("Duhet te aktivizohet se paku një kanal.");

            if (mail && string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Emaili kerkon adrese.");

            if (sms && string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("SMS kerkon numer telefoni.");

            return new Reservation(student, course, email, phone, mail, sms, priority);
        }

    }
}
