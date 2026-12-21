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
                    (SELECT COUNT(*) FROM dbo.CourseOffering co WHERE co.SemesterID=s.SemesterID AND co.IsAvailable=1) AS Published,
                    (SELECT COUNT(*) FROM dbo.CourseOffering co WHERE co.SemesterID=s.SemesterID AND ISNULL(co.IsAvailable,0)=0) AS Unavailable,
                    (SELECT COUNT(*) FROM dbo.Specialization) AS Specializations,
                    draft.CourseOfferingID, draft.CourseDisplay, draft.CourseDescription
                FROM dbo.Semester s
                OUTER APPLY
                (
                    SELECT TOP (1) co.CourseOfferingID,
                           c.CourseCode + ' - ' + ISNULL(c.Title,'') AS CourseDisplay,
                           c.Description AS CourseDescription
                    FROM dbo.CourseOffering co
                    INNER JOIN dbo.Course c ON c.CourseID=co.CourseID
                    WHERE co.SemesterID=s.SemesterID AND ISNULL(co.IsAvailable,0)=0
                    ORDER BY c.CourseCode, co.CourseOfferingID
                ) draft
                WHERE s.EndDate >= @Today
                ORDER BY s.StartDate, s.SemesterID";
            DataTable table = Table(sql, new SqlParameter("@Today", SqlDbType.Date) { Value = today.Date });
            if (table.Rows.Count == 0) return new AdminDashboardData { SpecializationCount = SpecializationCount() };
            DataRow row = table.Rows[0];
            return new AdminDashboardData
            {
                SemesterId = I(row, "SemesterID"),
                SemesterName = S(row, "Name"),
                AcademicYear = S(row, "AcademicYear"),
                PublishedOfferings = I(row, "Published"),
                UnavailableOfferings = I(row, "Unavailable"),
                SpecializationCount = I(row, "Specializations"),
                UnavailableOfferingId = N(row, "CourseOfferingID"),
                UnavailableCourse = S(row, "CourseDisplay"),
                UnavailableDetails = S(row, "CourseDescription")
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
                                      AND co.SemesterID=@SemesterID AND co.IsAvailable=1) THEN 'Offered'
                         WHEN EXISTS (SELECT 1 FROM dbo.CourseOffering co WHERE co.CourseID=c.CourseID
                                      AND co.SemesterID=@SemesterID) THEN 'Unpublished'
                         ELSE 'Not scheduled' END AS Offering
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

        internal bool DeleteCourse(int id)
        {
            // No cascading deletes: enrollment, report, curriculum and requirement references are protected.
            return Execute("DELETE dbo.Course WHERE CourseID=@ID", Int("@ID", id)) == 1;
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
                       CASE WHEN co.IsAvailable=1 THEN 'Published' ELSE 'Unpublished' END AS Availability
                       FROM dbo.CourseOffering co JOIN dbo.Course c ON c.CourseID=co.CourseID
                       JOIN dbo.Semester s ON s.SemesterID=co.SemesterID
                       ORDER BY s.StartDate DESC,c.CourseCode,co.CourseOfferingID");
        }

        internal AdminOfferingDetails GetOffering(int id)
        {
            DataTable t = Table(@"SELECT co.CourseOfferingID,co.CourseID,co.SemesterID,co.IsAvailable,
                                  s.AcademicYear,s.Name,c.CourseCode+' - '+ISNULL(c.Title,'') AS Course
                                  FROM dbo.CourseOffering co JOIN dbo.Course c ON c.CourseID=co.CourseID
                                  JOIN dbo.Semester s ON s.SemesterID=co.SemesterID WHERE co.CourseOfferingID=@ID", Int("@ID", id));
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
            return Number(@"SELECT COUNT(*) FROM dbo.CourseOffering
                            WHERE CourseID=@Course AND SemesterID=@Semester AND CourseOfferingID<>@ID",
                Int("@Course",courseId), Int("@Semester",semesterId), Int("@ID",offeringId)) > 0;
        }

        internal bool OfferingReferenced(int id)
        {
            return Number(@"SELECT (SELECT COUNT(*) FROM dbo.Enrollment WHERE CourseOfferingID=@ID) +
                            (SELECT COUNT(*) FROM dbo.CoursePlanCourseOffering WHERE CourseOfferingID=@ID)", Int("@ID", id)) > 0;
        }

        internal int InsertOffering(CourseOffering offering)
        {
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

        internal bool DeleteOffering(int id)
        {
            return Execute("DELETE dbo.CourseOffering WHERE CourseOfferingID=@ID", Int("@ID", id)) == 1;
        }

        internal bool HasCurriculumFields()
        {
            if (!curriculumFields.HasValue)
                curriculumFields = Number(@"SELECT CASE WHEN COL_LENGTH('dbo.CurriculumCourse','RecommendedTerm') IS NOT NULL
                   AND COL_LENGTH('dbo.CurriculumCourse','PrecedingCourseID') IS NOT NULL
                   AND COL_LENGTH('dbo.CurriculumCourse','RequirementCategory') IS NOT NULL THEN 1 ELSE 0 END") == 1;
            return curriculumFields.Value;
        }

        internal DataTable Specializations()
        {
            string category = HasCurriculumFields() ? "COALESCE(cc.RequirementCategory,c.CourseCategory)" : "c.CourseCategory";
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

        internal bool DeleteSpecialization(int id)
        {
            if (Number(@"SELECT (SELECT COUNT(*) FROM dbo.Student WHERE SpecializationID=@ID)
                    +(SELECT COUNT(*) FROM dbo.SpecializationCourse WHERE SpecializationID=@ID)
                    +(SELECT COUNT(*) FROM dbo.CurriculumCourse cc JOIN dbo.Curriculum cu ON cu.CurriculumID=cc.CurriculumID WHERE cu.SpecializationID=@ID)",Int("@ID",id)) != 0)
                throw new InvalidOperationException("This track still has students or courses. Remove its curriculum and track assignments before deleting it.");
            Execute("DELETE dbo.Curriculum WHERE SpecializationID=@ID",Int("@ID",id));
            return Execute("DELETE dbo.Specialization WHERE SpecializationID=@ID",Int("@ID",id)) == 1;
        }

        internal int EnsureCurriculum(int specId)
        {
            DataTable t = Table("SELECT CurriculumID FROM dbo.Curriculum WHERE SpecializationID=@Spec",Int("@Spec",specId));
            if (t.Rows.Count > 0) return I(t.Rows[0],"CurriculumID");
            int id = Number("SELECT ISNULL(MAX(CurriculumID),0)+1 FROM dbo.Curriculum WITH (UPDLOCK,HOLDLOCK)");
            Execute("INSERT dbo.Curriculum(CurriculumID,SpecializationID) VALUES(@ID,@Spec)",Int("@ID",id),Int("@Spec",specId));
            return id;
        }

        internal bool HasCurriculum(int specId)
        {
            return Number("SELECT COUNT(*) FROM dbo.Curriculum WHERE SpecializationID=@Spec",Int("@Spec",specId)) != 0;
        }

        internal List<AdminCurriculumEntry> CurriculumEntries(int specId)
        {
            string fields = HasCurriculumFields()
                ? "COALESCE(cc.RequirementCategory,c.CourseCategory) AS Category, cc.RecommendedTerm, cc.PrecedingCourseID"
                : "c.CourseCategory AS Category, CAST(NULL AS int) AS RecommendedTerm, CAST(NULL AS int) AS PrecedingCourseID";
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
                    Category=Category(r,"Category"),RecommendedTerm=N(r,"RecommendedTerm"),PrecedingCourseId=N(r,"PrecedingCourseID")
                };
                List<CourseRequirement> outgoing = rules.Where(x=>x.CourseId==entry.CourseId).ToList();
                entry.PrerequisiteIds.AddRange(outgoing.Where(x=>x.Type==RequirementType.Prerequisite).Select(x=>x.RelatedCourseId));
                List<string> description = new List<string>();
                string[] prerequisites=outgoing.Where(x=>x.Type==RequirementType.Prerequisite).Select(x=>names[x.RelatedCourseId]).ToArray();
                string[] corequisites=outgoing.Where(x=>x.Type==RequirementType.Corequisite).Select(x=>names[x.RelatedCourseId]).ToArray();
                if (prerequisites.Length>0) description.Add("Requires: "+String.Join(", ",prerequisites));
                if (corequisites.Length>0) description.Add("With: "+String.Join(", ",corequisites));
                if (entry.PrecedingCourseId.HasValue) description.Add("Follows: "+names[entry.PrecedingCourseId.Value]);
                entry.DependencyText=description.Count==0? "No catalog dependencies":String.Join("; ",description);
                entries.Add(entry);
            }
            return entries;
        }

        internal bool HasPlannedYearField()
        {
            return Number("SELECT CASE WHEN COL_LENGTH('dbo.Curriculum','PlannedYearCount') IS NULL THEN 0 ELSE 1 END") == 1;
        }

        internal int PlannedYears(int specId, List<AdminCurriculumEntry> entries)
        {
            int highest = entries.Select(e => e.RecommendedTerm ?? 0).DefaultIfEmpty(0).Max();
            int years = Math.Max(1, (highest + 1) / 2);
            if (HasPlannedYearField())
            {
                DataTable table = Table("SELECT PlannedYearCount FROM dbo.Curriculum WHERE SpecializationID=@Spec", Int("@Spec", specId));
                if (table.Rows.Count != 0)
                    years = Math.Max(years, N(table.Rows[0], "PlannedYearCount") ?? 1);
            }
            return years;
        }

        internal void SetPlannedYears(int specId, int years)
        {
            int id = EnsureCurriculum(specId);
            Execute("UPDATE dbo.Curriculum SET PlannedYearCount=@Years WHERE CurriculumID=@ID",
                Int("@Years", years), Int("@ID", id));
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

        internal List<AdminCurriculumOffering> CurriculumOfferings()
        {
            DataTable table=Table(@"SELECT co.CourseID, s.AcademicYear, s.Name, co.IsAvailable
                FROM dbo.CourseOffering co JOIN dbo.Semester s ON s.SemesterID=co.SemesterID");
            return table.Rows.Cast<DataRow>().Select(r=>new AdminCurriculumOffering
            {
                CourseId=I(r,"CourseID"), AcademicYear=S(r,"AcademicYear"),
                SemesterName=S(r,"Name"), Published=B(r,"IsAvailable")
            }).ToList();
        }

        internal void UpdateCurriculumSchedule(AdminCurriculumEntry entry)
        {
            Execute(@"UPDATE cc SET RecommendedTerm=@Term,PrecedingCourseID=@Preceding
                    FROM dbo.CurriculumCourse cc JOIN dbo.Curriculum cu ON cu.CurriculumID=cc.CurriculumID
                    WHERE cu.SpecializationID=@Spec AND cc.CourseID=@Course",
                Int("@Term",entry.RecommendedTerm),Int("@Preceding",entry.PrecedingCourseId),
                Int("@Spec",entry.SpecializationId),Int("@Course",entry.CourseId));
        }

        internal void ClearCurriculumPreceding(int specId, int courseId)
        {
            Execute(@"UPDATE cc SET PrecedingCourseID=NULL
                    FROM dbo.CurriculumCourse cc JOIN dbo.Curriculum cu ON cu.CurriculumID=cc.CurriculumID
                    WHERE cu.SpecializationID=@Spec AND cc.CourseID=@Course",
                Int("@Spec",specId),Int("@Course",courseId));
        }

        internal void EnsureCurriculumCourse(int specId, int courseId)
        {
            int curriculumId = EnsureCurriculum(specId);
            Execute(@"IF NOT EXISTS(SELECT 1 FROM dbo.CurriculumCourse WHERE CurriculumID=@Curriculum AND CourseID=@Course)
                      INSERT dbo.CurriculumCourse(CurriculumID,CourseID) VALUES(@Curriculum,@Course)",
                Int("@Curriculum",curriculumId),Int("@Course",courseId));
        }

        internal void SaveCurriculumEntry(AdminCurriculumEntry entry)
        {
            EnsureCurriculumCourse(entry.SpecializationId,entry.CourseId);
            if (HasCurriculumFields())
            {
                Execute(@"UPDATE cc SET RequirementCategory=@Category,RecommendedTerm=@Term,PrecedingCourseID=@Preceding
                          FROM dbo.CurriculumCourse cc JOIN dbo.Curriculum cu ON cu.CurriculumID=cc.CurriculumID
                          WHERE cu.SpecializationID=@Spec AND cc.CourseID=@Course",
                    Text("@Category",entry.Category.ToString(),40),Int("@Term",entry.RecommendedTerm),
                    Int("@Preceding",entry.PrecedingCourseId),Int("@Spec",entry.SpecializationId),Int("@Course",entry.CourseId));
            }
            if (entry.Category==CourseCategory.Specialized) AddTrackLink(entry.SpecializationId,entry.CourseId);
            else if (entry.Category==CourseCategory.Core) RemoveTrackLink(entry.SpecializationId,entry.CourseId);
            // An elective can be track-specific or shared; do not silently change its existing track link.
        }

        internal bool RemoveCurriculumEntry(int specId, int courseId)
        {
            RemoveTrackLink(specId,courseId);
            return Execute(@"DELETE cc FROM dbo.CurriculumCourse cc JOIN dbo.Curriculum cu ON cu.CurriculumID=cc.CurriculumID
                             WHERE cu.SpecializationID=@Spec AND cc.CourseID=@Course",Int("@Spec",specId),Int("@Course",courseId))==1;
        }

        internal bool DeleteCurriculum(int specId)
        {
            if (HasCurriculumFields())
                Execute(@"UPDATE cc SET PrecedingCourseID=NULL FROM dbo.CurriculumCourse cc
                          JOIN dbo.Curriculum cu ON cu.CurriculumID=cc.CurriculumID WHERE cu.SpecializationID=@Spec",Int("@Spec",specId));
            Execute("DELETE dbo.SpecializationCourse WHERE SpecializationID=@Spec",Int("@Spec",specId));
            Execute("DELETE cc FROM dbo.CurriculumCourse cc JOIN dbo.Curriculum cu ON cu.CurriculumID=cc.CurriculumID WHERE cu.SpecializationID=@Spec",Int("@Spec",specId));
            return Execute("DELETE dbo.Curriculum WHERE SpecializationID=@Spec",Int("@Spec",specId))==1;
        }
    }
}
