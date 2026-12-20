using System;
using System.Data;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class RecommendCoursesForm : Form
    {
        private int coursePlanId;
        private int adviserId;
        private DataTable submittedCourses;
        private string adviserRemarks = string.Empty;

        public RecommendCoursesForm()
        {
            InitializeComponent();
            dgvRecommendedCourses.CellContentClick +=
                dgvRecommendedCourses_CellContentClick;
        }

        public RecommendCoursesForm(
            int coursePlanId,
            string studentDetails) : this()
        {
            this.coursePlanId = coursePlanId;

            lblStudentDetails.Text = studentDetails;
        }

        public RecommendCoursesForm(
            int coursePlanId,
            string studentDetails,
            DataTable submittedCourses,
            string adviserRemarks)
            : this(coursePlanId, studentDetails, submittedCourses, adviserRemarks, 0)
        {
        }

        public RecommendCoursesForm(
            int coursePlanId,
            string studentDetails,
            DataTable submittedCourses,
            string adviserRemarks,
            int adviserId) : this(coursePlanId, studentDetails)
        {
            this.adviserId = adviserId;
            this.submittedCourses = submittedCourses == null
                ? null
                : submittedCourses.Copy();
            this.adviserRemarks = adviserRemarks ?? string.Empty;
        }

        // Retrieve available courses for the selected semester
        private void LoadAvailableCourses()
        {
            try
            {
                EligibilityService eligibilityService =
                    new EligibilityService();
                var results =
                    eligibilityService.GetRecommendationResults(coursePlanId);

                // Bind DataGridView columns
                dgvRecommendedCourses.AutoGenerateColumns = false;

                colCourse.DataPropertyName = "CourseName";
                colCredits.DataPropertyName = "Credits";
                colEligibility.DataPropertyName = "Eligibility";
                colAction.DataPropertyName = "ActionText";

                colCourseOfferingID.DataPropertyName =
                    "CourseOfferingID";

                dgvRecommendedCourses.DataSource = results;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load course recommendations: " + ex.Message,
                    "Course recommendations",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        private void RecommendCourseForm_Load(object sender, EventArgs e)
        {
            LoadAvailableCourses();

        }

        private void dgvRecommendedCourses_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index)
            {
                return;
            }

            DataRowView displayedRow =
                dgvRecommendedCourses.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (displayedRow == null)
            {
                return;
            }

            string action = Convert.ToString(displayedRow["ActionText"]);
            if (action != "Recommend")
            {
                MessageBox.Show(
                    Convert.ToString(displayedRow["Eligibility"]),
                    "Course unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                EligibilityService eligibilityService =
                    new EligibilityService();
                DataTable currentResults =
                    eligibilityService.GetRecommendationResults(coursePlanId);
                int offeringId =
                    Convert.ToInt32(displayedRow["CourseOfferingID"]);
                DataRow currentCandidate = FindCandidate(
                    currentResults,
                    offeringId);

                if (currentCandidate == null ||
                    Convert.ToString(currentCandidate["Validation"]) != "Passed")
                {
                    MessageBox.Show(
                        "This course is no longer eligible. The recommendations have been refreshed.",
                        "Course unavailable",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadAvailableCourses();
                    return;
                }

                if (submittedCourses == null)
                {
                    MessageBox.Show(
                        "The submitted courses are not available for modification.",
                        "Unable to modify plan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                EnsureModificationColumns(submittedCourses);
                int courseId = Convert.ToInt32(currentCandidate["CourseID"]);
                if (ContainsCourse(submittedCourses, courseId))
                {
                    MessageBox.Show(
                        "This course is already in the submitted plan.",
                        "Duplicate course",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadAvailableCourses();
                    return;
                }

                DataTable revisedCourses = submittedCourses.Copy();
                DataRow recommendation = revisedCourses.NewRow();
                recommendation["CourseOfferingID"] =
                    currentCandidate["CourseOfferingID"];
                recommendation["CourseID"] = currentCandidate["CourseID"];
                recommendation["CourseName"] = currentCandidate["CourseName"];
                recommendation["Credits"] = currentCandidate["Credits"];
                recommendation["Validation"] = "Passed";
                recommendation["Decision"] = "Add recommendation";
                revisedCourses.Rows.Add(recommendation);

                ModifySubmittedPlanForm form =
                    new ModifySubmittedPlanForm(
                        coursePlanId,
                        lblStudentDetails.Text,
                        adviserRemarks,
                        revisedCourses,
                        adviserId);

                this.Hide();
                DialogResult result = form.ShowDialog();
                if (result == DialogResult.OK)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to prepare the revised plan: " + ex.Message,
                    "Recommendation error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static DataRow FindCandidate(DataTable candidates, int offeringId)
        {
            foreach (DataRow candidate in candidates.Rows)
            {
                if (Convert.ToInt32(candidate["CourseOfferingID"]) == offeringId)
                {
                    return candidate;
                }
            }

            return null;
        }

        private static void EnsureModificationColumns(DataTable courses)
        {
            string[] requiredColumns =
            {
                "CourseOfferingID",
                "CourseID",
                "CourseName",
                "Credits",
                "Validation",
                "Decision"
            };

            foreach (string column in requiredColumns)
            {
                if (!courses.Columns.Contains(column))
                {
                    throw new InvalidOperationException(
                        "The submitted course data is missing the " +
                        column + " column.");
                }
            }
        }

        private static bool ContainsCourse(DataTable courses, int courseId)
        {
            foreach (DataRow course in courses.Rows)
            {
                if (Convert.ToInt32(course["CourseID"]) == courseId)
                {
                    return true;
                }
            }

            return false;
        }

        private void btnBackToReview_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBackToReview_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}