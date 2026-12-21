/* Read-only checks for the administrator module. Run against the database used by the application. */
SELECT DB_NAME() AS DatabaseName, physical_name AS DatabaseFile
FROM sys.database_files WHERE type_desc = 'ROWS';

SELECT SemesterID, Name, AcademicYear, StartDate, EndDate
FROM dbo.Semester ORDER BY StartDate;

SELECT s.SemesterID, s.Name, s.AcademicYear,
       SUM(CASE WHEN co.IsAvailable=1 THEN 1 ELSE 0 END) AS Published,
       SUM(CASE WHEN co.CourseOfferingID IS NOT NULL AND ISNULL(co.IsAvailable,0)=0 THEN 1 ELSE 0 END) AS Unpublished
FROM dbo.Semester s LEFT JOIN dbo.CourseOffering co ON co.SemesterID=s.SemesterID
GROUP BY s.SemesterID,s.Name,s.AcademicYear;

SELECT COUNT(*) AS SpecializationCount FROM dbo.Specialization;

-- Both result sets should be empty.
SELECT CourseID, SemesterID, COUNT(*) AS DuplicateCount
FROM dbo.CourseOffering GROUP BY CourseID,SemesterID HAVING COUNT(*)>1;
SELECT CourseID,RelatedCourseID,RequirementType
FROM dbo.CourseRequirement WHERE CourseID=RelatedCourseID;

-- These fields are NULL for old unplanned curriculum rows by design.
SELECT COL_LENGTH('dbo.CurriculumCourse','RecommendedTerm') AS RecommendedTermBytes,
       COL_LENGTH('dbo.CurriculumCourse','PrecedingCourseID') AS PrecedingCourseBytes,
       COL_LENGTH('dbo.CurriculumCourse','RequirementCategory') AS RequirementCategoryBytes,
       COL_LENGTH('dbo.Curriculum','PlannedYearCount') AS PlannedYearCountBytes;
