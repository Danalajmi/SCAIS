using System;

// One line of the student's academic record (one course enrollment).
// A plain data holder: the form only shows these values.
public class AcademicRecordRow
{
    public string CourseCode { get; set; }
    public string Title { get; set; }
    public int Credits { get; set; }
    public string Term { get; set; }
    public string Status { get; set; }
    public decimal? FinalMark { get; set; }
    public string Result { get; set; }
}
