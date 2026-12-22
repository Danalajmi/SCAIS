/// <summary>One attempt at an offered course. Unmarked work has no final mark.</summary>
public class Enrollment
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public CourseOffering Offering { get; set; }
    public decimal? FinalMark { get; set; }
    public string Grade { get; set; }
    public EnrollmentStatus Status { get; set; }
    public bool Passed { get { return Status == EnrollmentStatus.Completed && FinalMark >= 60m; } }
}
