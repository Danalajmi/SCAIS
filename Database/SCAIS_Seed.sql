/*
 SCAIS development seed data (SQL Server 2012+ / LocalDB).
 Run ONCE on the EMPTY SCAIS database after creating the schema.
 No USE statement: select the correct SCAIS.mdf connection first.
 No schema changes, deletes, or identity resets are performed.

 Conventions:
   CoursePlan.Status: Draft, Submitted, Approved, NeedsRevision
   Enrollment.Status: Pending, InProgress, Completed
   Passing result: Completed AND FinalMark >= 60
   CourseRequirement.RequirementType: Prerequisite, Corequisite
   Course.CourseCategory: Core, Specialized, Elective

 All users are fictional development records. PasswordHash contains a
 deliberately invalid placeholder. Configure proper hashes through the
 team's authentication implementation before attempting to sign in.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Protect existing data. Use a fresh local development database
    -- if the current database already contains any records.
    IF EXISTS (SELECT 1 FROM [dbo].[User])
        OR EXISTS (SELECT 1 FROM [dbo].[Administrator])
        OR EXISTS (SELECT 1 FROM [dbo].[Adviser])
        OR EXISTS (SELECT 1 FROM [dbo].[Student])
        OR EXISTS (SELECT 1 FROM [dbo].[Specialization])
        OR EXISTS (SELECT 1 FROM [dbo].[Semester])
        OR EXISTS (SELECT 1 FROM [dbo].[Course])
        OR EXISTS (SELECT 1 FROM [dbo].[CourseRequirement])
        OR EXISTS (SELECT 1 FROM [dbo].[Curriculum])
        OR EXISTS (SELECT 1 FROM [dbo].[CurriculumCourse])
        OR EXISTS (SELECT 1 FROM [dbo].[SpecializationCourse])
        OR EXISTS (SELECT 1 FROM [dbo].[CourseOffering])
        OR EXISTS (SELECT 1 FROM [dbo].[Enrollment])
        OR EXISTS (SELECT 1 FROM [dbo].[CoursePlan])
        OR EXISTS (SELECT 1 FROM [dbo].[CoursePlanCourseOffering])
        OR EXISTS (SELECT 1 FROM [dbo].[Report])
        OR EXISTS (SELECT 1 FROM [dbo].[CourseAdvisingReport])
        OR EXISTS (SELECT 1 FROM [dbo].[AdvisingReportCourse])
        OR EXISTS (SELECT 1 FROM [dbo].[ProgressReport])
        OR EXISTS (SELECT 1 FROM [dbo].[ProgressReportCourse])
    BEGIN
        THROW 50001, 'Seed stopped: database already contains records. Nothing was changed.', 1;
    END;

    -- 1. User: IDs also serve as IDs in each role subtype.
    INSERT INTO [dbo].[User] (UserID, FullName, Email, PasswordHash, IsActive)
    VALUES
        (1, 'Dr. Samira Ali', 'samira.ali@example.test', 'SEED_ONLY_NOT_A_LOGIN_HASH', 1),
        (2, 'Dr. Khalid Noor', 'khalid.noor@example.test', 'SEED_ONLY_NOT_A_LOGIN_HASH', 1),
        (3, 'System Administrator', 'admin@example.test', 'SEED_ONLY_NOT_A_LOGIN_HASH', 1),
        (24017, 'Maya Hassan', 'maya.hassan@example.test', 'SEED_ONLY_NOT_A_LOGIN_HASH', 1),
        (24042, 'Sara Khalid', 'sara.khalid@example.test', 'SEED_ONLY_NOT_A_LOGIN_HASH', 1),
        (24031, 'Omar Ali', 'omar.ali@example.test', 'SEED_ONLY_NOT_A_LOGIN_HASH', 1),
        (24056, 'Layla Ahmed', 'layla.ahmed@example.test', 'SEED_ONLY_NOT_A_LOGIN_HASH', 1),
        (24067, 'Hassan Adel', 'hassan.adel@example.test', 'SEED_ONLY_NOT_A_LOGIN_HASH', 1),
        (24078, 'Noor Salem', 'noor.salem@example.test', 'SEED_ONLY_NOT_A_LOGIN_HASH', 1);

    -- 2. Administrator
    INSERT INTO [dbo].[Administrator] (AdministratorID)
    VALUES (3);

    -- 3. Adviser: adviser ID 1 matches the existing dashboard test ID.
    INSERT INTO [dbo].[Adviser] (AdviserID)
    VALUES (1), (2);

    -- 4. Specialization
    INSERT INTO [dbo].[Specialization] (SpecializationID, Name, Description)
    VALUES
        (1, 'Programming', 'Software development and application design'),
        (2, 'Networking', 'Computer networks and network infrastructure'),
        (3, 'Cybersecurity', 'Security principles and secure systems'),
        (4, 'Database', 'Database design and administration');

    -- 5. Student
    -- Adviser 1: Maya (submitted), Sara (approved), Omar (approved),
    -- Layla (no plan). Adviser 2 provides isolation test cases.
    INSERT INTO [dbo].[Student] (StudentID, AdviserID, SpecializationID)
    VALUES
        (24017, 1, 1),
        (24042, 1, 2),
        (24031, 1, 3),
        (24056, 1, 4),
        (24067, 2, 1),
        (24078, 2, 4);

    -- 6. Semester: current planning semester is ID 1.
    INSERT INTO [dbo].[Semester] (SemesterID, Name, AcademicYear, StartDate, EndDate)
    VALUES
        (1, 'Semester 2', '2026/27', '20270110', '20270520'),
        (2, 'Semester 1', '2026/27', '20260906', '20261217'),
        (3, 'Semester 2', '2025/26', '20260111', '20260521');

    -- 7. Course
    INSERT INTO [dbo].[Course]
        (CourseID, CourseCode, Title, CreditHours, Description, CourseCategory)
    VALUES
        (1, 'IT6001', 'Programming I', 3, 'Programming fundamentals', 'Core'),
        (2, 'IT6002', 'Programming II', 3, 'Intermediate programming', 'Core'),
        (3, 'IT6003', 'Database 1', 3, 'Relational database fundamentals', 'Core'),
        (4, 'IT6004', 'Networking Fundamentals', 3, 'Network concepts and protocols', 'Core'),
        (5, 'IT6005', 'Academic Communication', 3, 'Academic communication skills', 'Core'),
        (6, 'IT7006', 'Object Oriented Design', 3, 'Object oriented design and modeling', 'Specialized'),
        (7, 'IT7008', 'Software Testing', 3, 'Software testing practices', 'Specialized'),
        (8, 'IT7010', 'Database 2', 3, 'Advanced relational database development', 'Specialized'),
        (9, 'IT7011', 'Web Application Development', 3, 'Web application design and implementation', 'Specialized'),
        (10, 'IT7012', 'Web Application Lab', 3, 'Practical web development laboratory', 'Elective'),
        (11, 'IT7013', 'Database Administration', 3, 'Database server administration', 'Specialized'),
        (12, 'IT7201', 'Routing and Switching', 3, 'Network routing and switching', 'Specialized'),
        (13, 'IT7202', 'Network Security', 3, 'Network protection and monitoring', 'Specialized'),
        (14, 'IT7301', 'Cybersecurity Fundamentals', 3, 'Security concepts and principles', 'Specialized'),
        (15, 'IT7302', 'Secure Application Design', 3, 'Secure software design', 'Specialized'),
        (16, 'IT7401', 'IT Project Management', 3, 'Project planning and delivery', 'Elective');

    -- 8. CourseRequirement: RequirementID is an IDENTITY column.
    -- CourseID is the target; RelatedCourseID is the prerequisite/corequisite.
    INSERT INTO [dbo].[CourseRequirement] (CourseID, RelatedCourseID, RequirementType)
    VALUES
        (2, 1, 'Prerequisite'),
        (6, 2, 'Prerequisite'),
        (7, 2, 'Prerequisite'),
        (8, 3, 'Prerequisite'),
        (9, 2, 'Prerequisite'),
        (9, 10, 'Corequisite'),
        (10, 9, 'Corequisite'),
        (11, 8, 'Prerequisite'),
        (12, 4, 'Prerequisite'),
        (13, 4, 'Prerequisite'),
        (15, 14, 'Prerequisite');

    -- 9. Curriculum
    -- Fictional development durations, not the official BIT curriculum.
    INSERT INTO [dbo].[Curriculum] (CurriculumID, SpecializationID, DurationYears)
    VALUES (1, 1, 2), (2, 2, 2), (3, 3, 2), (4, 4, 2);

    -- 10. CurriculumCourse: shared core and track-specific/elective courses.
    -- Approved development placements; guidance only, not eligibility rules.
    INSERT INTO [dbo].[CurriculumCourse] (CurriculumID, CourseID, RecommendedYear, RecommendedTerm)
    VALUES
        (1, 1, 1, 1), (1, 2, 1, 2), (1, 3, 1, 1), (1, 4, 1, 1), (1, 5, 1, 1),
        (1, 6, 2, 1), (1, 7, 2, 1), (1, 9, 2, 1), (1, 10, 2, 1), (1, 16, 2, 2),
        (2, 1, 1, 1), (2, 2, 1, 2), (2, 3, 1, 1), (2, 4, 1, 1), (2, 5, 1, 1),
        (2, 12, 1, 2), (2, 13, 1, 2), (2, 16, 2, 2),
        (3, 1, 1, 1), (3, 2, 1, 2), (3, 3, 1, 1), (3, 4, 1, 1), (3, 5, 1, 1),
        (3, 14, 1, 1), (3, 15, 1, 2), (3, 16, 2, 2),
        (4, 1, 1, 1), (4, 2, 1, 2), (4, 3, 1, 1), (4, 4, 1, 1), (4, 5, 1, 1),
        (4, 8, 1, 2), (4, 11, 2, 1), (4, 16, 2, 2);

    -- 11. SpecializationCourse: specialization-specific courses.
    INSERT INTO [dbo].[SpecializationCourse] (SpecializationID, CourseID)
    VALUES
        (1, 6), (1, 7), (1, 9), (1, 10),
        (2, 12), (2, 13),
        (3, 14), (3, 15),
        (4, 8), (4, 11);

    -- 12. CourseOffering
    -- 100-series: older semester; 200-series: previous semester;
    -- 300-series: current planning semester.
    INSERT INTO [dbo].[CourseOffering] (CourseOfferingID, CourseID, SemesterID, IsAvailable)
    VALUES
        (101, 1, 3, 1),
        (105, 5, 3, 1),
        (202, 2, 2, 1),
        (203, 3, 2, 1),
        (204, 4, 2, 1),
        (214, 14, 2, 1),
        (303, 3, 1, 1),
        (304, 4, 1, 1),
        (306, 6, 1, 1),
        (307, 7, 1, 1),
        (308, 8, 1, 1),
        (309, 9, 1, 1),
        (310, 10, 1, 1),
        (311, 11, 1, 0),
        (312, 12, 1, 1),
        (313, 13, 1, 1),
        (314, 14, 1, 1),
        (315, 15, 1, 1),
        (316, 16, 1, 1);

    -- 13. Enrollment: EnrollmentID is an IDENTITY column.
    -- Completed includes both passing and failing final marks.
    INSERT INTO [dbo].[Enrollment] (StudentID, CourseOfferingID, Status, FinalMark)
    VALUES
        -- Maya: Programming II passed; Database 1 in progress;
        -- Networking Fundamentals failed. Completed passing credits = 9.
        (24017, 101, 'Completed', 85.00),
        (24017, 105, 'Completed', 91.00),
        (24017, 202, 'Completed', 78.00),
        (24017, 203, 'InProgress', NULL),
        (24017, 204, 'Completed', 45.00),
        -- Sara: networking prerequisite passed.
        (24042, 101, 'Completed', 72.00),
        (24042, 105, 'Completed', 83.00),
        (24042, 202, 'Completed', 66.00),
        (24042, 204, 'Completed', 88.00),
        -- Omar: cybersecurity prerequisite passed.
        (24031, 101, 'Completed', 69.00),
        (24031, 105, 'Completed', 82.00),
        (24031, 202, 'Completed', 60.00),
        (24031, 204, 'Completed', 76.00),
        (24031, 214, 'Completed', 80.00),
        -- Layla: database prerequisite passed; no plan submitted.
        (24056, 101, 'Completed', 80.00),
        (24056, 202, 'Completed', 73.00),
        (24056, 203, 'Completed', 90.00),
        -- Hassan: valid web development and lab pair in submitted plan.
        (24067, 101, 'Completed', 76.00),
        (24067, 202, 'Completed', 81.00),
        -- Noor: draft plan; pending database enrollment.
        (24078, 101, 'Completed', 64.00),
        (24078, 203, 'Pending', NULL);

    -- 14. CoursePlan
    INSERT INTO [dbo].[CoursePlan]
        (CoursePlanID, StudentID, AdviserID, Status, SubmittedDate,
         ReviewedDate, AdviserRemarks, SemesterID)
    VALUES
        (1, 24017, 1, 'Submitted', '20261210', NULL, NULL, 1),
        (2, 24042, 1, 'Approved', '20261211', '20261215',
            'The proposed networking courses meet the requirements.', 1),
        (3, 24031, 1, 'Approved', '20261212', '20261216',
            'Continue with the cybersecurity pathway.', 1),
        (4, 24067, 2, 'Submitted', '20261214', NULL, NULL, 1),
        (5, 24078, 2, 'Draft', NULL, NULL, NULL, 1);

    -- 15. CoursePlanCourseOffering
    INSERT INTO [dbo].[CoursePlanCourseOffering] (CoursePlanID, CourseOfferingID)
    VALUES
        (1, 306), (1, 307), -- Maya: valid OOD and Software Testing
        (2, 312), (2, 313), -- Sara: approved networking courses
        (3, 315), (3, 316), -- Omar: approved cybersecurity and elective
        (4, 309), (4, 310), -- Hassan: valid course + corequisite
        (5, 303);           -- Noor: draft

    -- 16. Report: common report identity.
    INSERT INTO [dbo].[Report] (ReportID, StudentID, AdviserID, GeneratedDate)
    VALUES
        (1, 24017, 1, '20261218'),
        (2, 24042, 1, '20261215'),
        (3, 24031, 1, '20261216');

    -- 17. CourseAdvisingReport
    INSERT INTO [dbo].[CourseAdvisingReport] (ReportID, AdvisingNotes)
    VALUES
        (2, 'Approved routing and switching and network security.'),
        (3, 'Approved secure application design and project management.');

    -- 18. AdvisingReportCourse
    INSERT INTO [dbo].[AdvisingReportCourse]
        (ReportID, CourseID, IsEligible, IsRecommended)
    VALUES
        (2, 12, 1, 1),
        (2, 13, 1, 1),
        (3, 15, 1, 1),
        (3, 16, 1, 1);

    -- 19. ProgressReport: ProgressSummary is left NULL because the
    -- DDL only specifies int, not whether it represents credits or percent.
    INSERT INTO [dbo].[ProgressReport] (ReportID, ProgressSummary)
    VALUES (1, NULL);

    -- 20. ProgressReportCourse: descriptive progress statuses.
    INSERT INTO [dbo].[ProgressReportCourse] (ReportID, CourseID, ProgressStatus)
    VALUES
        (1, 1, 'Passed'),
        (1, 2, 'Passed'),
        (1, 3, 'InProgress'),
        (1, 4, 'Failed'),
        (1, 5, 'Passed');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;

PRINT 'SCAIS development seed completed successfully.';

-- Verification: expected AdviserID 1, SemesterID 1 counts: 4 / 2 / 1 / 1.
SELECT
    (SELECT COUNT(*) FROM [dbo].[Student] WHERE AdviserID = 1) AS AssignedAdvisees,
    (SELECT COUNT(*) FROM [dbo].[CoursePlan]
     WHERE AdviserID = 1 AND SemesterID = 1 AND Status = 'Approved') AS ApprovedPlans,
    (SELECT COUNT(*) FROM [dbo].[Student] s
     WHERE s.AdviserID = 1
       AND NOT EXISTS (
           SELECT 1 FROM [dbo].[CoursePlan] cp
           WHERE cp.StudentID = s.StudentID AND cp.SemesterID = 1
             AND cp.Status IN ('Submitted', 'Approved', 'NeedsRevision')
       )) AS NotSubmitted,
    (SELECT COUNT(*) FROM [dbo].[CoursePlan]
     WHERE AdviserID = 1 AND SemesterID = 1 AND Status = 'Submitted') AS AwaitingReview;

-- Expected Maya completed credits = 9 (failed and in-progress excluded).
SELECT SUM(c.CreditHours) AS MayaCompletedCredits
FROM [dbo].[Course] c
WHERE EXISTS (
    SELECT 1 FROM [dbo].[Enrollment] e
    INNER JOIN [dbo].[CourseOffering] co ON co.CourseOfferingID = e.CourseOfferingID
    WHERE e.StudentID = 24017 AND co.CourseID = c.CourseID
      AND e.Status = 'Completed' AND e.FinalMark >= 60
);


