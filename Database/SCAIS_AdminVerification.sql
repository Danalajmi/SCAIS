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

-- All three placement columns must be present and non-nullable.
SELECT OBJECT_NAME(object_id) AS TableName, name AS ColumnName, is_nullable
FROM sys.columns
WHERE (object_id=OBJECT_ID('dbo.Curriculum') AND name='DurationYears')
   OR (object_id=OBJECT_ID('dbo.CurriculumCourse') AND name IN ('RecommendedYear','RecommendedTerm'));

IF COL_LENGTH('dbo.Curriculum','DurationYears') IS NOT NULL
 AND COL_LENGTH('dbo.CurriculumCourse','RecommendedYear') IS NOT NULL
 AND COL_LENGTH('dbo.CurriculumCourse','RecommendedTerm') IS NOT NULL
BEGIN
    EXEC sys.sp_executesql N'
        SELECT cu.SpecializationID,cu.DurationYears,cc.CourseID,c.CourseCode,
               cc.RecommendedYear,cc.RecommendedTerm,c.CreditHours
        FROM dbo.Curriculum cu LEFT JOIN dbo.CurriculumCourse cc ON cc.CurriculumID=cu.CurriculumID
        LEFT JOIN dbo.Course c ON c.CourseID=cc.CourseID
        ORDER BY cu.SpecializationID,cc.RecommendedYear,cc.RecommendedTerm,c.CourseCode;

        -- Invalid placements should be empty; prerequisite conflicts are reported for review.
        SELECT cu.SpecializationID,cc.CourseID,cc.RecommendedYear,cc.RecommendedTerm
        FROM dbo.CurriculumCourse cc JOIN dbo.Curriculum cu ON cu.CurriculumID=cc.CurriculumID
        WHERE cc.RecommendedYear NOT BETWEEN 1 AND cu.DurationYears OR cc.RecommendedTerm NOT IN (1,2);

        SELECT cu.SpecializationID, dependent.CourseID, prior.CourseID AS PrerequisiteCourseID
        FROM dbo.CurriculumCourse dependent
        JOIN dbo.Curriculum cu ON cu.CurriculumID=dependent.CurriculumID
        JOIN dbo.CourseRequirement r ON r.CourseID=dependent.CourseID AND r.RequirementType=''Prerequisite''
        JOIN dbo.CurriculumCourse prior ON prior.CurriculumID=dependent.CurriculumID AND prior.CourseID=r.RelatedCourseID
        WHERE prior.RecommendedYear>dependent.RecommendedYear OR
              (prior.RecommendedYear=dependent.RecommendedYear AND prior.RecommendedTerm>=dependent.RecommendedTerm);';
END
