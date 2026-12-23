using System;

public sealed class CurriculumCourse
{
    internal CurriculumCourse(
        Curriculum curriculum, Course course, int recommendedYear, int recommendedTerm)
    {
        if (curriculum == null)
            throw new ArgumentNullException("curriculum");
        if (course == null)
            throw new ArgumentNullException("course");
        if (recommendedYear < 1 || recommendedYear > curriculum.DurationYears)
            throw new ArgumentOutOfRangeException("recommendedYear");
        if (recommendedTerm != 1 && recommendedTerm != 2)
            throw new ArgumentOutOfRangeException("recommendedTerm");

        Course = course;
        RecommendedYear = recommendedYear;
        RecommendedTerm = recommendedTerm;
    }

    public Course Course { get; private set; }
    public int RecommendedYear { get; private set; }
    public int RecommendedTerm { get; private set; }
}
