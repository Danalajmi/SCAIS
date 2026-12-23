-- Run once on existing SCAIS databases. Existing undated drafts stay undated.
IF OBJECT_ID(N'dbo.PlanActivity', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PlanActivity (
        ActivityID bigint IDENTITY PRIMARY KEY,
        CoursePlanID int NOT NULL REFERENCES dbo.CoursePlan(CoursePlanID) ON DELETE CASCADE,
        EventKind varchar(30) NOT NULL,
        OccurredAt datetime NOT NULL DEFAULT GETDATE(),
        Remarks nvarchar(1500) NULL
    );
    CREATE INDEX IX_PlanActivity_Plan ON dbo.PlanActivity(CoursePlanID, OccurredAt DESC);
END
GO
