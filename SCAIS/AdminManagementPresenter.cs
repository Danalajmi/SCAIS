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
                    :"The database operation failed. Check the LocalDB connection and try again.";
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
                            !Confirm(form,"Remove the unchecked track-specific curriculum memberships? Shared course entries in other tracks will remain."))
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
                    if (!Confirm(form,"Remove the selected course? Courses referenced by other records cannot be removed.")) return;
                    if (!service.DeleteCourse(id)) throw new InvalidOperationException("The course no longer exists.");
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
                            details.Offering.IsAvailable?"Published":"Unpublished");
                    }
                    else
                    {
                        AdminDashboardData planning=ReadCached("planning-semester",service.GetPlanningSemester);
                        form.SetOfferingEditor(null,planning==null?"":planning.AcademicYear,
                            planning==null?(int?)null:planning.SemesterId,"Published");
                    }
                });
            };

            form.OfferingSaveRequested+=delegate
            {
                Run(form,()=>
                {
                    if (String.IsNullOrWhiteSpace(form.AvailabilityText))
                        throw new ArgumentException("Select the offering availability.");
                    CourseOffering offering=new CourseOffering {OfferingId=form.EditingOfferingId??0,
                        CourseId=RequireId(form.OfferingCourseId,"a course"),SemesterId=RequireId(form.OfferingSemesterId,"a semester"),
                        IsAvailable=form.AvailabilityText=="Published"};
                    string semester=form.OfferingSemesterText+" · "+form.AcademicYearText;
                    if (offering.OfferingId > 0) service.UpdateOffering(offering);
                    else service.CreateOffering(new Course { CourseId = offering.CourseId, m_CourseOffering = offering },
                        new Semester { SemesterId = offering.SemesterId });
                    form.ShowOfferingSaved(semester,offering.IsAvailable);
                    Changed();
                });
            };

            form.OfferingDeleteRequested+=delegate
            {
                Run(form,()=>
                {
                    int id=RequireId(form.SelectedOfferingId,"an offering");
                    if (!Confirm(form,"Remove this semester offering? Offerings referenced by a plan or enrollment cannot be removed.")) return;
                    if (!service.DeleteOffering(id)) throw new InvalidOperationException("The offering no longer exists.");
                    Changed();
                    form.BindOfferings(ReadCached("offerings",service.GetOfferings));
                });
            };
        }

        private void RefreshCatalog(ManageCoursesForm form)
        {
            form.BindCatalog(ReadCached("catalog",() =>
            {
                AdminDashboardData planning=ReadCached("planning-semester",service.GetPlanningSemester);
                return service.GetCourseCatalog(planning==null?(int?)null:planning.SemesterId);
            }));
        }

        internal void Connect(ManageSpecializationsForm form)
        {
            form.SpecializationsDisplayed+=delegate { Run(form,()=>form.BindSpecializations(ReadCached("specializations",service.GetSpecializations))); };
            form.AddTrackRequested+=delegate { Run(form,()=>EditTrack(form,null)); };
            form.EditTrackRequested+=delegate { Run(form,()=>EditTrack(form,RequireId(form.SelectedSpecializationId,"a specialization"))); };
            form.RemoveTrackRequested+=delegate
            {
                Run(form,()=>
                {
                    int id=RequireId(form.SelectedSpecializationId,"a specialization");
                    if (!Confirm(form,"Remove this specialization? A track with students or curriculum entries cannot be removed.")) return;
                    if (!service.DeleteSpecialization(id)) throw new InvalidOperationException("The specialization no longer exists.");
                    Changed();
                    form.ShowSpecializations();
                });
            };

            form.CurriculumViewRequested+=delegate { Run(form,()=>LoadCurriculum(form)); };
            form.CurriculumEditorRequested+=delegate
            {
                Run(form,()=>
                {
                    form.BindSpecializationChoices(Choices(ReadCached("track-choices",service.GetSpecializationChoices)));
                    form.BindCourseChoices(Choices(ReadCached("course-choices",service.GetCourseChoices)));
                    form.SetSchedulingSupport(service.SupportsCurriculumScheduling());
                    form.SetCurriculumEditor(form.ActiveSpecializationId,null,"","Not specified",null);
                    RefreshCurriculumEntry(form);
                });
            };

            form.CurriculumSelectionChanged+=delegate { Run(form,()=>RefreshCurriculumEntry(form)); };
            form.CurriculumSaveRequested+=delegate
            {
                Run(form,()=>
                {
                    int specializationId=RequireId(form.CurriculumSpecializationId,"a specialization");
                    int courseId=RequireId(form.CurriculumCourseId,"a course");
                    Specialization specialization=service.GetSpecialization(specializationId);
                    if (specialization==null) throw new InvalidOperationException("The specialization no longer exists.");
                    AdminCurriculumEntry entry=new AdminCurriculumEntry {SpecializationId=specializationId,CourseId=courseId,
                        Category=ParseCategory(form.RequirementCategoryText),RecommendedTerm=ParseTerm(form.RecommendedTermText),
                        PrecedingCourseId=form.PrecedingCourseId};
                    service.SaveCurriculumEntry(entry);
                    form.ShowCurriculumSaved(specializationId,specialization.Name);
                    Changed();
                });
            };

            form.CurriculumRemoveRequested+=delegate
            {
                Run(form,()=>
                {
                    int specializationId=RequireId(form.CurriculumSpecializationId,"a specialization");
                    int courseId=RequireId(form.CurriculumCourseId,"a course");
                    if (!Confirm(form,"Remove this course from the selected curriculum? The catalog course will remain.")) return;
                    if (!service.RemoveCurriculumEntry(specializationId,courseId))
                        throw new InvalidOperationException("This course is not currently in that curriculum.");
                    Changed();
                    form.ReturnToCurriculum(specializationId);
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
                if (id.HasValue) service.UpdateSpecialization(track);
                else service.CreateSpecialization(track);
            }
            Changed();
            form.ShowSpecializations();
        }

        private void RefreshCurriculumEntry(ManageSpecializationsForm form)
        {
            int? specializationId=form.CurriculumSpecializationId;
            int? courseId=form.CurriculumCourseId;
            List<AdminCurriculumEntry> entries=specializationId.HasValue
                ?ReadCached("curriculum:"+specializationId.Value,()=>service.GetCurriculumEntries(specializationId.Value)):new List<AdminCurriculumEntry>();
            form.BindPrecedingChoices(entries.Where(e=>e.CourseId!=courseId)
                .Select(e=>new AdminLookupItem(e.CourseId,e.CourseDisplay)));
            AdminCurriculumEntry entry=entries.FirstOrDefault(e=>e.CourseId==courseId);
            if (entry!=null)
            {
                form.SetCurriculumEditor(specializationId,courseId,entry.Category.ToString(),
                    entry.RecommendedTerm.HasValue?"Semester "+entry.RecommendedTerm.Value:"Not specified",entry.PrecedingCourseId);
            }
            else
            {
                Course course=courseId.HasValue?service.GetCourse(courseId.Value):null;
                form.SetCurriculumEditor(specializationId,courseId,course==null?"":course.Category.ToString(),"Not specified",null);
            }
        }

        private static int? ParseTerm(string value)
        {
            if (String.IsNullOrWhiteSpace(value) || value=="Not specified") return null;
            int term;
            if (value.StartsWith("Semester ",StringComparison.Ordinal) && Int32.TryParse(value.Substring(9),out term))
                return term;
            throw new ArgumentException("Select a valid recommended term.");
        }

        private void LoadCurriculum(ManageSpecializationsForm form)
        {
            int id=RequireId(form.ActiveSpecializationId,"a specialization");
            Specialization specialization=service.GetSpecialization(id);
            if (specialization==null) throw new InvalidOperationException("The specialization no longer exists.");
            List<AdminCurriculumEntry> entries=ReadCached("curriculum:"+id,()=>service.GetCurriculumEntries(id));
            Dictionary<int,AdminCurriculumEntry> byId=entries.ToDictionary(e=>e.CourseId);
            Dictionary<int,int> levels=new Dictionary<int,int>();
            foreach (AdminCurriculumEntry entry in entries)
                SuggestedLevel(entry,byId,levels,new HashSet<int>());

            List<AdminCurriculumEntry> ordered=entries.OrderBy(e=>e.RecommendedTerm??levels[e.CourseId])
                .ThenBy(e=>levels[e.CourseId]).ThenBy(e=>e.CourseDisplay).ToList();
            List<CurriculumDisplayItem> cards=new List<CurriculumDisplayItem>();
            int? previous=null;
            foreach (AdminCurriculumEntry entry in ordered)
            {
                bool linked=previous.HasValue && (entry.PrecedingCourseId==previous || entry.PrerequisiteIds.Contains(previous.Value));
                // A dependency depth is not an academic semester. Only saved values
                // are allowed to be displayed as study semesters.
                string term=entry.RecommendedTerm.HasValue?"Study semester "+entry.RecommendedTerm.Value:
                    "Suggested step "+levels[entry.CourseId];
                cards.Add(new CurriculumDisplayItem(term,entry.CourseDisplay,
                    entry.Category+" · "+entry.DependencyText,linked));
                previous=entry.CourseId;
            }
            form.RenderCurriculum(specialization.Name,cards);
        }

        // Untimed legacy rows get a display-only suggestion from prerequisite depth,
        // not a fabricated database value. Explicitly saved terms always take precedence.
        private static int SuggestedLevel(AdminCurriculumEntry entry,Dictionary<int,AdminCurriculumEntry> byId,
            Dictionary<int,int> levels,HashSet<int> visiting)
        {
            int level;
            if (levels.TryGetValue(entry.CourseId,out level)) return level;
            if (!visiting.Add(entry.CourseId)) return 1; // tolerate an old invalid graph in the read view
            level=1;
            List<int> dependencies=new List<int>(entry.PrerequisiteIds);
            if (entry.PrecedingCourseId.HasValue) dependencies.Add(entry.PrecedingCourseId.Value);
            foreach (int id in dependencies.Distinct())
            {
                AdminCurriculumEntry prior;
                if (byId.TryGetValue(id,out prior))
                    level=Math.Max(level,(prior.RecommendedTerm??SuggestedLevel(prior,byId,levels,visiting))+1);
            }
            visiting.Remove(entry.CourseId);
            levels[entry.CourseId]=level;
            return level;
        }
    }
}
