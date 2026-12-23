using System;
using System.Windows.Forms;

namespace SCAIS
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Each ShowDialog owns its message loop. Dispose login before starting a role session.
            while (true)
            {
                LoginResult result;
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                    result = login.Result;
                }

                try
                {
                    AuthenticatedUserContext.Begin(result);
                    switch (result.Role)
                    {
                        case UserRole.Student:
                            StudentNavigator.Run(result.UserId, result.FullName);
                            break;
                        case UserRole.Adviser:
                            new AdviserNavigator(result.UserId, result.FullName,
                                CoursePlanService.DevelopmentSemesterId).Run();
                            break;
                        case UserRole.Administrator:
                            AdminDashboardForm.Run(result.UserId);
                            break;
                        default:
                            throw new InvalidOperationException("Unsupported account role.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(StudentUi.ReportError(ex, "Unable to open the requested page."));
                }
                finally
                {
                    // Clear the authenticated identity even if a page failed to initialize.
                    if (result != null && result.User != null) result.User.logout();
                    else AuthenticatedUserContext.End();
                }
            }
        }
    }
}
