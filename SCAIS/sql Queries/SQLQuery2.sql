INSERT INTO dbo.CoursePlan
(
    CoursePlanID,
    StudentID,
    AdviserID,
    Status,
    SubmittedDate,
    ReviewedDate,
    AdviserRemarks,
    SemesterID
)
VALUES
(
    501,
    2417,
    9001,
    'Approved',
    '20261210',
    '20261212',
    'The selected courses align with your academic progress. Complete Database 1 before taking Database 2. Prioritize core courses this semester.',
    304
);

INSERT INTO dbo.CoursePlanCourseOffering
(
    CoursePlanID,
    CourseOfferingID
)
VALUES
    (501, 408),
    (501, 409);