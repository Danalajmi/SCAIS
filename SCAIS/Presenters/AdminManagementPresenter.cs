using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace SCAIS
{
    /// <summary>
    /// Connects the administration forms to the service. Forms collect/display values;
    /// persistence and validation remain outside the presentation layer.
    /// </summary>
    internal sealed class AdminManagementPresenter
    {
        private readonly AdminstrationService service;
        private readonly Action dataChanged;

        // Navigation and lookup lists are read-only snapshots. Expire them quickly and
        // discard all snapshots after a successful write, so saved data is never hidden.
        private sealed class ReadSnapshot
        {
            internal object Value;
            internal DateTime LoadedAt;
        }

        private readonly Dictionary<string, ReadSnapshot> readCache =
            new Dictionary<string, ReadSnapshot>();
        private static readonly TimeSpan SnapshotLifetime = TimeSpan.FromSeconds(15);

        private T ReadCached<T>(string key, Func<T> load)
        {
            ReadSnapshot snapshot;
            if (readCache.TryGetValue(key, out snapshot) &&
                DateTime.UtcNow - snapshot.LoadedAt < SnapshotLifetime)
                return (T)snapshot.Value;

            T value = load();
            readCache[key] = new ReadSnapshot { Value = value, LoadedAt = DateTime.UtcNow };
            return value;
        }

        internal void InvalidateReadCache()
        {
            readCache.Clear();
        }

        internal void RememberPlanningSemester(AdminDashboardData data)
        {
            readCache["planning-semester"] = new ReadSnapshot
            {
                Value = data.SemesterId > 0 ? data : null,
                LoadedAt = DateTime.UtcNow
            };
        }

        internal AdminManagementPresenter(AdminstrationService service,Action dataChanged)
        {
            this.service=service;
            this.dataChanged=dataChanged;
        }

        private static IWin32Window Owner(Form form) { return form.TopLevelControl ?? (Control)form; }

        private static void Run(Form form,Action action)
        {
            Stopwatch timer = Stopwatch.StartNew();
            try { action(); }
            catch (ArgumentException ex) { MessageBox.Show(Owner(form),ex.Message,"Check your input",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
            catch (InvalidOperationException ex) { MessageBox.Show(Owner(form),ex.Message,"SCAIS",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex);
                string message=ex.Number==547
                    ?"This record is still referenced by other data. Resolve the dependencies before removing or changing it."
                    :ex.Number==2601 || ex.Number==2627
                    ?"That record conflicts with an existing unique value. Refresh the list and try again."
                    :ex.Number==-2
                    ?"SQL Server did not complete the operation in time. Check for another open query or database transaction."
                    :ex.Number==50001
                    ?ex.Message
                    :"The database operation failed. Check the SQL error number and Debug output for the cause.";
                MessageBox.Show(Owner(form),message+Environment.NewLine+"SQL error "+ex.Number+
                    ". See Visual Studio Output (Debug) for details.","Database operation",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            finally
            {
                Debug.WriteLine("Admin operation on "+form.Name+": "+timer.ElapsedMilliseconds+" ms");
            }
        }

        private static bool Confirm(Form form,string description)
        {
            return MessageBox.Show(Owner(form),description,"Confirm removal",MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
        }

        private static int RequireId(int? id,string name)
        {
            if (!id.HasValue || id.Value<=0) throw new ArgumentException("Select "+name+".");
            return id.Value;
        }

        private static CourseCategory ParseCategory(string value)
        {
            CourseCategory category;
            if (!Enum.TryParse(value,true,out category) || !Enum.IsDefined(typeof(CourseCategory),category))
                throw new ArgumentException("Select a valid course category.");
            return category;
        }

        private static List<AdminLookupItem> Choices(DataTable table)
        {
            return table.Rows.Cast<DataRow>().Select(r=>new AdminLookupItem(Convert.ToInt32(r["ID"]),Convert.ToString(r["Display"]))).ToList();
        }

        private void Changed()
        {
            InvalidateReadCache();
            if (dataChanged!=null) dataChanged();
        }

        internal void Connect(ManageCoursesForm form)
        {
            form.SectionChanged+=delegate
            {
                if (form.CurrentPage=="pageCatalog") Run(form,()=>RefreshCatalog(form));
                else if (form.CurrentPage=="pageOfferings") Run(form,()=>form.BindOfferings(ReadCached("offerings",service.GetOfferings)));
            };

            form.CourseEditorRequested+=delegate
            {
                Run(form,()=>
                {
                    form.BindCourseChoices(Choices(ReadCached("course-choices",service.GetCourseChoices)));
                    form.BindSpecializationChoices(Choices(ReadCached("track-choices",service.GetSpecializationChoices)));
                    if (!form.EditingCourseId.HasValue)
                    {
                        form.SetCourseEditor("","",3,null,"Core","",null,null);
                        return;
                    }
                    AdminCourseDetails data=service.GetCourseDetails(form.EditingCourseId.Value);
                    if (data==null) throw new InvalidOperationException("The selected course no longer exists.");
                    form.SetCourseEditor(data.Course.CourseCode,data.Course.Title,data.Course.CreditHours,
                        data.SpecializationIds,data.Course.Category.ToString(),data.Course.Description,
                        data.PrerequisiteIds,data.CorequisiteIds);
                });
            };

            form.CourseSaveRequested+=delegate
            {
                Run(form,()=>
                {
                    Course course=new Course { CourseId=form.EditingCourseId??0,CourseCode=form.CourseCodeText,
                        Title=form.CourseTitleText,CreditHours=form.CreditHours,Description=form.CourseDescriptionText,
                        Category=ParseCategory(form.CourseCategoryText) };
                    if (form.EditingCourseId.HasValue)
                    {
                        AdminCourseDetails existing = service.GetCourseDetails(form.EditingCourseId.Value);
                        if (existing == null) throw new InvalidOperationException("The course no longer exists.");
                        if (existing.SpecializationIds.Except(form.CourseSpecializationIds).Any() &&
                            !Confirm(form,"Remove the unchecked catalog track links? Existing scheduled courses must be removed from the curriculum first."))
                            return;
                    }
                    course.PrerequisiteIds = form.PrerequisiteIds;
                    course.CorequisiteIds = form.CorequisiteIds;
                    course.SpecializationIds = form.CourseSpecializationIds;
                    if (form.EditingCourseId.HasValue) service.UpdateCourse(course);
                    else service.CreateCourse(course);
                    form.ShowCourseSaved(course.CourseCode+" - "+course.Title);
                    Changed();
                });
            };

            form.CourseDeleteRequested+=delegate
            {
                Run(form,()=>
                {
                    int id=RequireId(form.SelectedCourseId,"a course");
                    AdminDeletionImpact impact=service.PreviewCourseDeletion(id);
                    if (!AdminManagementUi.ConfirmDeletion(Owner(form),impact)) return;
                    if (!service.DeleteCourse(id,impact)) throw new InvalidOperationException("The course no longer exists.");
                    Changed();
                    RefreshCatalog(form);
                });
            };

            form.AcademicYearChanged+=delegate
            {
                Run(form,()=>form.BindSemesterChoices(String.IsNullOrWhiteSpace(form.AcademicYearText)
                    ?new List<AdminLookupItem>():Choices(ReadCached("semesters:"+form.AcademicYearText,()=>service.GetSemesterChoices(form.AcademicYearText)))));
            };

            form.OfferingEditorRequested+=delegate
            {
                Run(form,()=>
                {
                    form.BindCourseChoices(Choices(ReadCached("course-choices",service.GetCourseChoices)));
                    form.BindAcademicYears(ReadCached("academic-years",service.GetAcademicYears).Rows.Cast<DataRow>().Select(r=>Convert.ToString(r["AcademicYear"])));
                    if (form.EditingOfferingId.HasValue)
                    {
                        AdminOfferingDetails details=service.GetOffering(form.EditingOfferingId.Value);
                        if (details==null) throw new InvalidOperationException("The selected offering no longer exists.");
                        form.SetOfferingEditor(details.Offering.CourseId,details.AcademicYear,details.Offering.SemesterId,
                            details.Offering.IsAvailable);
                    }
                    else
                    {
                        AdminDashboardData planning=ReadCached("planning-semester",service.GetPlanningSemester);
                        form.SetOfferingEditor(null,planning==null?"":planning.AcademicYear,
                            planning==null?(int?)null:planning.SemesterId,true);
                    }
                });
            };

            form.OfferingSaveRequested+=delegate
            {
                Run(form,()=>
                {
                    CourseOffering offering=new CourseOffering {OfferingId=form.EditingOfferingId??0,
                        CourseId=RequireId(form.OfferingCourseId,"a course"),SemesterId=RequireId(form.OfferingSemesterId,"a semester")};
                    string semester=form.OfferingSemesterText+" · "+form.AcademicYearText;
                    if (offering.OfferingId > 0)
                    {
                        AdminOfferingDetails previous=service.GetOffering(offering.OfferingId);
                        if (previous==null) throw new InvalidOperationException("The selected offering no longer exists.");
                        bool moved = previous.Offering.CourseId != offering.CourseId ||
                            previous.Offering.SemesterId != offering.SemesterId;
                        if (moved)
                        {
                            AdminDeletionImpact impact = service.PreviewOfferingMove(offering);
                            if (!AdminManagementUi.ConfirmOfferingMove(Owner(form), impact)) return;
                            service.SaveOffering(offering, impact);
                        }
                        else service.UpdateOffering(offering);
                    }
                    else service.CreateOffering(new Course { CourseId = offering.CourseId, m_CourseOffering = offering },
                        new Semester { SemesterId = offering.SemesterId });
                    form.ShowOfferingSaved(semester);
                    Changed();
                });
            };

            form.OfferingDeleteRequested+=delegate
            {
                Run(form,()=>
                {
                    int id=RequireId(form.SelectedOfferingId,"an offering");
                    AdminDeletionImpact impact=service.PreviewOfferingDeletion(id);
                    if (!AdminManagementUi.ConfirmDeletion(Owner(form),impact)) return;
                    if (!service.DeleteOffering(id,impact)) throw new InvalidOperationException("The offering no longer exists.");
                    Changed();
                    form.BindOfferings(ReadCached("offerings",service.GetOfferings));
                });
            };
        }

        private void RefreshCatalog(ManageCoursesForm form)
        {
            // The catalog covers all semesters, including newly published future offerings.
            form.BindCatalog(ReadCached("catalog",()=>service.GetCourseCatalog(null)));
        }

        internal void Connect(ManageSpecializationsForm form)
        {
            form.SpecializationsDisplayed+=delegate { Run(form,()=>form.BindSpecializations(ReadCached("specializations",service.GetSpecializations))); };
            form.AddTrackRequested+=delegate { Run(form,()=>EditTrack(form,null)); };
            form.EditTrackRequested+=delegate { Run(form,()=>EditTrack(form,RequireId(form.ActiveSpecializationId ?? form.SelectedSpecializationId,"a specialization"))); };
            form.RemoveTrackRequested+=delegate
            {
                Run(form,()=>
                {
                    int id=RequireId(form.SelectedSpecializationId,"a specialization");
                    AdminDeletionImpact impact=service.PreviewSpecializationDeletion(id);
                    if (!AdminManagementUi.ConfirmDeletion(Owner(form),impact)) return;
                    if (!service.DeleteSpecialization(id,impact)) throw new InvalidOperationException("The specialization no longer exists.");
                    Changed();
                    form.ShowSpecializations();
                });
            };

            form.CurriculumViewRequested+=delegate { Run(form,()=>LoadCurriculum(form)); };
            form.AddYearRequested+=delegate
            {
                Run(form,() =>
                {
                    int id=RequireId(form.ActiveSpecializationId,"a specialization");
                    service.AddCurriculumYear(id);
                    Changed();
                    LoadCurriculum(form);
                });
            };
            form.RemoveYearRequested+=delegate
            {
                Run(form,() =>
                {
                    int id=RequireId(form.ActiveSpecializationId,"a specialization");
                    AdminCurriculumPlan saved=service.DeleteCurriculumYear(id,form.YearToRemove);
                    Changed();
                    form.SetPlan(saved);
                });
            };
            form.CurriculumSaveRequested+=delegate
            {
                Run(form,() =>
                {
                    int id=RequireId(form.ActiveSpecializationId,"a specialization");
                    AdminCurriculumPlan saved=service.SaveCurriculumPlan(id,form.OriginalEntries,
                        form.StagedEntries,form.CurriculumDurationYears);
                    Changed();
                    form.SetPlan(saved);
                    MessageBox.Show(Owner(form),"Curriculum saved.","SCAIS",MessageBoxButtons.OK,MessageBoxIcon.Information);
                });
            };
        }

        private void EditTrack(ManageSpecializationsForm form,int? id)
        {
            Specialization track=id.HasValue?service.GetSpecialization(id.Value):null;
            if (id.HasValue && track==null) throw new InvalidOperationException("The specialization no longer exists.");
            using (AdminSpecializationDialog dialog=new AdminSpecializationDialog(track))
            {
                if (dialog.ShowDialog(Owner(form))!=DialogResult.OK) return;
                if (track==null) track=new Specialization();
                track.Name=dialog.TrackName;
                track.Description=dialog.TrackDescription;
                bool saved=id.HasValue ? service.UpdateSpecialization(track) : service.CreateSpecialization(track);
                if (!saved) throw new InvalidOperationException("The specialization could not be saved.");
            }
            Changed();
            if (form.ActiveSpecializationId.HasValue) LoadCurriculum(form);
            else form.ShowSpecializations();
        }

        private void LoadCurriculum(ManageSpecializationsForm form)
        {
            int id=RequireId(form.ActiveSpecializationId,"a specialization");
            // Always load a fresh editing snapshot; a save checks it again inside the transaction.
            form.SetPlan(service.GetCurriculumPlan(id));
        }
    }
}
