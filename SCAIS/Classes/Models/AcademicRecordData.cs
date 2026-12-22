using System;
using System.Collections.Generic;

// Everything the "My progress" screen and the Student Dashboard need for one student:
// the course lines and the state of the student's latest course plan.
// The credit totals are simple sums over the course lines.
public class AcademicRecordData
{
    public List<Enrollment> Enrollments { get; } = new List<Enrollment>();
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

    // Credits of the courses the student has passed.
    public int CompletedCredits
    {
        get { return SumCredits(r => r.Status == AcademicRecordRow.Completed); }
    }

    // Credits of the courses the student is taking now.
    public int InProgressCredits
    {
        get { return SumCredits(r => r.Status == AcademicRecordRow.InProgress); }
    }

    // Credits of the courses in the latest course plan.
    public int PlannedCredits
    {
        get { return SumCredits(r => r.IsPlanned); }
    }

    // Credits of the whole curriculum. A failed course is listed again as a
    // pending retake, so the failed line is not counted twice.
    public int RequiredCredits
    {
        get { return SumCredits(r => r.Status != AcademicRecordRow.Failed); }
    }

    // Share of the required credits that are completed (0 to 100).
    public int CompletionPercent
    {
        get
        {
            int required = RequiredCredits;
            if (required <= 0)
            {
                return 0;
            }
            return (int)Math.Round(100.0 * CompletedCredits / required);
        }
    }

    // The first course the student is taking now (null when there is none).
    public AcademicRecordRow CurrentCourse
    {
        get
        {
            foreach (AcademicRecordRow row in rows)
            {
                if (row.Status == AcademicRecordRow.InProgress)
                {
                    return row;
                }
            }
            return null;
        }
    }

    // The courses of the latest course plan.
    public List<AcademicRecordRow> PlannedCourses
    {
        get
        {
            List<AcademicRecordRow> planned = new List<AcademicRecordRow>();
            foreach (AcademicRecordRow row in rows)
            {
                if (row.IsPlanned)
                {
                    planned.Add(row);
                }
            }
            return planned;
        }
    }

    // Short text for the plan state, for chips and labels.
    public string PlanStateLabel
    {
        get
        {
            if (!HasPlan)
            {
                return "No plan yet";
            }
            switch (PlanStatus)
            {
                case PlanStatus.Draft:
                    return "Draft";
                case PlanStatus.Submitted:
                    return "In review";
                case PlanStatus.Approved:
                    return "Approved";
                case PlanStatus.NeedsRevision:
                    return "Needs revision";
                default:
                    return PlanStatus.ToString();
            }
        }
    }

    private int SumCredits(Func<AcademicRecordRow, bool> include)
    {
        int total = 0;
        foreach (AcademicRecordRow row in rows)
        {
            if (include(row))
            {
                total += row.Credits;
            }
        }
        return total;
    }
}
