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
            if (string.IsNullOrWhiteSpace(student))
                {
                    throw new ArgumentException("Student name is required.");
                }

            if (string.IsNullOrWhiteSpace(course))
                {
                    throw new ArgumentException("Course name is required.");
                }

            if (!mail && !sms)
                {
                    throw new ArgumentException(
                    "At least one notification channel must be enabled.");
                }

            if (mail && string.IsNullOrWhiteSpace(email))
                {
                    throw new ArgumentException(
                    "Email address is required when email notifications are enabled.");
                }

            if (sms && string.IsNullOrWhiteSpace(phone))
                {
                    throw new ArgumentException(
                    "Phone number is required when SMS notifications are enabled.");
                }

            return new Reservation(
                student,
                course,
                email?.Trim(),
                phone?.Trim(),
                mail,
                sms,
                priority
            );
        }
    }
}
