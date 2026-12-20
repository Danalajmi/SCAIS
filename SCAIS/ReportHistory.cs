using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace SCAIS
{
    internal static class ReportHistory
    {
        private static SqlConnection Open()
        {
            var connection = new SqlConnection(Properties.Settings.Default.SCAISConnectionString);
            connection.Open();
            return connection;
        }

        internal static DataTable Recent(int student)
        {
            return RecentCore(student, null);
        }

        internal static DataTable RecentForAdviser(int student, int adviser)
        {
            if (adviser <= 0) throw new ArgumentOutOfRangeException("adviser");
            return RecentCore(student, adviser);
        }

        private static DataTable RecentCore(int student, int? adviser)
        {
            const string sql = @"SELECT TOP (2) r.ReportID, r.GeneratedDate,
                CASE WHEN a.ReportID IS NOT NULL THEN 'Advising' ELSE 'Progress' END AS Kind
                FROM dbo.Report r
                LEFT JOIN dbo.CourseAdvisingReport a ON r.ReportID=a.ReportID
                LEFT JOIN dbo.ProgressReport p ON r.ReportID=p.ReportID
                WHERE r.StudentID=@student
                  AND (a.ReportID IS NOT NULL OR p.ReportID IS NOT NULL)
                  AND (@adviser IS NULL OR EXISTS
                      (SELECT 1 FROM dbo.Student s
                       WHERE s.StudentID=r.StudentID AND s.AdviserID=@adviser))
                ORDER BY r.GeneratedDate DESC,r.ReportID DESC";
            using (var db = Open())
            using (var cmd = new SqlCommand(sql,db))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@student",SqlDbType.Int).Value=student;
                cmd.Parameters.Add("@adviser",SqlDbType.Int).Value=(object)adviser ?? DBNull.Value;
                var result=new DataTable();
                adapter.Fill(result);
                return result;
            }
        }

        internal static void Save(int student, ReportSnapshot report)
        {
            SaveCore(student,report,null);
        }

        internal static void SaveForAdviser(int student,int adviser,ReportSnapshot report)
        {
            if (report.Adviser != adviser) throw new InvalidOperationException("Adviser mismatch.");
            SaveCore(student,report,adviser);
        }

        private static void SaveCore(int student,ReportSnapshot report,int? assigned)
        {
            if (report.Student != student) throw new InvalidOperationException("Student mismatch.");
            bool advising = report.Kind=="Advising";
            using (var db=Open())
            using (var tx=db.BeginTransaction())
            using (var cmd=db.CreateCommand())
            {
                cmd.Transaction=tx;
                // ReportID is not an identity. Serialize allocation through commit.
                cmd.CommandText=@"DECLARE @id int;
                    SELECT @id=ISNULL(MAX(ReportID),0)+1 FROM dbo.Report WITH (UPDLOCK,HOLDLOCK);
                    INSERT dbo.Report(ReportID,StudentID,AdviserID,GeneratedDate,SnapshotXml)
                    SELECT @id,StudentID,COALESCE(@adviser,AdviserID),GETDATE(),@xml
                    FROM dbo.Student WITH (HOLDLOCK) WHERE StudentID=@student AND (@assigned IS NULL OR AdviserID=@assigned) AND COALESCE(@adviser,AdviserID) IS NOT NULL;
                    IF @@ROWCOUNT=0 THROW 50001,'Student or assigned adviser missing.',1;
                    SELECT @id;";
                cmd.Parameters.Add("@student",SqlDbType.Int).Value=student;
                cmd.Parameters.Add("@assigned",SqlDbType.Int).Value=(object)assigned ?? DBNull.Value;
                cmd.Parameters.Add("@xml",SqlDbType.NVarChar,-1).Value=report.Content;
                cmd.Parameters.Add("@adviser",SqlDbType.Int).Value=(object)report.Adviser ?? DBNull.Value;
                int id=Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@id",SqlDbType.Int).Value=id;
                if (advising)
                {
                    cmd.CommandText="INSERT dbo.CourseAdvisingReport(ReportID,AdvisingNotes) VALUES(@id,@notes)";
                    cmd.Parameters.Add("@notes",SqlDbType.VarChar,2000).Value=(object)report.Notes ?? DBNull.Value;
                }
                else
                {
                    cmd.CommandText="INSERT dbo.ProgressReport(ReportID,ProgressSummary) VALUES(@id,@summary)";
                    cmd.Parameters.Add("@summary",SqlDbType.Int).Value=(object)report.Percent ?? DBNull.Value;
                }
                cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@id",SqlDbType.Int).Value=id;
                cmd.Parameters.Add("@course",SqlDbType.Int);
                if (advising)
                {
                    cmd.CommandText=@"INSERT dbo.AdvisingReportCourse(ReportID,CourseID,IsEligible,IsRecommended)
                        VALUES(@id,@course,@eligible,@recommended)";
                    cmd.Parameters.Add("@eligible",SqlDbType.Bit);
                    cmd.Parameters.Add("@recommended",SqlDbType.Bit);
                }
                else
                {
                    cmd.CommandText=@"INSERT dbo.ProgressReportCourse(ReportID,CourseID,ProgressStatus)
                        VALUES(@id,@course,@status)";
                    cmd.Parameters.Add("@status",SqlDbType.VarChar,30);
                }
                var seen=new HashSet<int>();
                using (var courses=report.Courses())
                foreach (DataRow row in courses.Rows)
                {
                    int course;
                    if (!int.TryParse(row["CourseID"].ToString(),out course) || !seen.Add(course)) continue;
                    cmd.Parameters["@course"].Value=course;
                    string status=row["Status"].ToString();
                    if (advising)
                    {
                        cmd.Parameters["@eligible"].Value=status=="Eligible" || status=="Planned";
                        cmd.Parameters["@recommended"].Value=status=="Eligible";
                    }
                    else cmd.Parameters["@status"].Value=status;
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
        }

        internal static ReportSnapshot Load(int student,int id)
        {
            return LoadCore(student, id, null);
        }

        internal static ReportSnapshot LoadForAdviser(
            int student,
            int id,
            int adviser)
        {
            if (adviser <= 0) throw new ArgumentOutOfRangeException("adviser");
            return LoadCore(student, id, adviser);
        }

        private static ReportSnapshot LoadCore(
            int student,
            int id,
            int? adviser)
        {
            const string sql=@"SELECT r.SnapshotXml, r.GeneratedDate, a.AdvisingNotes,
                    CASE WHEN a.ReportID IS NOT NULL THEN 'Advising' ELSE 'Progress' END AS Kind
                FROM dbo.Report r
                LEFT JOIN dbo.CourseAdvisingReport a ON r.ReportID=a.ReportID
                LEFT JOIN dbo.ProgressReport p ON r.ReportID=p.ReportID
                WHERE r.StudentID=@student AND r.ReportID=@id
                  AND (a.ReportID IS NOT NULL OR p.ReportID IS NOT NULL)
                  AND (@adviser IS NULL OR EXISTS
                      (SELECT 1 FROM dbo.Student s
                       WHERE s.StudentID=r.StudentID AND s.AdviserID=@adviser))";
            using (var db=Open())
            using (var cmd=new SqlCommand(sql,db))
            {
                cmd.Parameters.Add("@student",SqlDbType.Int).Value=student;
                cmd.Parameters.Add("@id",SqlDbType.Int).Value=id;
                cmd.Parameters.Add("@adviser",SqlDbType.Int).Value=(object)adviser ?? DBNull.Value;
                string kind, notes;
                using (var reader=cmd.ExecuteReader())
                {
                    if (!reader.Read()) throw new InvalidOperationException("Report unavailable.");
                    kind=(string)reader["Kind"];
                    if (reader["SnapshotXml"]!=DBNull.Value)
                        return new ReportSnapshot((string)reader["SnapshotXml"],student,kind);
                    notes=reader["AdvisingNotes"].ToString();
                }
                var saved=new ReportSnapshot(student,kind);
                saved.Set("Subtitle","Student "+student+" · Earlier report #"+id+" · Current course catalog details");
                if (kind=="Advising")
                {
                    saved.Set("Advice",notes.Length==0?"No saved notes.":notes);
                    saved.Set("Term","ACADEMIC ADVISING");
                    saved.Set("Prepared","Academic totals were not saved with this report.");
                    foreach (string key in new[]{"Semester","Credits","Gpa","Completion"}) saved.Set(key,"—");
                }
                cmd.CommandText=(kind=="Advising" ?
                  @"SELECT c.CourseID,c.CourseCode,c.Title,c.CreditHours,
                    CASE WHEN x.IsEligible=0 THEN 'Unavailable' WHEN x.IsRecommended=1 THEN 'Recommended'
                    WHEN x.IsEligible=1 THEN 'Eligible' ELSE '—' END AS State FROM dbo.AdvisingReportCourse x " :
                  @"SELECT c.CourseID,c.CourseCode,c.Title,c.CreditHours,x.ProgressStatus AS State
                    FROM dbo.ProgressReportCourse x ")+
                  @"JOIN dbo.Course c ON c.CourseID=x.CourseID JOIN dbo.Report r ON x.ReportID=r.ReportID
                    WHERE x.ReportID=@id AND r.StudentID=@student ORDER BY c.CourseCode";
                using (var reader=cmd.ExecuteReader())
                while (reader.Read()) saved.Add(reader[0].ToString(),reader[1].ToString(),reader[2].ToString(),
                    reader[4].ToString(),"—",reader[3].ToString());
                if (kind=="Advising" && !saved.HasRows) saved.Add("","","","No saved courses.","","");
                return saved;
            }
        }
    }
}
