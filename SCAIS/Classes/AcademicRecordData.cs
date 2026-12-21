using System.Collections.Generic;

// Everything the "My progress" screen needs for one student:
// the course lines and the state of the student's latest course plan.
public class AcademicRecordData
{
    private readonly List<AcademicRecordRow> rows = new List<AcademicRecordRow>();

    public List<AcademicRecordRow> Rows
    {
        get { return rows; }
    }

    // False when the student has no course plan yet.
    public bool HasPlan { get; set; }
    public PlanStatus PlanStatus { get; set; }
    public string AdviserName { get; set; }
    public string AdviserRemarks { get; set; }
}
