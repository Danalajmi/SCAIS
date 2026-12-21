using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class LoginForm : Form
    {
        // Only the SHAPE of an email: something@something.something
        private static readonly Regex EmailShape =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        private readonly AuthenticationService authenticationService =
            new AuthenticationService();

        /// <summary>Set when the sign-in succeeds. The caller decides where to go next.</summary>
        public LoginResult Result { get; private set; }

        public LoginForm()
        {
            InitializeComponent();

            btnSignIn.Click += btnSignIn_Click;
            txtEmail.TextChanged += (s, e) => ClearFeedback();
            txtPassword.TextChanged += (s, e) => ClearFeedback();

            // Draw the error icon inside the text box (the box sits in a panel).
            errorProvider1.SetIconPadding(txtEmail, -22);
            errorProvider1.SetIconPadding(txtPassword, -22);
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            ClearFeedback();

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text; // never trim a password

            if (!IsInputValid(email, password))
            {
                return;
            }

            btnSignIn.Enabled = false;
            try
            {
                LoginResult result = authenticationService.Login(email, password);

                if (result.IsSuccess)
                {
                    Result = result;
                    DialogResult = DialogResult.OK;
                    if (result.Role == UserRole.Adviser)
                    {
                        this.Hide();
                        try
                        {
                            using (AdviserDashboardForm form =
                                new AdviserDashboardForm(
                                    result.UserId,
                                    result.FullName,
                                    CoursePlanService.DevelopmentSemesterId))
                            {
                                form.ShowDialog(this);
                            }
                        }
                        finally
                        {
                            this.Show();
                            txtPassword.Clear();
                            Result = null;
                            DialogResult = DialogResult.None;
                        }
                    }
                    else if (result.Role == UserRole.Administrator)
                    {
                        // The administrator dashboard is the entry point for admin screens.
                        this.Hide();
                        try
                        {
                            using (AdminDashboardForm form = new AdminDashboardForm(result.UserId))
                            {
                                form.ShowDialog(this);
                            }
                        }
                        finally
                        {
                            this.Show();
                            txtPassword.Clear();
                            Result = null;
                            DialogResult = DialogResult.None;
                        }
                    }
                    else if (result.Role == UserRole.Student)
                    {
                        
                        StudentDashboardForm form = new StudentDashboardForm(result.UserId);

                        this.Hide();
                        form.ShowDialog(this);
                        this.Show();
                    }


                }
                else
                {
                    lblError.Text = result.Message;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            finally
            {
                btnSignIn.Enabled = true;
            }
        }

        // The form checks the shape of the input; the service checks the truth.
        private bool IsInputValid(string email, string password)
        {
            bool valid = true;
            Control firstInvalid = null;

            if (email.Length == 0)
            {
                errorProvider1.SetError(txtEmail, "Email is required.");
                firstInvalid = txtEmail;
                valid = false;
            }
            else if (!EmailShape.IsMatch(email))
            {
                errorProvider1.SetError(txtEmail, "Enter a valid email address.");
                firstInvalid = txtEmail;
                valid = false;
            }

            if (password.Length == 0)
            {
                errorProvider1.SetError(txtPassword, "Password is required.");
                if (firstInvalid == null)
                {
                    firstInvalid = txtPassword;
                }
                valid = false;
            }

            if (!valid)
            {
                lblError.Text = "Please fix the highlighted fields.";
                firstInvalid.Focus();
            }

            return valid;
        }

        private void ClearFeedback()
        {
            errorProvider1.SetError(txtEmail, string.Empty);
            errorProvider1.SetError(txtPassword, string.Empty);
            lblError.Text = string.Empty;
        }

        private void btnSignIn_Click_1(object sender, EventArgs e)
        {

        }
    }
}