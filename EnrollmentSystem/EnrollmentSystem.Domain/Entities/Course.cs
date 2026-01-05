using System.ComponentModel.DataAnnotations;

namespace EnrollmentSystem.Domain.Entities
{
    public class Course
    {
        public int Id { get; set; }
        public required string CourseName { get; set; }
        public int TotalSlots { get; set; }
        public int AvailableSlots { get; set; }
    }
}
