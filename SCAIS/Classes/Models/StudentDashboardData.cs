using System;

// Plain data holder: what the Student Dashboard needs to show.
// It has no logic and no database code.
public class StudentDashboardData
{
    public int StudentId { get; set; }
    public string FullName { get; set; }
    public string SpecializationName { get; set; }

    // Null when the student has no adviser assigned yet.
    public string AdviserName { get; set; }
    public string AdviserEmail { get; set; }

    // Example: "Semester 2 · 2026/27". Empty when no semester is found.
    public string SemesterLabel { get; set; }

    // Courses of the student's specialization curriculum.
    public int CompletedCourses { get; set; }
    public int InProgressCourses { get; set; }
    public int PendingCourses { get; set; }
}