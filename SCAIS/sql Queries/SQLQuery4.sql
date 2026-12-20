-- Run once in the SCAIS database before deploying the new forms.
-- The existing five tables still hold the report and course relationships.
IF COL_LENGTH('dbo.Report','SnapshotXml') IS NULL
    ALTER TABLE dbo.Report ADD SnapshotXml nvarchar(max) NULL;
GO
