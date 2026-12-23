-- Only needed if the earlier admin migration was applied. Fresh databases already use IsAvailable.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH('dbo.CourseOffering','IsArchived') IS NOT NULL
BEGIN
    EXEC(N'UPDATE dbo.CourseOffering SET IsAvailable=0 WHERE IsArchived=1');
    IF OBJECT_ID('dbo.DF_CourseOffering_IsArchived','D') IS NOT NULL
        ALTER TABLE dbo.CourseOffering DROP CONSTRAINT DF_CourseOffering_IsArchived;
    ALTER TABLE dbo.CourseOffering DROP COLUMN IsArchived;
END;
COMMIT TRANSACTION;
