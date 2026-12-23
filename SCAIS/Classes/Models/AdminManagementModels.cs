using System.Collections.Generic;

/// <summary>Course plus its related records, loaded as one editing unit.</summary>
public sealed class AdminCourseDetails
{
    public Course Course { get; set; }
    public List<int> PrerequisiteIds { get; private set; }
    public List<int> CorequisiteIds { get; private set; }
    public List<int> SpecializationIds { get; private set; }

    public AdminCourseDetails()
    {
        PrerequisiteIds = new List<int>();
        CorequisiteIds = new List<int>();
        SpecializationIds = new List<int>();
    }
}

/// <summary>Course offering plus its semester's display information.</summary>
public sealed class AdminOfferingDetails
{
    public CourseOffering Offering { get; set; }
    public string AcademicYear { get; set; }
    public string SemesterName { get; set; }
    public string CourseDisplay { get; set; }
}

/// <summary>A course placement within a specialization; category and credits come from the catalog.</summary>
public sealed class AdminCurriculumEntry
{
    public int SpecializationId { get; set; }
    public int CourseId { get; set; }
    public string CourseDisplay { get; set; }
    public int CreditHours { get; set; }
    public CourseCategory Category { get; set; }
    public int? RecommendedTerm { get; set; }
    public int? RecommendedYear { get; set; }
    // The selected calendar year is only a validation context for a pending placement.
    // It is not a curriculum column and does not change the recommended study year.
    public string OfferingAcademicYear { get; set; }
    // The ordinal is a presentation-only convenience, never stored in SQL.
    public int? StudyOrder
    {
        get { return RecommendedYear.HasValue && RecommendedTerm.HasValue
            ? (int?)checked((RecommendedYear.Value - 1) * 2 + RecommendedTerm.Value) : null; }
        set
        {
            if (value.HasValue && value.Value < 1) throw new System.ArgumentOutOfRangeException("value");
            RecommendedYear = value.HasValue ? (int?)((value.Value - 1) / 2 + 1) : null;
            RecommendedTerm = value.HasValue ? (int?)((value.Value - 1) % 2 + 1) : null;
        }
    }
    public string DependencyText { get; set; }
    public List<int> PrerequisiteIds { get; private set; }

    public AdminCurriculumEntry()
    {
        PrerequisiteIds = new List<int>();
    }
}

/// <summary>Catalog data used when adding an existing course to a curriculum.</summary>
public sealed class AdminCurriculumCourseOption
{
    public int CourseId { get; set; }
    public string Display { get; set; }
    public CourseCategory Category { get; set; }
    public int CreditHours { get; set; }
    public bool RelevantToTrack { get; set; }
    public override string ToString() { return Display; }
}

/// <summary>Calendar availability is independent of the recommended study semester.</summary>
public sealed class AdminCurriculumOffering
{
    public int CourseId { get; set; }
    public string AcademicYear { get; set; }
    public string SemesterName { get; set; }
    public bool IsAvailable { get; set; }
}

/// <summary>A curriculum snapshot, including explicitly saved study years.</summary>
public sealed class AdminCurriculumPlan
{
    public const int SemestersPerYear = 2;
    // Prevent integer overflow in the presentation-only semester ordinal.
    public const int MaxYears = int.MaxValue / SemestersPerYear;

    public int SpecializationId { get; set; }
    public string SpecializationName { get; set; }
    public int DurationYears { get; set; }
    public bool SchedulingSupported { get; set; }
    public List<AdminCurriculumEntry> Entries { get; set; }
    public List<AdminCurriculumCourseOption> Catalog { get; set; }
    public List<string> AcademicYears { get; set; }
    public List<AdminCurriculumOffering> Offerings { get; set; }

    public static string StudySemesterLabel(int? term)
    {
        if (!term.HasValue) return "Unassigned";
        int year = (term.Value - 1) / SemestersPerYear + 1;
        int semester = (term.Value - 1) % SemestersPerYear + 1;
        return "Year " + year + " · Semester " + semester;
    }
}

/// <summary>Preview of administrator-owned cleanup and academic records that prevent deletion.</summary>
public sealed class AdminDeletionImpact
{
    internal AdminDeletionImpact(int id, string title)
    {
        RecordId = id;
        Title = title;
        Cleanup = new List<string>();
        Blockers = new List<string>();
        Notes = new List<string>();
    }

    public int RecordId { get; private set; }
    public string Title { get; private set; }
    public List<string> Cleanup { get; private set; }
    public List<string> Blockers { get; private set; }
    public List<string> Notes { get; private set; }
    public bool CanDelete { get { return Blockers.Count == 0; } }

    internal void AddCount(List<string> target, string label, int count)
    {
        if (count > 0) target.Add(label + ": " + count);
    }
}
