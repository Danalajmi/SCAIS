/// <summary>Read model for the administrator's selected planning semester.</summary>
public class AdminDashboardData
{
    public int SemesterId { get; set; }
    public string SemesterName { get; set; }
    public string AcademicYear { get; set; }
    public int OfferedCourseCount { get; set; }
    public int CatalogCourseCount { get; set; }
    public int SpecializationCount { get; set; }
}
