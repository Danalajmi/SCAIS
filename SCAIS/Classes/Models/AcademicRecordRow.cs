using System;

// One line of the "My progress" table: one course of the student.
// A plain data holder: the form only shows these values.
public class AcademicRecordRow
{
    // Status texts (the form colors the chip from the first words).
    public const string Completed = "Completed";
    public const string InProgress = "In progress";
    public const string Failed = "Failed";
    public const string Pending = "Pending";

    public string CourseCode { get; set; }
    public string Title { get; set; }
    public int Credits { get; set; }
    public string Term { get; set; }
    public string Status { get; set; }
    public decimal? FinalMark { get; set; }

    // True for a course that sits in the student's course plan
    // (the status text is "Pending \u00B7 <plan state>").
    public bool IsPlanned
    {
        get
        {
            return Status != null && Status.StartsWith(
                Pending + " \u00B7", StringComparison.Ordinal);
        }
    }

    // Shown in the COURSE column, for example "IT6002 · Programming II".
    public string CourseName
    {
        get { return CourseCode + " \u00B7 " + Title; }
    }
}
