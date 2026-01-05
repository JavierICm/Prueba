namespace EnrollmentSystem.Domain.Entities
{
    public enum EnrollmentStatus { Pending, Confirmed, Rejected }
    public class Enrollment
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int StudentId { get; set; }
        public EnrollmentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
