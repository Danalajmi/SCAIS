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

/// <summary>A curriculum entry belongs to a track, not to the global course category.</summary>
public sealed class AdminCurriculumEntry
{
    public int SpecializationId { get; set; }
    public int CourseId { get; set; }
    public string CourseDisplay { get; set; }
    public int CreditHours { get; set; }
    public CourseCategory Category { get; set; }
    public int? RecommendedTerm { get; set; }
    public int? PrecedingCourseId { get; set; }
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
    public bool Published { get; set; }
}

/// <summary>A curriculum snapshot, including explicitly saved study years.</summary>
public sealed class AdminCurriculumPlan
{
    public const int SemestersPerYear = 2;
    // The existing RecommendedTerm constraint supports eight study semesters.
    public const int MaxYears = 4;

    public int SpecializationId { get; set; }
    public string SpecializationName { get; set; }
    public int PlannedYears { get; set; }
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
