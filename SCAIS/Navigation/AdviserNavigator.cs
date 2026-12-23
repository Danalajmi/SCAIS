using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SCAIS
{
    /// <summary>Data that must survive a round trip from review to recommendations or editing.</summary>
    internal sealed class PlanReviewDraft
    {
        internal int PlanId, StudentId;
        internal string Details, Remarks;
        internal DataTable Courses;
        internal bool Recommend;
        internal readonly List<int> Selected = new List<int>();
        internal readonly Dictionary<int, decimal> Credits = new Dictionary<int, decimal>();
    }

    /// <summary>Owns the adviser session so page changes never leave a hidden dashboard or editor.</summary>
    internal sealed class AdviserNavigator
    {
        private readonly int adviserId, semesterId;
        private readonly string name;
        private readonly CoursePlanService planner;
        private readonly AdvisingService advising;
        private bool approvalRecorded;

        /// <summary>Shares the signed-in adviser’s services across review pages.</summary>
        internal AdviserNavigator(int adviserId, string name, int semesterId)
        {
            this.adviserId = adviserId;
            this.name = name;
            this.semesterId = semesterId;
            planner = new CoursePlanService(adviserId, semesterId);
            advising = new AdvisingService(semesterId);
        }

        /// <summary>The observer survives page disposal. The next dashboard reloads the committed data.</summary>
        internal async Task Run(ApplicationWindow window)
        {
            var observer = new AdviserDashboard { m_Adviser = new Adviser { AdviserId = adviserId }, m_CoursePlanService = planner,
                RefreshDashboardAction = delegate { approvalRecorded = planner.GetState() == PlanStatus.Approved; } };
            planner.Attach(observer);
            try
            {
                while (true)
                {
                    int plan;
                    AdviserAdviseeAction action;
                    using (var dashboard = new AdviserDashboardForm(adviserId, name, semesterId))
                    {
                        dashboard.ApprovalRecorded = approvalRecorded;
                        approvalRecorded = false;
                        await window.ShowPage(dashboard);
                        if (!dashboard.OpenReview) return;
                        plan = dashboard.RequestedPlan;
                        action = dashboard.RequestedAction;
                    }
                    if (await ReviewAdvisees(window, plan, action) == AdviserNavigationTarget.SignOut) return;
                }
            }
            finally { planner.Detach(observer); }
        }

        /// <summary>Restores remarks only when returning to the same plan from its academic record.</summary>
        private async Task<AdviserNavigationTarget> ReviewAdvisees(ApplicationWindow window, int plan, AdviserAdviseeAction action)
        {
            int student = 0, draftPlan = 0;
            string remarks = null;
            bool record = false;
            while (true)
            {
                AdviserNavigationTarget target;
                if (plan > 0)
                {
                    PlanReviewDraft edit;
                    int recordId, approvedStudent;
                    using (var page = new ReviewCoursePlanForm(plan, planner))
                    {
                        if (draftPlan == plan && remarks != null)
                            page.Shown += delegate { page.RestoreRemarks(remarks); };
                        await window.ShowPage(page);
                        target = page.NavigationTarget;
                        draftPlan = plan;
                        remarks = page.DraftRemarks;
                        edit = page.EditRequest;
                        recordId = page.RequestedRecordId;
                        approvedStudent = page.ApprovedStudentId;
                    }
                    if (edit != null)
                    {
                        remarks = edit.Remarks;
                        target = await EditPlan(window, edit);
                        if (target == AdviserNavigationTarget.None) continue;
                    }
                    if (approvedStudent > 0) target = await Approval(window, approvedStudent);
                    plan = 0;
                    if (recordId > 0)
                    {
                        student = recordId;
                        record = true;
                        continue;
                    }
                    if (target == AdviserNavigationTarget.None && student > 0) continue;
                }
                else if (student > 0)
                {
                    bool report;
                    using (var page = new AdviseeProfileForm(student, adviserId, semesterId, planner, record))
                    {
                        record = false;
                        await window.ShowPage(page);
                        target = page.NavigationTarget;
                        plan = page.RequestedPlanId;
                        report = page.OpenAdvising;
                    }
                    if (plan > 0) continue;
                    if (report)
                    {
                        target = await ShowReport(window, student, true);
                        if (target == AdviserNavigationTarget.None) continue;
                    }
                    if (target == AdviserNavigationTarget.None) target = AdviserNavigationTarget.AssignedAdvisees;
                }
                else
                {
                    using (var page = new AssignedAdviseesForm(planner, advising, action, name))
                    {
                        await window.ShowPage(page);
                        target = page.NavigationTarget;
                        student = page.RequestedStudentId;
                    }
                    if (student > 0) continue;
                }
                if (target != AdviserNavigationTarget.AssignedAdvisees) return target;
                student = 0;
                remarks = null;
                action = AdviserAdviseeAction.None;
            }
        }

        /// <summary>Reopens recommendations with their selections if the adviser cancels a revision.</summary>
        private async Task<AdviserNavigationTarget> EditPlan(ApplicationWindow window, PlanReviewDraft draft)
        {
            do
            {
                DataTable courses = draft.Courses;
                if (draft.Recommend)
                {
                    using (var page = new RecommendCoursesForm(draft.PlanId, draft.Details,
                        draft.Courses, draft.Remarks, planner, draft.StudentId))
                    {
                        page.RestoreSelection(draft);
                        await window.ShowPage(page);
                        if (page.Revision == null) return page.NavigationTarget;
                        page.StoreSelection(draft);
                        courses = page.Revision;
                    }
                }
                using (var editor = new ModifySubmittedPlanForm(draft.PlanId, draft.Details,
                    draft.Remarks, courses, planner, draft.StudentId))
                {
                    await window.ShowPage(editor);
                    if (editor.NavigationTarget != AdviserNavigationTarget.None) return editor.NavigationTarget;
                    if (!editor.ApprovalCompleted) continue;
                }
                return await Approval(window, draft.StudentId);
            } while (draft.Recommend);
            return AdviserNavigationTarget.None;
        }

        /// <summary>Returns to the approval confirmation when its report is dismissed.</summary>
        private async Task<AdviserNavigationTarget> Approval(ApplicationWindow window, int student)
        {
            while (true)
            {
                using (var page = new CoursePlanApprovedForm(student, adviserId, semesterId))
                {
                    await window.ShowPage(page);
                    if (!page.OpenAdvising) return page.NavigationTarget == AdviserNavigationTarget.None
                        ? AdviserNavigationTarget.AssignedAdvisees : page.NavigationTarget;
                }
                var target = await ShowReport(window, student, false);
                if (target != AdviserNavigationTarget.None) return target;
            }
        }

        /// <summary>Opens a contextual adviser report without adding Reports to the adviser sidebar.</summary>
        private async Task<AdviserNavigationTarget> ShowReport(ApplicationWindow window, int student, bool fromProfile)
        {
            using (var report = new AdvisingReportForm(student, adviserId, semesterId))
            {
                if (fromProfile) report.UseProfileNavigation();
                report.Generated += delegate(ReportSnapshot snapshot) {
                    try { ReportHistory.SaveForAdviser(student, adviserId, snapshot); }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.TraceError(ex.ToString());
                        MessageBox.Show(report, "The report could not be saved to adviser history.");
                    }
                };
                await window.ShowPage(report);
                return report.NavigationTarget;
            }
        }
    }
}
