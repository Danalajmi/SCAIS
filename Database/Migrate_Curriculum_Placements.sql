/*
  Apply once to an existing SCAIS database after taking a backup.
  The built-in mappings are approved development guidance, not BIT's official
  curriculum. Only matching seeded IDs, specialization names and course codes
  are mapped automatically. Add mappings below for any other existing rows.
  No existing table, record or relationship is removed.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Curriculum', N'U') IS NULL OR
       OBJECT_ID(N'dbo.CurriculumCourse', N'U') IS NULL
        THROW 50001, 'The SCAIS curriculum tables were not found.', 1;

    IF COL_LENGTH('dbo.Curriculum', 'DurationYears') IS NOT NULL OR
       COL_LENGTH('dbo.CurriculumCourse', 'RecommendedYear') IS NOT NULL OR
       COL_LENGTH('dbo.CurriculumCourse', 'RecommendedTerm') IS NOT NULL
        THROW 50001, 'The curriculum migration was already applied or the schema is partially migrated.', 1;

    -- Prevent concurrent changes between mapping validation and schema updates.
    DECLARE @LockedRows bigint;
    SELECT @LockedRows = COUNT_BIG(*) FROM dbo.Curriculum WITH (TABLOCKX, HOLDLOCK);
    SELECT @LockedRows = COUNT_BIG(*) FROM dbo.CurriculumCourse WITH (TABLOCKX, HOLDLOCK);
    SELECT @LockedRows = COUNT_BIG(*) FROM dbo.Specialization WITH (TABLOCKX, HOLDLOCK);
    SELECT @LockedRows = COUNT_BIG(*) FROM dbo.Course WITH (TABLOCKX, HOLDLOCK);

    CREATE TABLE #Durations (
        CurriculumID int NOT NULL PRIMARY KEY,
        DurationYears int NOT NULL
    );
    CREATE TABLE #Placements (
        CurriculumID int NOT NULL,
        CourseID int NOT NULL,
        RecommendedYear int NOT NULL,
        RecommendedTerm int NOT NULL,
        PRIMARY KEY (CurriculumID, CourseID)
    );
    CREATE TABLE #SeedCurricula (
        CurriculumID int NOT NULL PRIMARY KEY,
        SpecializationID int NOT NULL,
        SpecializationName varchar(160) NOT NULL
    );
    INSERT INTO #SeedCurricula VALUES
        (1, 1, 'Programming'), (2, 2, 'Networking'),
        (3, 3, 'Cybersecurity'), (4, 4, 'Database');

    INSERT INTO #Durations (CurriculumID, DurationYears)
    SELECT c.CurriculumID, 2
    FROM dbo.Curriculum c
    JOIN #SeedCurricula s ON s.CurriculumID = c.CurriculumID
        AND s.SpecializationID = c.SpecializationID
    JOIN dbo.Specialization sp ON sp.SpecializationID = s.SpecializationID
        AND sp.Name = s.SpecializationName;

    CREATE TABLE #SeedPlacements (
        CurriculumID int NOT NULL,
        CourseID int NOT NULL,
        CourseCode varchar(30) NOT NULL,
        RecommendedYear int NOT NULL,
        RecommendedTerm int NOT NULL,
        PRIMARY KEY (CurriculumID, CourseID)
    );
    INSERT INTO #SeedPlacements VALUES
        (1, 1, 'IT6001', 1, 1), (1, 2, 'IT6002', 1, 2), (1, 3, 'IT6003', 1, 1),
        (1, 4, 'IT6004', 1, 1), (1, 5, 'IT6005', 1, 1), (1, 6, 'IT7006', 2, 1),
        (1, 7, 'IT7008', 2, 1), (1, 9, 'IT7011', 2, 1), (1, 10, 'IT7012', 2, 1),
        (1, 16, 'IT7401', 2, 2),
        (2, 1, 'IT6001', 1, 1), (2, 2, 'IT6002', 1, 2), (2, 3, 'IT6003', 1, 1),
        (2, 4, 'IT6004', 1, 1), (2, 5, 'IT6005', 1, 1), (2, 12, 'IT7201', 1, 2),
        (2, 13, 'IT7202', 1, 2), (2, 16, 'IT7401', 2, 2),
        (3, 1, 'IT6001', 1, 1), (3, 2, 'IT6002', 1, 2), (3, 3, 'IT6003', 1, 1),
        (3, 4, 'IT6004', 1, 1), (3, 5, 'IT6005', 1, 1), (3, 14, 'IT7301', 1, 1),
        (3, 15, 'IT7302', 1, 2), (3, 16, 'IT7401', 2, 2),
        (4, 1, 'IT6001', 1, 1), (4, 2, 'IT6002', 1, 2), (4, 3, 'IT6003', 1, 1),
        (4, 4, 'IT6004', 1, 1), (4, 5, 'IT6005', 1, 1), (4, 8, 'IT7010', 1, 2),
        (4, 11, 'IT7013', 2, 1), (4, 16, 'IT7401', 2, 2);

    INSERT INTO #Placements (CurriculumID, CourseID, RecommendedYear, RecommendedTerm)
    SELECT cc.CurriculumID, cc.CourseID, s.RecommendedYear, s.RecommendedTerm
    FROM dbo.CurriculumCourse cc
    JOIN #Durations d ON d.CurriculumID = cc.CurriculumID
    JOIN #SeedPlacements s ON s.CurriculumID = cc.CurriculumID AND s.CourseID = cc.CourseID
    JOIN dbo.Course c ON c.CourseID = s.CourseID AND c.CourseCode = s.CourseCode;

    -- Add explicit mappings here for rows not covered above, for example:
    -- INSERT INTO #Durations VALUES (5, 3);
    -- INSERT INTO #Placements VALUES (5, 17, 1, 1);

    IF EXISTS (SELECT 1 FROM dbo.Curriculum c
               LEFT JOIN #Durations d ON d.CurriculumID = c.CurriculumID
               WHERE d.CurriculumID IS NULL)
        THROW 50001, 'Unmapped curriculum: add its duration to #Durations. No changes were made.', 1;

    IF EXISTS (SELECT 1 FROM dbo.CurriculumCourse cc
               LEFT JOIN #Placements p ON p.CurriculumID = cc.CurriculumID AND p.CourseID = cc.CourseID
               WHERE p.CurriculumID IS NULL)
        THROW 50001, 'Unmapped curriculum course: add its placement to #Placements. No changes were made.', 1;

    IF EXISTS (SELECT 1 FROM #Durations d
               LEFT JOIN dbo.Curriculum c ON c.CurriculumID = d.CurriculumID
               WHERE c.CurriculumID IS NULL OR d.DurationYears <= 0)
        THROW 50001, 'A duration mapping is invalid or references a missing curriculum.', 1;

    IF EXISTS (SELECT 1 FROM #Placements p
               LEFT JOIN dbo.CurriculumCourse cc ON cc.CurriculumID = p.CurriculumID AND cc.CourseID = p.CourseID
               LEFT JOIN #Durations d ON d.CurriculumID = p.CurriculumID
               WHERE cc.CurriculumID IS NULL OR d.CurriculumID IS NULL
                  OR p.RecommendedYear < 1 OR p.RecommendedYear > d.DurationYears
                  OR p.RecommendedTerm NOT IN (1, 2))
        THROW 50001, 'A course placement mapping is invalid or references a missing curriculum course.', 1;

    ALTER TABLE dbo.Curriculum ADD DurationYears int NULL;
    ALTER TABLE dbo.CurriculumCourse ADD RecommendedYear int NULL, RecommendedTerm int NULL;

    -- Dynamic batches compile after the columns have been added.
    EXEC sys.sp_executesql N'
        UPDATE c SET DurationYears = d.DurationYears
        FROM dbo.Curriculum c JOIN #Durations d ON d.CurriculumID = c.CurriculumID;
        UPDATE cc SET RecommendedYear = p.RecommendedYear, RecommendedTerm = p.RecommendedTerm
        FROM dbo.CurriculumCourse cc JOIN #Placements p
            ON p.CurriculumID = cc.CurriculumID AND p.CourseID = cc.CourseID;
        ALTER TABLE dbo.Curriculum ALTER COLUMN DurationYears int NOT NULL;
        ALTER TABLE dbo.CurriculumCourse ALTER COLUMN RecommendedYear int NOT NULL;
        ALTER TABLE dbo.CurriculumCourse ALTER COLUMN RecommendedTerm int NOT NULL;
        ALTER TABLE dbo.Curriculum WITH CHECK ADD CONSTRAINT CK_Curriculum_DurationYears
            CHECK (DurationYears > 0);
        ALTER TABLE dbo.CurriculumCourse WITH CHECK ADD CONSTRAINT CK_CurriculumCourse_RecommendedYear
            CHECK (RecommendedYear > 0);
        ALTER TABLE dbo.CurriculumCourse WITH CHECK ADD CONSTRAINT CK_CurriculumCourse_RecommendedTerm
            CHECK (RecommendedTerm IN (1, 2));';

    EXEC sys.sp_executesql N'
        CREATE TRIGGER dbo.TR_CurriculumCourse_RecommendedYear
        ON dbo.CurriculumCourse AFTER INSERT, UPDATE AS
        BEGIN
            SET NOCOUNT ON;
            IF EXISTS (
                SELECT 1 FROM inserted i
                JOIN dbo.Curriculum c WITH (UPDLOCK, HOLDLOCK) ON c.CurriculumID = i.CurriculumID
                WHERE i.RecommendedYear > c.DurationYears
            )
                THROW 50001, ''Recommended year exceeds curriculum duration.'', 1;
        END';
    EXEC sys.sp_executesql N'
        CREATE TRIGGER dbo.TR_Curriculum_DurationYears
        ON dbo.Curriculum AFTER UPDATE AS
        BEGIN
            SET NOCOUNT ON;
            IF EXISTS (
                SELECT 1 FROM inserted i
                JOIN dbo.CurriculumCourse cc WITH (UPDLOCK, HOLDLOCK) ON cc.CurriculumID = i.CurriculumID
                WHERE cc.RecommendedYear > i.DurationYears
            )
                THROW 50001, ''Curriculum duration is shorter than a recommended year.'', 1;
        END';

    COMMIT TRANSACTION;
    PRINT 'Curriculum placement migration completed successfully.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
