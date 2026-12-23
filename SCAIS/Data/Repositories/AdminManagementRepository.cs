using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

/// <summary>SQL Server persistence for administrator-owned course and curriculum operations.</summary>
internal sealed class AdminManagementRepository
{
    private static string ConnectionString
    {
        get { return SCAIS.Properties.Settings.Default.SCAISConnectionString; }
    }

    internal T Read<T>(Func<Session, T> operation)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            connection.Open();
            return operation(new Session(connection, null));
        }
    }

    // Multi-table changes must commit together. Serializable also protects manually allocated IDs.
    internal T Write<T>(Func<Session, T> operation)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            connection.Open();
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    T result = operation(new Session(connection, transaction));
                    transaction.Commit();
                    return result;
                }
                catch
                {
                    try { transaction.Rollback(); }
                    catch (InvalidOperationException) { /* The server may already have rolled back. */ }
                    catch (SqlException) { /* Preserve the original operation failure. */ }
                    throw;
                }
            }
        }
    }

    internal sealed class Session
    {
        private readonly SqlConnection connection;
        private readonly SqlTransaction transaction;
        private bool? curriculumFields;

        internal Session(SqlConnection connection, SqlTransaction transaction)
        {
            this.connection = connection;
            this.transaction = transaction;
        }

        private static SqlParameter Int(string name, int? value)
        {
            return new SqlParameter(name, SqlDbType.Int) { Value = value.HasValue ? (object)value.Value : DBNull.Value };
        }

        private static SqlParameter Text(string name, string value, int size)
        {
            return new SqlParameter(name, SqlDbType.VarChar, size) { Value = (object)value ?? DBNull.Value };
        }

        private static SqlParameter Bit(string name, bool value)
        {
            return new SqlParameter(name, SqlDbType.Bit) { Value = value };
        }

        private SqlCommand Command(string sql, params SqlParameter[] parameters)
        {
            SqlCommand command = new SqlCommand(sql, connection, transaction);
            command.Parameters.AddRange(parameters);
            return command;
        }

        private DataTable Table(string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = Command(sql, parameters))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                DataTable table = new DataTable();
                table.Load(reader);
                return table;
            }
        }

        private int Number(string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = Command(sql, parameters))
                return Convert.ToInt32(command.ExecuteScalar());
        }

        private int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = Command(sql, parameters))
                return command.ExecuteNonQuery();
        }

        private static int I(DataRow row, string col) { return Convert.ToInt32(row[col]); }
        private static int? N(DataRow row, string col) { return row.IsNull(col) ? (int?)null : I(row, col); }
        private static string S(DataRow row, string col) { return row.IsNull(col) ? String.Empty : Convert.ToString(row[col]); }
        private static bool B(DataRow row, string col) { return !row.IsNull(col) && Convert.ToBoolean(row[col]); }

        private static CourseCategory Category(DataRow row, string col)
        {
            CourseCategory result;
            if (!Enum.TryParse(S(row, col), true, out result) || !Enum.IsDefined(typeof(CourseCategory), result))
                throw new InvalidOperationException("A course has an unknown category. Correct its catalog entry before editing it.");
            return result;
        }

        internal int SpecializationCount()
        {
            return Number("SELECT COUNT(*) FROM dbo.Specialization");
        }

        internal AdminDashboardData Dashboard(DateTime today)
        {
            const string sql = @"
                SELECT TOP (1) s.SemesterID, s.Name, s.AcademicYear,
                    (SELECT COUNT(*) FROM dbo.CourseOffering co WHERE co.SemesterID=s.SemesterID AND co.IsAvailable=1) AS OfferedCourses,
                    (SELECT COUNT(*) FROM dbo.Course) AS CatalogCourses,
                    (SELECT COUNT(*) FROM dbo.Specialization) AS Specializations
                FROM dbo.Semester s
                WHERE s.EndDate >= @Today
                ORDER BY s.StartDate, s.SemesterID";
            DataTable table = Table(sql, new SqlParameter("@Today", SqlDbType.Date) { Value = today.Date });
            if (table.Rows.Count == 0) return new AdminDashboardData
            {
                CatalogCourseCount = Number("SELECT COUNT(*) FROM dbo.Course"),
                SpecializationCount = SpecializationCount()
            };
            DataRow row = table.Rows[0];
            return new AdminDashboardData
            {
                SemesterId = I(row, "SemesterID"),
                SemesterName = S(row, "Name"),
                AcademicYear = S(row, "AcademicYear"),
                OfferedCourseCount = I(row, "OfferedCourses"),
                CatalogCourseCount = I(row, "CatalogCourses"),
                SpecializationCount = I(row, "Specializations")
            };
        }

        internal DataTable Catalog(int? semesterId)
        {
            // XML aggregation keeps the query compatible with the team's SQL Server 2012+ schema.
            const string sql = @"
                SELECT c.CourseID, c.CourseCode + ' - ' + ISNULL(c.Title,'') AS Course,
                    COALESCE(NULLIF(STUFF((SELECT ', ' + ISNULL(sp.Name,'') FROM dbo.SpecializationCourse sc
                        JOIN dbo.Specialization sp ON sp.SpecializationID=sc.SpecializationID
                        WHERE sc.CourseID=c.CourseID ORDER BY sp.Name
                        FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,2,''),''),'Shared / unassigned') AS Specialization,
                    COALESCE(NULLIF(STUFF((SELECT ', ' + rc.CourseCode + ' ' + ISNULL(rc.Title,'')
                        FROM dbo.CourseRequirement cr JOIN dbo.Course rc ON rc.CourseID=cr.RelatedCourseID
                        WHERE cr.CourseID=c.CourseID AND cr.RequirementType='Prerequisite' ORDER BY rc.CourseCode
                        FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,2,''),''),'None') AS Prerequisites,
                    COALESCE(NULLIF(STUFF((SELECT ', ' + rc.CourseCode + ' ' + ISNULL(rc.Title,'')
                        FROM dbo.CourseRequirement cr JOIN dbo.Course rc ON rc.CourseID=cr.RelatedCourseID
                        WHERE cr.CourseID=c.CourseID AND cr.RequirementType='Corequisite' ORDER BY rc.CourseCode
                        FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,2,''),''),'None') AS Corequisites,
                    CASE WHEN EXISTS (SELECT 1 FROM dbo.CourseOffering co WHERE co.CourseID=c.CourseID
                                      AND (@SemesterID IS NULL OR co.SemesterID=@SemesterID) AND co.IsAvailable=1) THEN 'Offered'
                         ELSE 'Not offered' END AS Offering
                FROM dbo.Course c ORDER BY c.CourseCode";
            return Table(sql, Int("@SemesterID", semesterId));
        }

        internal DataTable CourseChoices()
        {
            return Table("SELECT CourseID AS ID, CourseCode + ' - ' + ISNULL(Title,'') AS Display FROM dbo.Course ORDER BY CourseCode");
        }

        internal DataTable SpecializationChoices()
        {
            return Table("SELECT SpecializationID AS ID, Name AS Display FROM dbo.Specialization ORDER BY Name");
        }

        internal DataTable AcademicYears()
        {
            return Table("SELECT DISTINCT AcademicYear FROM dbo.Semester WHERE AcademicYear IS NOT NULL ORDER BY AcademicYear DESC");
        }

        internal DataTable SemesterChoices(string year)
        {
            return Table("SELECT SemesterID AS ID, Name AS Display FROM dbo.Semester WHERE AcademicYear=@Year ORDER BY StartDate, SemesterID",
                Text("@Year", year, 20));
        }

        internal Course GetCourse(int id)
        {
            DataTable table = Table("SELECT CourseID, CourseCode, Title, CreditHours, Description, CourseCategory FROM dbo.Course WHERE CourseID=@ID", Int("@ID", id));
            if (table.Rows.Count == 0) return null;
            DataRow r = table.Rows[0];
            return new Course
            {
                CourseId = I(r, "CourseID"), CourseCode = S(r, "CourseCode"),
                Title = S(r, "Title"), CreditHours = N(r, "CreditHours") ?? 0,
                Description = S(r, "Description"), Category = Category(r, "CourseCategory")
            };
        }

        internal List<CourseRequirement> Requirements()
        {
            DataTable table = Table("SELECT RequirementID, CourseID, RelatedCourseID, RequirementType FROM dbo.CourseRequirement");
            List<CourseRequirement> result = new List<CourseRequirement>();
            foreach (DataRow row in table.Rows)
            {
                RequirementType type;
                if (!Enum.TryParse(S(row, "RequirementType"), true, out type) || !Enum.IsDefined(typeof(RequirementType), type))
                    throw new InvalidOperationException("An existing course requirement has an unknown type.");
                result.Add(new CourseRequirement { RequirementId = I(row, "RequirementID"),
                    CourseId = I(row, "CourseID"), RelatedCourseId = I(row, "RelatedCourseID"), Type = type });
            }
            return result;
        }

        internal List<int> TrackIds(int courseId)
        {
            return Table("SELECT SpecializationID FROM dbo.SpecializationCourse WHERE CourseID=@ID", Int("@ID", courseId))
                .Rows.Cast<DataRow>().Select(r => I(r, "SpecializationID")).ToList();
        }

        internal bool CourseCodeExists(string code, int id)
        {
            return Number("SELECT COUNT(*) FROM dbo.Course WHERE CourseCode=@Code AND CourseID<>@ID",
                Text("@Code", code, 30), Int("@ID", id)) != 0;
        }

        internal int InsertCourse(Course course)
        {
            int id = Number("SELECT ISNULL(MAX(CourseID),0)+1 FROM dbo.Course WITH (UPDLOCK,HOLDLOCK)");
            Execute(@"INSERT dbo.Course(CourseID,CourseCode,Title,CreditHours,Description,CourseCategory)
                      VALUES(@ID,@Code,@Title,@Credits,@Description,@Category)",
                Int("@ID", id), Text("@Code", course.CourseCode, 30), Text("@Title", course.Title, 160),
                Int("@Credits", course.CreditHours), Text("@Description", course.Description, 1500),
                Text("@Category", course.Category.ToString(), 40));
            return id;
        }

        internal void UpdateCourse(Course course)
        {
            if (Execute(@"UPDATE dbo.Course SET CourseCode=@Code,Title=@Title,CreditHours=@Credits,
                          Description=@Description,CourseCategory=@Category WHERE CourseID=@ID",
                Int("@ID", course.CourseId), Text("@Code", course.CourseCode, 30), Text("@Title", course.Title, 160),
                Int("@Credits", course.CreditHours), Text("@Description", course.Description, 1500),
                Text("@Category", course.Category.ToString(), 40)) != 1)
                throw new InvalidOperationException("The course no longer exists.");
        }

        // Counts are read again in the write transaction before any cleanup is performed.
        internal AdminDeletionImpact CourseDeletionImpact(int id)
        {
            Course course = GetCourse(id);
            if (course == null) throw new InvalidOperationException("The course no longer exists.");
            AdminDeletionImpact impact = new AdminDeletionImpact(id, course.CourseCode + " - " + course.Title);
            impact.Cleanup.Add("Course catalog record: 1");
            impact.AddCount(impact.Cleanup, "Curriculum placements", Number(
                "SELECT COUNT(*) FROM dbo.CurriculumCourse WHERE CourseID=@ID", Int("@ID",id)));
            impact.AddCount(impact.Cleanup, "Specialization links", Number(
                "SELECT COUNT(*) FROM dbo.SpecializationCourse WHERE CourseID=@ID", Int("@ID",id)));
            int rules = Number("SELECT COUNT(*) FROM dbo.CourseRequirement WHERE CourseID=@ID OR RelatedCourseID=@ID", Int("@ID",id));
            impact.AddCount(impact.Cleanup, "Prerequisite / corequisite relationships", rules);
            if (rules > 0)
                impact.Notes.Add("Removing requirements can change eligibility for courses that depend on this course.");
            impact.AddCount(impact.Cleanup, "Semester offerings", Number(
                "SELECT COUNT(*) FROM dbo.CourseOffering WHERE CourseID=@ID", Int("@ID",id)));
            impact.AddCount(impact.Blockers, "Enrollments and academic history", Number(
                @"SELECT COUNT(*) FROM dbo.Enrollment e JOIN dbo.CourseOffering o
                  ON o.CourseOfferingID=e.CourseOfferingID WHERE o.CourseID=@ID", Int("@ID",id)));
            AddPlanBlockers(impact, id);
            impact.AddCount(impact.Blockers, "Progress report references", Number(
                "SELECT COUNT(*) FROM dbo.ProgressReportCourse WHERE CourseID=@ID", Int("@ID",id)));
            impact.AddCount(impact.Blockers, "Advising report references", Number(
                "SELECT COUNT(*) FROM dbo.AdvisingReportCourse WHERE CourseID=@ID", Int("@ID",id)));
            return impact;
        }

        private void AddPlanBlockers(AdminDeletionImpact impact, int id)
        {
            // Preserve every stored plan, including drafts. No administrator operation rewrites student selections.
            string from = @"SELECT COUNT(DISTINCT p.CoursePlanID)
                FROM dbo.CoursePlanCourseOffering link JOIN dbo.CoursePlan p ON p.CoursePlanID=link.CoursePlanID
                JOIN dbo.CourseOffering o ON o.CourseOfferingID=link.CourseOfferingID WHERE o.CourseID=@ID";
            impact.AddCount(impact.Blockers, "Draft or revision plans",
                Number(from + " AND ISNULL(p.Status,'Draft') IN ('Draft','NeedsRevision')", Int("@ID",id)));
            impact.AddCount(impact.Blockers, "Other stored course plans",
                Number(from + " AND ISNULL(p.Status,'Draft') NOT IN ('Draft','NeedsRevision')", Int("@ID",id)));
        }

        internal bool DeleteCourse(int id)
        {
            Execute("DELETE dbo.CourseRequirement WHERE CourseID=@ID OR RelatedCourseID=@ID", Int("@ID",id));
            Execute("DELETE dbo.CurriculumCourse WHERE CourseID=@ID", Int("@ID",id));
            Execute("DELETE dbo.SpecializationCourse WHERE CourseID=@ID", Int("@ID",id));
            Execute("DELETE dbo.CourseOffering WHERE CourseID=@ID", Int("@ID",id));
            return Execute("DELETE dbo.Course WHERE CourseID=@ID", Int("@ID",id)) == 1;
        }

        internal void InsertRequirement(CourseRequirement rule)
        {
            Execute(@"INSERT dbo.CourseRequirement(CourseID, RelatedCourseID, RequirementType)
                      VALUES(@Course,@Related,@Type)",
                Int("@Course", rule.CourseId), Int("@Related", rule.RelatedCourseId), Text("@Type", rule.Type.ToString(), 30));
        }

        internal void DeleteRequirement(int id)
        {
            Execute("DELETE dbo.CourseRequirement WHERE RequirementID=@ID", Int("@ID", id));
        }

        internal bool SpecializationExists(int id)
        {
            return Number("SELECT COUNT(*) FROM dbo.Specialization WHERE SpecializationID=@ID", Int("@ID", id)) == 1;
        }

        internal void AddTrackLink(int specializationId, int courseId)
        {
            Execute(@"IF NOT EXISTS(SELECT 1 FROM dbo.SpecializationCourse WHERE SpecializationID=@Spec AND CourseID=@Course)
                      INSERT dbo.SpecializationCourse(SpecializationID,CourseID) VALUES(@Spec,@Course)",
                Int("@Spec", specializationId), Int("@Course", courseId));
        }

        internal void RemoveTrackLink(int specializationId, int courseId)
        {
            Execute("DELETE dbo.SpecializationCourse WHERE SpecializationID=@Spec AND CourseID=@Course",
                Int("@Spec", specializationId), Int("@Course", courseId));
        }

        internal DataTable Offerings()
        {
            return Table(@"SELECT co.CourseOfferingID,c.CourseCode+' - '+ISNULL(c.Title,'') AS Course,
                       s.AcademicYear,s.Name AS Semester,
                       'Offered' AS Availability
                       FROM dbo.CourseOffering co JOIN dbo.Course c ON c.CourseID=co.CourseID
                       JOIN dbo.Semester s ON s.SemesterID=co.SemesterID
                       WHERE co.IsAvailable=1
                       ORDER BY s.StartDate DESC,c.CourseCode,co.CourseOfferingID");
        }

        internal AdminOfferingDetails GetOffering(int id)
        {
            DataTable t = Table(@"SELECT co.CourseOfferingID,co.CourseID,co.SemesterID,co.IsAvailable,
                                  s.AcademicYear,s.Name,c.CourseCode+' - '+ISNULL(c.Title,'') AS Course
                                  FROM dbo.CourseOffering co JOIN dbo.Course c ON c.CourseID=co.CourseID
                                  JOIN dbo.Semester s ON s.SemesterID=co.SemesterID WHERE co.CourseOfferingID=@ID AND co.IsAvailable=1", Int("@ID", id));
            if (t.Rows.Count == 0) return null;
            DataRow r = t.Rows[0];
            return new AdminOfferingDetails
            {
                Offering = new CourseOffering { OfferingId = id, CourseId = I(r,"CourseID"), SemesterId = I(r,"SemesterID"), IsAvailable = B(r,"IsAvailable") },
                AcademicYear = S(r,"AcademicYear"), SemesterName = S(r,"Name"), CourseDisplay = S(r,"Course")
            };
        }

        internal bool SemesterExists(int id)
        {
            return Number("SELECT COUNT(*) FROM dbo.Semester WHERE SemesterID=@ID", Int("@ID", id)) == 1;
        }

        internal bool OfferingExists(int courseId, int semesterId, int offeringId)
        {
            // New offerings can reuse an unavailable row. Moving an existing one must never duplicate it.
            return Number(@"SELECT COUNT(*) FROM dbo.CourseOffering
                            WHERE CourseID=@Course AND SemesterID=@Semester AND CourseOfferingID<>@ID
                              AND (@ID>0 OR IsAvailable=1)",
                Int("@Course",courseId), Int("@Semester",semesterId), Int("@ID",offeringId)) > 0;
        }

        internal bool OfferingReferenced(int id)
        {
            return Number(@"SELECT (SELECT COUNT(*) FROM dbo.Enrollment WHERE CourseOfferingID=@ID) +
                            (SELECT COUNT(*) FROM dbo.CoursePlanCourseOffering WHERE CourseOfferingID=@ID)", Int("@ID", id)) > 0;
        }

        internal int InsertOffering(CourseOffering offering)
        {
            // Reuse the original course/semester key so past results keep their links.
            int unavailableId = Number(@"SELECT ISNULL(MAX(CourseOfferingID),0) FROM dbo.CourseOffering
                WHERE CourseID=@Course AND SemesterID=@Semester AND ISNULL(IsAvailable,0)=0",
                Int("@Course",offering.CourseId),Int("@Semester",offering.SemesterId));
            if (unavailableId > 0)
            {
                Execute("UPDATE dbo.CourseOffering SET IsAvailable=1 WHERE CourseOfferingID=@ID",
                    Int("@ID",unavailableId));
                return unavailableId;
            }
            int id = Number("SELECT ISNULL(MAX(CourseOfferingID),0)+1 FROM dbo.CourseOffering WITH (UPDLOCK,HOLDLOCK)");
            Execute("INSERT dbo.CourseOffering(CourseOfferingID,CourseID,SemesterID,IsAvailable) VALUES(@ID,@Course,@Semester,@Available)",
                Int("@ID",id),Int("@Course",offering.CourseId),Int("@Semester",offering.SemesterId),Bit("@Available",offering.IsAvailable));
            return id;
        }

        internal void UpdateOffering(CourseOffering offering)
        {
            if (Execute("UPDATE dbo.CourseOffering SET CourseID=@Course,SemesterID=@Semester,IsAvailable=@Available WHERE CourseOfferingID=@ID",
                Int("@ID",offering.OfferingId),Int("@Course",offering.CourseId),Int("@Semester",offering.SemesterId),Bit("@Available",offering.IsAvailable)) != 1)
                throw new InvalidOperationException("The offering no longer exists.");
        }

        private sealed class OfferingPlacementCleanup
        {
            internal int Semester;
            internal bool HasOtherOffering;
            internal string Blocker;
            internal readonly List<int> CurriculumIds = new List<int>();
            internal readonly List<string> Removed = new List<string>();
            internal readonly List<string> Preserved = new List<string>();
        }

        // Recommended placements use study years and semester numbers, not calendar-year
        // offering IDs. Remove a placement only when its semester is no longer offered.
        private OfferingPlacementCleanup PlanOfferingCurriculumCleanup(AdminOfferingDetails details, CourseOffering replacement = null)
        {
            var cleanup = new OfferingPlacementCleanup();
            int courseId = details.Offering.CourseId;
            if (Number("SELECT COUNT(*) FROM dbo.CurriculumCourse WHERE CourseID=@Course",
                Int("@Course", courseId)) == 0)
                return cleanup;

            string semester = (details.SemesterName ?? String.Empty).Trim();
            if (String.Equals(semester, "Semester 1", StringComparison.OrdinalIgnoreCase))
                cleanup.Semester = 1;
            else if (String.Equals(semester, "Semester 2", StringComparison.OrdinalIgnoreCase))
                cleanup.Semester = 2;

            if (cleanup.Semester == 0 || !HasCurriculumFields())
            {
                cleanup.Blocker = "The course has curriculum placements, but their semester cannot be safely determined. Check the curriculum schema and semester name.";
                return cleanup;
            }

            bool hasOtherOffering = Number(@"SELECT COUNT(*) FROM dbo.CourseOffering o
                JOIN dbo.Semester s ON s.SemesterID=o.SemesterID
                WHERE o.CourseID=@Course AND o.CourseOfferingID<>@ID
                  AND o.IsAvailable=1
                  AND UPPER(LTRIM(RTRIM(s.Name)))=@Semester",
                Int("@Course", courseId), Int("@ID", details.Offering.OfferingId),
                Text("@Semester", "SEMESTER " + cleanup.Semester, 50)) > 0;

            // Moving to another academic year with the same course and semester still supports the placement.
            if (replacement != null && replacement.CourseId == courseId)
                hasOtherOffering = hasOtherOffering || Number(@"SELECT COUNT(*) FROM dbo.Semester
                    WHERE SemesterID=@ID AND UPPER(LTRIM(RTRIM(Name)))=@Semester",
                    Int("@ID", replacement.SemesterId), Text("@Semester", "SEMESTER " + cleanup.Semester, 50)) > 0;

            DataTable placements = Table(@"SELECT cc.CurriculumID, cu.SpecializationID,
                    sp.Name AS SpecializationName, cc.RecommendedYear
                FROM dbo.CurriculumCourse cc
                JOIN dbo.Curriculum cu ON cu.CurriculumID=cc.CurriculumID
                JOIN dbo.Specialization sp ON sp.SpecializationID=cu.SpecializationID
                WHERE cc.CourseID=@Course AND cc.RecommendedTerm=@Term
                ORDER BY cu.SpecializationID, cc.CurriculumID",
                Int("@Course", courseId), Int("@Term", cleanup.Semester));
            if (placements.Rows.Count == 0) return cleanup;
            cleanup.HasOtherOffering = hasOtherOffering;
            if (hasOtherOffering) return cleanup;

            foreach (DataRow row in placements.Rows)
            {
                int specializationId = I(row, "SpecializationID");
                string placement = S(row, "SpecializationName") + " - Year " +
                    I(row, "RecommendedYear") + ", Semester " + cleanup.Semester;
                int plans = CurriculumMembershipPlanCount(specializationId, courseId);
                int enrollments = Number(@"SELECT COUNT(*) FROM dbo.Enrollment e
                    JOIN dbo.Student st ON st.StudentID=e.StudentID
                    JOIN dbo.CourseOffering o ON o.CourseOfferingID=e.CourseOfferingID
                    WHERE st.SpecializationID=@Spec AND o.CourseID=@Course",
                    Int("@Spec", specializationId), Int("@Course", courseId));

                // Retain memberships needed by student plans or academic history.
                if (plans > 0 || enrollments > 0)
                    cleanup.Preserved.Add("Keep " + placement + " (" + plans +
                        " stored plan(s), " + enrollments + " enrollment(s)).");
                else
                {
                    cleanup.CurriculumIds.Add(I(row, "CurriculumID"));
                    cleanup.Removed.Add("Remove " + placement);
                }
            }
            return cleanup;
        }

        internal AdminDeletionImpact OfferingDeletionImpact(int id)
        {
            AdminOfferingDetails details = GetOffering(id);
            if (details == null) throw new InvalidOperationException("The offering no longer exists.");
            AdminDeletionImpact impact = new AdminDeletionImpact(id,
                details.CourseDisplay + " · " + details.SemesterName + " · " + details.AcademicYear);
            bool referenced = OfferingReferenced(id);
            impact.Cleanup.Add(referenced ? "Semester offering to make unavailable: 1" : "Semester offering to delete: 1");
            impact.Notes.Add("The catalog course, its specialization links and other offerings will remain.");
            impact.AddCount(impact.Blockers, "Current enrollments", Number(
                @"SELECT COUNT(*) FROM dbo.Enrollment WHERE CourseOfferingID=@ID
                  AND Status IN ('InProgress','In progress','Enrolled')", Int("@ID",id)));
            if (referenced)
                impact.Notes.Add("Existing academic records and plan links will be preserved.");

            AddPlacementImpact(impact, PlanOfferingCurriculumCleanup(details));
            return impact;
        }

        internal AdminDeletionImpact OfferingMoveImpact(CourseOffering replacement)
        {
            AdminOfferingDetails details = GetOffering(replacement.OfferingId);
            if (details == null) throw new InvalidOperationException("The offering no longer exists.");
            var impact = new AdminDeletionImpact(replacement.OfferingId,
                details.CourseDisplay + " · " + details.SemesterName + " · " + details.AcademicYear);
            if (details.Offering.CourseId == replacement.CourseId && details.Offering.SemesterId == replacement.SemesterId)
                return impact;
            Course destination = GetCourse(replacement.CourseId);
            DataTable semesters = Table("SELECT Name, AcademicYear FROM dbo.Semester WHERE SemesterID=@ID",
                Int("@ID", replacement.SemesterId));
            if (destination == null || semesters.Rows.Count != 1)
                throw new ArgumentException("The course or semester no longer exists.");
            if (OfferingExists(replacement.CourseId, replacement.SemesterId, replacement.OfferingId))
                impact.Blockers.Add("The destination already has an offering for this course.");
            if (OfferingReferenced(replacement.OfferingId))
                impact.Blockers.Add("An offering linked to an enrollment or stored plan cannot be moved.");
            impact.Cleanup.Add("Semester offering to update: 1");
            impact.Notes.Add("Destination: " + destination.CourseCode + " - " + destination.Title + " · " +
                S(semesters.Rows[0],"Name") + " · " + S(semesters.Rows[0],"AcademicYear"));
            impact.Notes.Add("The catalog course, its specialization links and other offerings will remain.");
            AddPlacementImpact(impact, PlanOfferingCurriculumCleanup(details, replacement));
            return impact;
        }

        private static void AddPlacementImpact(AdminDeletionImpact impact, OfferingPlacementCleanup cleanup)
        {
            if (cleanup.Blocker != null) impact.Blockers.Add(cleanup.Blocker);
            if (cleanup.HasOtherOffering)
                impact.Notes.Add("Curriculum placements remain because the course has another available offering in the same semester number.");
            impact.AddCount(impact.Cleanup, "Curriculum placements", cleanup.CurriculumIds.Count);
            impact.Cleanup.AddRange(cleanup.Removed);
            impact.Notes.AddRange(cleanup.Preserved);
        }

        internal void CleanupOfferingPlacements(AdminOfferingDetails details, CourseOffering replacement = null)
        {
            // The service confirms this cleanup inside its serializable write transaction.
            OfferingPlacementCleanup cleanup = PlanOfferingCurriculumCleanup(details, replacement);
            if (cleanup.Blocker != null) throw new InvalidOperationException(cleanup.Blocker);
            foreach (int curriculumId in cleanup.CurriculumIds)
            {
                if (Execute(@"DELETE dbo.CurriculumCourse WHERE CurriculumID=@Curriculum
                    AND CourseID=@Course AND RecommendedTerm=@Term",
                    Int("@Curriculum", curriculumId), Int("@Course", details.Offering.CourseId),
                    Int("@Term", cleanup.Semester)) != 1)
                    throw new InvalidOperationException("A curriculum placement changed. Review the offering change again.");
            }
        }

        internal bool DeleteOffering(int id)
        {
            AdminOfferingDetails details = GetOffering(id);
            if (details == null) return false;
            CleanupOfferingPlacements(details);

            // Enrollment and plan foreign keys must still resolve after removal.
            string sql = OfferingReferenced(id)
                ? "UPDATE dbo.CourseOffering SET IsAvailable=0 WHERE CourseOfferingID=@ID"
                : "DELETE dbo.CourseOffering WHERE CourseOfferingID=@ID";
            return Execute(sql, Int("@ID", id)) == 1;
        }

        internal bool HasCurriculumFields()
        {
            if (!curriculumFields.HasValue)
                curriculumFields = Number(@"SELECT CASE WHEN COL_LENGTH('dbo.CurriculumCourse','RecommendedTerm') IS NOT NULL
                   AND COL_LENGTH('dbo.CurriculumCourse','RecommendedYear') IS NOT NULL
                   AND COL_LENGTH('dbo.Curriculum','DurationYears') IS NOT NULL
                   AND COL_LENGTH('dbo.CurriculumCourse','RequirementCategory') IS NULL
                   AND COL_LENGTH('dbo.CurriculumCourse','PrecedingCourseID') IS NULL
                   AND COL_LENGTH('dbo.Curriculum','PlannedYearCount') IS NULL
                   AND COLUMNPROPERTY(OBJECT_ID('dbo.Curriculum'),'DurationYears','AllowsNull') = 0
                   AND COLUMNPROPERTY(OBJECT_ID('dbo.CurriculumCourse'),'RecommendedYear','AllowsNull') = 0
                   AND COLUMNPROPERTY(OBJECT_ID('dbo.CurriculumCourse'),'RecommendedTerm','AllowsNull') = 0 THEN 1 ELSE 0 END") == 1;
            return curriculumFields.Value;
        }

        internal DataTable Specializations()
        {
            string category = "c.CourseCategory";
            return Table(@"SELECT sp.SpecializationID,sp.Name,
                        CAST((SELECT COUNT(*) FROM dbo.Curriculum cu JOIN dbo.CurriculumCourse cc ON cc.CurriculumID=cu.CurriculumID
                            JOIN dbo.Course c ON c.CourseID=cc.CourseID WHERE cu.SpecializationID=sp.SpecializationID AND " + category + @"='Core') AS varchar(12))
                        +' core / '+CAST((SELECT COUNT(*) FROM dbo.Curriculum cu JOIN dbo.CurriculumCourse cc ON cc.CurriculumID=cu.CurriculumID
                            JOIN dbo.Course c ON c.CourseID=cc.CourseID WHERE cu.SpecializationID=sp.SpecializationID AND " + category + @"='Specialized') AS varchar(12))
                        +' specialized / '+CAST((SELECT COUNT(*) FROM dbo.Curriculum cu JOIN dbo.CurriculumCourse cc ON cc.CurriculumID=cu.CurriculumID
                            JOIN dbo.Course c ON c.CourseID=cc.CourseID WHERE cu.SpecializationID=sp.SpecializationID AND " + category + @"='Elective') AS varchar(12))
                        +' elective' AS Structure
                        FROM dbo.Specialization sp ORDER BY sp.Name");
        }

        internal Specialization GetSpecialization(int id)
        {
            DataTable t = Table("SELECT SpecializationID,Name,Description FROM dbo.Specialization WHERE SpecializationID=@ID", Int("@ID",id));
            if (t.Rows.Count == 0) return null;
            DataRow r = t.Rows[0];
            return new Specialization { SpecializationId=id, Name=S(r,"Name"),Description=S(r,"Description") };
        }

        internal bool SpecializationNameExists(string name, int id)
        {
            return Number("SELECT COUNT(*) FROM dbo.Specialization WHERE Name=@Name AND SpecializationID<>@ID",
                Text("@Name",name,120),Int("@ID",id)) > 0;
        }

        internal int InsertSpecialization(Specialization specialization)
        {
            int id = Number("SELECT ISNULL(MAX(SpecializationID),0)+1 FROM dbo.Specialization WITH (UPDLOCK,HOLDLOCK)");
            Execute("INSERT dbo.Specialization(SpecializationID,Name,Description) VALUES(@ID,@Name,@Description)",
                Int("@ID",id),Text("@Name",specialization.Name,120),Text("@Description",specialization.Description,1500));
            return id;
        }

        internal void UpdateSpecialization(Specialization specialization)
        {
            if (Execute("UPDATE dbo.Specialization SET Name=@Name,Description=@Description WHERE SpecializationID=@ID",
                Int("@ID",specialization.SpecializationId),Text("@Name",specialization.Name,120),Text("@Description",specialization.Description,1500)) != 1)
                throw new InvalidOperationException("The specialization no longer exists.");
        }

        internal AdminDeletionImpact SpecializationDeletionImpact(int id)
        {
            Specialization track = GetSpecialization(id);
            if (track == null) throw new InvalidOperationException("The specialization no longer exists.");
            AdminDeletionImpact impact = new AdminDeletionImpact(id, track.Name);
            impact.Cleanup.Add("Specialization: 1");
            impact.AddCount(impact.Cleanup, "Curriculum records", Number(
                "SELECT COUNT(*) FROM dbo.Curriculum WHERE SpecializationID=@ID", Int("@ID",id)));
            impact.AddCount(impact.Cleanup, "Curriculum placements", Number(
                @"SELECT COUNT(*) FROM dbo.CurriculumCourse cc JOIN dbo.Curriculum c
                  ON c.CurriculumID=cc.CurriculumID WHERE c.SpecializationID=@ID", Int("@ID",id)));
            impact.AddCount(impact.Cleanup, "Catalog track links", Number(
                "SELECT COUNT(*) FROM dbo.SpecializationCourse WHERE SpecializationID=@ID", Int("@ID",id)));
            impact.AddCount(impact.Blockers, "Students assigned to this specialization", Number(
                "SELECT COUNT(*) FROM dbo.Student WHERE SpecializationID=@ID", Int("@ID",id)));
            DataTable orphaned = Table(@"SELECT c.CourseCode, c.Title FROM dbo.SpecializationCourse sc
                JOIN dbo.Course c ON c.CourseID=sc.CourseID
                WHERE sc.SpecializationID=@ID AND c.CourseCategory='Specialized'
                  AND NOT EXISTS (SELECT 1 FROM dbo.SpecializationCourse other
                      WHERE other.CourseID=sc.CourseID AND other.SpecializationID<>@ID)
                ORDER BY c.CourseCode", Int("@ID",id));
            foreach (DataRow row in orphaned.Rows)
                impact.Blockers.Add("Reassign or recategorize " + S(row,"CourseCode") + " - " + S(row,"Title") +
                    " before removing its final specialization.");
            impact.Notes.Add("Catalog courses, course requirements and semester offerings will remain.");
            impact.Notes.Add("Electives without any remaining track link become general electives under the existing catalog rules.");
            return impact;
        }

        internal bool DeleteSpecialization(int id)
        {
            Execute(@"DELETE cc FROM dbo.CurriculumCourse cc JOIN dbo.Curriculum c
                ON c.CurriculumID=cc.CurriculumID WHERE c.SpecializationID=@ID", Int("@ID",id));
            Execute("DELETE dbo.Curriculum WHERE SpecializationID=@ID", Int("@ID",id));
            Execute("DELETE dbo.SpecializationCourse WHERE SpecializationID=@ID", Int("@ID",id));
            return Execute("DELETE dbo.Specialization WHERE SpecializationID=@ID", Int("@ID",id)) == 1;
        }

        internal int EnsureCurriculum(int specId, int durationYears = 1)
        {
            DataTable t = Table("SELECT CurriculumID FROM dbo.Curriculum WHERE SpecializationID=@Spec",Int("@Spec",specId));
            if (t.Rows.Count > 0) return I(t.Rows[0],"CurriculumID");
            int id = Number("SELECT ISNULL(MAX(CurriculumID),0)+1 FROM dbo.Curriculum WITH (UPDLOCK,HOLDLOCK)");
            Execute("INSERT dbo.Curriculum(CurriculumID,SpecializationID,DurationYears) VALUES(@ID,@Spec,@Years)",Int("@ID",id),Int("@Spec",specId),Int("@Years",durationYears));
            return id;
        }

        internal bool HasCurriculum(int specId)
        {
            return Number("SELECT COUNT(*) FROM dbo.Curriculum WHERE SpecializationID=@Spec",Int("@Spec",specId)) != 0;
        }

        internal List<AdminCurriculumEntry> CurriculumEntries(int specId)
        {
            string fields = HasCurriculumFields()
                ? "c.CourseCategory AS Category, cc.RecommendedYear, cc.RecommendedTerm"
                : "c.CourseCategory AS Category, CAST(NULL AS int) AS RecommendedYear, CAST(NULL AS int) AS RecommendedTerm";
            DataTable table = Table(@"SELECT cc.CourseID,c.CourseCode+' - '+ISNULL(c.Title,'') AS Course,c.CreditHours," + fields + @"
                FROM dbo.Curriculum cu JOIN dbo.CurriculumCourse cc ON cc.CurriculumID=cu.CurriculumID
                JOIN dbo.Course c ON c.CourseID=cc.CourseID WHERE cu.SpecializationID=@Spec ORDER BY c.CourseCode",Int("@Spec",specId));
            List<CourseRequirement> rules = Requirements();
            Dictionary<int,string> names = CourseChoices().Rows.Cast<DataRow>()
                .ToDictionary(r=>I(r,"ID"),r=>S(r,"Display"));
            List<AdminCurriculumEntry> entries = new List<AdminCurriculumEntry>();
            foreach (DataRow r in table.Rows)
            {
                AdminCurriculumEntry entry = new AdminCurriculumEntry
                {
                    SpecializationId=specId,CourseId=I(r,"CourseID"),CourseDisplay=S(r,"Course"),CreditHours=N(r,"CreditHours")??0,
                    Category=Category(r,"Category"),RecommendedYear=N(r,"RecommendedYear"),RecommendedTerm=N(r,"RecommendedTerm")
                };
                List<CourseRequirement> outgoing = rules.Where(x=>x.CourseId==entry.CourseId).ToList();
                entry.PrerequisiteIds.AddRange(outgoing.Where(x=>x.Type==RequirementType.Prerequisite).Select(x=>x.RelatedCourseId));
                List<string> description = new List<string>();
                string[] prerequisites=outgoing.Where(x=>x.Type==RequirementType.Prerequisite).Select(x=>names[x.RelatedCourseId]).ToArray();
                string[] corequisites=outgoing.Where(x=>x.Type==RequirementType.Corequisite).Select(x=>names[x.RelatedCourseId]).ToArray();
                if (prerequisites.Length>0) description.Add("Requires: "+String.Join(", ",prerequisites));
                if (corequisites.Length>0) description.Add("With: "+String.Join(", ",corequisites));
                entry.DependencyText=description.Count==0? "No catalog dependencies":String.Join("; ",description);
                entries.Add(entry);
            }
            return entries;
        }

        internal int CurriculumDuration(int specId)
        {
            if (!HasCurriculumFields()) return 1;
            DataTable table = Table("SELECT DurationYears FROM dbo.Curriculum WHERE SpecializationID=@Spec", Int("@Spec",specId));
            return table.Rows.Count == 0 ? 1 : I(table.Rows[0],"DurationYears");
        }

        internal void SetCurriculumDuration(int specId, int years)
        {
            int id = EnsureCurriculum(specId, years);
            Execute("UPDATE dbo.Curriculum SET DurationYears=@Years WHERE CurriculumID=@ID",
                Int("@Years",years),Int("@ID",id));
        }

        internal List<AdminCurriculumCourseOption> CurriculumCatalog(int specializationId)
        {
            // Keep the full catalog for dependency labels, but mark only relevant add-course choices.
            DataTable table = Table(@"SELECT c.CourseID, c.CourseCode+' - '+ISNULL(c.Title,'') AS Display,
                    c.CourseCategory, c.CreditHours,
                    CASE WHEN c.CourseCategory='Core'
                      OR EXISTS (SELECT 1 FROM dbo.SpecializationCourse sc
                                 WHERE sc.CourseID=c.CourseID AND sc.SpecializationID=@Spec)
                      OR (c.CourseCategory='Elective' AND NOT EXISTS
                          (SELECT 1 FROM dbo.SpecializationCourse sc WHERE sc.CourseID=c.CourseID))
                    THEN 1 ELSE 0 END AS RelevantToTrack
                    FROM dbo.Course c ORDER BY c.CourseCode", Int("@Spec",specializationId));
            return table.Rows.Cast<DataRow>().Select(r => new AdminCurriculumCourseOption
            {
                CourseId=I(r,"CourseID"), Display=S(r,"Display"), Category=Category(r,"CourseCategory"),
                CreditHours=N(r,"CreditHours")??0, RelevantToTrack=B(r,"RelevantToTrack")
            }).ToList();
        }

        internal bool HasAvailableOffering(int courseId, string academicYear, int semester)
        {
            return Number(@"SELECT COUNT(*) FROM dbo.CourseOffering o JOIN dbo.Semester s ON s.SemesterID=o.SemesterID
                WHERE o.CourseID=@Course AND o.IsAvailable=1 AND s.AcademicYear=@Year
                AND LTRIM(RTRIM(s.Name))=@Semester",
                Int("@Course",courseId), Text("@Year",academicYear,20), Text("@Semester","Semester "+semester,50)) > 0;
        }

        internal int CurriculumMembershipPlanCount(int specializationId, int courseId)
        {
            return Number(@"SELECT COUNT(DISTINCT p.CoursePlanID) FROM dbo.CoursePlan p
                JOIN dbo.Student s ON s.StudentID=p.StudentID
                JOIN dbo.CoursePlanCourseOffering link ON link.CoursePlanID=p.CoursePlanID
                JOIN dbo.CourseOffering o ON o.CourseOfferingID=link.CourseOfferingID
                WHERE s.SpecializationID=@Spec AND o.CourseID=@Course",
                Int("@Spec",specializationId), Int("@Course",courseId));
        }

        internal List<AdminCurriculumOffering> CurriculumOfferings()
        {
            DataTable table=Table(@"SELECT co.CourseID, s.AcademicYear, s.Name, co.IsAvailable
                FROM dbo.CourseOffering co JOIN dbo.Semester s ON s.SemesterID=co.SemesterID WHERE co.IsAvailable=1");
            return table.Rows.Cast<DataRow>().Select(r=>new AdminCurriculumOffering
            {
                CourseId=I(r,"CourseID"), AcademicYear=S(r,"AcademicYear"),
                SemesterName=S(r,"Name"), IsAvailable=B(r,"IsAvailable")
            }).ToList();
        }

        internal List<int> CurriculumTracks(int courseId)
        {
            return Table(@"SELECT cu.SpecializationID FROM dbo.Curriculum cu
                JOIN dbo.CurriculumCourse cc ON cc.CurriculumID=cu.CurriculumID WHERE cc.CourseID=@Course",
                Int("@Course",courseId)).Rows.Cast<DataRow>().Select(r=>I(r,"SpecializationID")).ToList();
        }

        internal void SaveCurriculumEntry(int curriculumId, AdminCurriculumEntry entry, bool exists)
        {
            string sql = exists
                ? @"UPDATE dbo.CurriculumCourse SET RecommendedYear=@Year,RecommendedTerm=@Term
                    WHERE CurriculumID=@Curriculum AND CourseID=@Course"
                : @"INSERT dbo.CurriculumCourse(CurriculumID,CourseID,RecommendedYear,RecommendedTerm)
                    VALUES(@Curriculum,@Course,@Year,@Term)";
            Execute(sql, Int("@Curriculum",curriculumId), Int("@Course",entry.CourseId),
                Int("@Year",entry.RecommendedYear), Int("@Term",entry.RecommendedTerm));
        }

        internal bool RemoveCurriculumEntry(int specId, int courseId)
        {
            // Catalog track eligibility is independent of recommended placement.
            return Execute(@"DELETE cc FROM dbo.CurriculumCourse cc JOIN dbo.Curriculum cu ON cu.CurriculumID=cc.CurriculumID
                WHERE cu.SpecializationID=@Spec AND cc.CourseID=@Course",Int("@Spec",specId),Int("@Course",courseId))==1;
        }

        internal bool DeleteCurriculum(int specId)
        {
            return Execute("DELETE dbo.Curriculum WHERE SpecializationID=@Spec",Int("@Spec",specId))==1;
        }
    }
}
