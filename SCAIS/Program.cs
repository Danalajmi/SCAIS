using System;
using System.Drawing;
using System.Threading.Tasks;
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
            using (var window = new ApplicationWindow())
            {
                window.Shown += async delegate
                {
                    try
                    {
                        await Run(window);
                    }
                    catch (OperationCanceledException) when (window.IsClosing)
                    {
                    }
                    catch (Exception ex)
                    {
                        if (!window.IsDisposed)
                            MessageBox.Show(window, StudentUi.ReportError(ex, "Unable to open the requested page."));
                    }
                    finally
                    {
                        if (!window.IsDisposed && !window.IsClosing) window.Close();
                    }
                };
                try
                {
                    Application.Run(window);
                }
                finally
                {
                    AuthenticatedUserContext.End();
                }
            }
        }

        private static async Task Run(ApplicationWindow window)
        {
            while (!window.IsClosing)
            {
                LoginResult result;
                using (var login = new LoginForm())
                {
                    await window.ShowPage(login);
                    if (login.DialogResult != DialogResult.OK) return;
                    result = login.Result;
                }
                try
                {
                    AuthenticatedUserContext.Begin(result);
                    switch (result.Role)
                    {
                        case UserRole.Student:
                            await StudentNavigator.Run(window, result.UserId, result.FullName);
                            break;
                        case UserRole.Adviser:
                            await new AdviserNavigator(result.UserId, result.FullName,
                                CoursePlanService.DevelopmentSemesterId).Run(window);
                            break;
                        case UserRole.Administrator:
                            await AdminDashboardForm.Run(window, result.UserId);
                            break;
                        default:
                            throw new InvalidOperationException("Unsupported account role.");
                    }
                }
                catch (Exception ex)
                {
                    if (window.IsClosing) throw;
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

    internal sealed class ApplicationWindow : Form
    {
        private Form page;
        internal bool IsClosing { get; private set; }

        internal ApplicationWindow()
        {
            Text = "SCAIS";
            ClientSize = new Size(1180, 780);
            StartPosition = FormStartPosition.CenterScreen;
        }

        internal Task ShowPage(Form next)
        {
            if (IsClosing || IsDisposed) throw new OperationCanceledException();
            if (page != null && !page.IsDisposed)
                throw new InvalidOperationException("The current page has not closed.");

            var completed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            Size desiredSize = next.ClientSize;
            page = next;
            next.TopLevel = false;
            next.FormBorderStyle = FormBorderStyle.None;
            next.Dock = DockStyle.Fill;
            next.FormClosed += delegate
            {
                if (page == next) page = null;
                completed.TrySetResult(true);
            };
            next.TextChanged += delegate { if (page == next) Text = next.Text; };
            if (desiredSize.Width > ClientSize.Width || desiredSize.Height > ClientSize.Height)
                ClientSize = new Size(Math.Max(ClientSize.Width, desiredSize.Width),
                    Math.Max(ClientSize.Height, desiredSize.Height));
            Controls.Add(next);
            Text = next.Text;
            next.Show();
            return completed.Task;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            IsClosing = true;
            if (page != null && !page.IsDisposed)
            {
                Form current = page;
                current.Close();
                if (!current.IsDisposed)
                {
                    IsClosing = false;
                    e.Cancel = true;
                }
            }
            base.OnFormClosing(e);
        }
    }
}
