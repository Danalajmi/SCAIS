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
