/*
  Add the optional scheduling attributes used by the administrator curriculum editor.
  Run on the intended SCAIS database; safe to run again. No data is deleted,
  no existing category or course requirement is changed, and NULL preserves legacy rows.
*/
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.CurriculumCourse', N'U') IS NULL
        THROW 50001, 'Select the existing SCAIS database before applying this migration.', 1;

    IF COL_LENGTH(N'dbo.CurriculumCourse', N'RecommendedTerm') IS NULL
        ALTER TABLE dbo.CurriculumCourse ADD RecommendedTerm int NULL;
    IF COL_LENGTH(N'dbo.CurriculumCourse', N'PrecedingCourseID') IS NULL
        ALTER TABLE dbo.CurriculumCourse ADD PrecedingCourseID int NULL;
    IF COL_LENGTH(N'dbo.CurriculumCourse', N'RequirementCategory') IS NULL
        ALTER TABLE dbo.CurriculumCourse ADD RequirementCategory varchar(40) NULL;

    -- Two semesters per study year; retain explicitly created empty years.
    IF OBJECT_ID(N'dbo.Curriculum', N'U') IS NULL
        THROW 50002, 'The Curriculum table is missing.', 1;
    IF COL_LENGTH(N'dbo.Curriculum', N'PlannedYearCount') IS NULL
        ALTER TABLE dbo.Curriculum ADD PlannedYearCount int NULL;
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
                   WHERE name = N'CK_Curriculum_PlannedYearCount'
                     AND parent_object_id = OBJECT_ID(N'dbo.Curriculum'))
        EXEC(N'ALTER TABLE dbo.Curriculum WITH CHECK
            ADD CONSTRAINT CK_Curriculum_PlannedYearCount
            CHECK (PlannedYearCount IS NULL OR PlannedYearCount BETWEEN 1 AND 4)');

    -- Dynamic DDL resolves newly added columns after they have been created.
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
                   WHERE name = N'CK_CurriculumCourse_RecommendedTerm'
                     AND parent_object_id = OBJECT_ID(N'dbo.CurriculumCourse'))
        EXEC(N'ALTER TABLE dbo.CurriculumCourse WITH CHECK
            ADD CONSTRAINT CK_CurriculumCourse_RecommendedTerm
            CHECK (RecommendedTerm IS NULL OR RecommendedTerm BETWEEN 1 AND 8)');

    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
                   WHERE name = N'CK_CurriculumCourse_Category'
                     AND parent_object_id = OBJECT_ID(N'dbo.CurriculumCourse'))
        EXEC(N'ALTER TABLE dbo.CurriculumCourse WITH CHECK
            ADD CONSTRAINT CK_CurriculumCourse_Category
            CHECK (RequirementCategory IS NULL OR RequirementCategory IN (''Core'', ''Specialized'', ''Elective''))');

    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
                   WHERE name = N'CK_CurriculumCourse_PrecedingNotSelf'
                     AND parent_object_id = OBJECT_ID(N'dbo.CurriculumCourse'))
        EXEC(N'ALTER TABLE dbo.CurriculumCourse WITH CHECK
            ADD CONSTRAINT CK_CurriculumCourse_PrecedingNotSelf
            CHECK (PrecedingCourseID IS NULL OR PrecedingCourseID <> CourseID)');

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys
                   WHERE name = N'FK_CurriculumCourse_Preceding'
                     AND parent_object_id = OBJECT_ID(N'dbo.CurriculumCourse'))
        EXEC(N'ALTER TABLE dbo.CurriculumCourse WITH CHECK
            ADD CONSTRAINT FK_CurriculumCourse_Preceding
            FOREIGN KEY (CurriculumID, PrecedingCourseID)
            REFERENCES dbo.CurriculumCourse (CurriculumID, CourseID)');

    COMMIT TRANSACTION;
    PRINT 'SCAIS curriculum scheduling fields are ready.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
