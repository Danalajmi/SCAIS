/// <summary>Read model for the administrator's selected planning semester.</summary>
public class AdminDashboardData
{
    public int SemesterId { get; set; }
    public string SemesterName { get; set; }
    public string AcademicYear { get; set; }
    public int PublishedOfferings { get; set; }
    public int UnavailableOfferings { get; set; }
    public int SpecializationCount { get; set; }
    public int? UnavailableOfferingId { get; set; }
    public string UnavailableCourse { get; set; }
    public string UnavailableDetails { get; set; }
}
