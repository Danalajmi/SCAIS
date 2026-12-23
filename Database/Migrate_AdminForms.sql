-- Run once against an existing SCAIS database before deploying the admin forms.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH('dbo.CourseOffering','IsArchived') IS NULL
    ALTER TABLE dbo.CourseOffering ADD IsArchived bit NOT NULL
        CONSTRAINT DF_CourseOffering_IsArchived DEFAULT (0) WITH VALUES;
COMMIT TRANSACTION;
