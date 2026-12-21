using System;
using System.ComponentModel;

namespace SCAIS
{
    internal static class AuthenticatedUserContext
    {
        private static LoginResult activeLogin;

        internal static bool IsDesignTime
        {
            get { return LicenseManager.UsageMode == LicenseUsageMode.Designtime; }
        }

        internal static void Begin(LoginResult login)
        {
            if (login == null || !login.IsSuccess || login.UserId <= 0 ||
                !login.Role.HasValue)
            {
                throw new UnauthorizedAccessException(
                    "A successful login is required.");
            }

            activeLogin = login;
        }

        internal static void End()
        {
            activeLogin = null;
        }

        internal static int CurrentUserId
        {
            get { return activeLogin == null ? 0 : activeLogin.UserId; }
        }

        internal static void RequireRole(UserRole role)
        {
            if (IsDesignTime)
            {
                return;
            }

            if (activeLogin == null || !activeLogin.IsSuccess ||
                activeLogin.Role != role)
            {
                throw new UnauthorizedAccessException(
                    "This page requires an authenticated " + role + " account.");
            }
        }

        internal static void RequireUser(UserRole role, int userId)
        {
            if (IsDesignTime)
            {
                return;
            }

            RequireRole(role);
            if (userId <= 0 || activeLogin.UserId != userId)
            {
                throw new UnauthorizedAccessException(
                    "The authenticated account does not have access to this page.");
            }
        }

        internal static void RequireStudent(int studentId)
        {
            RequireUser(UserRole.Student, studentId);
        }

        internal static void RequireAdviser(int adviserId)
        {
            RequireUser(UserRole.Adviser, adviserId);
        }

        internal static void RequireReportAccess(int studentId, int adviserId)
        {
            if (IsDesignTime)
            {
                return;
            }

            if (activeLogin == null)
            {
                throw new UnauthorizedAccessException(
                    "Sign in before opening a student report.");
            }

            if (activeLogin.Role == UserRole.Student)
            {
                RequireStudent(studentId);
                return;
            }

            RequireAdviser(adviserId);
            ReportsForm.VerifyAssignment(studentId, adviserId);
        }

        internal static void RequireReportRole()
        {
            if (IsDesignTime)
            {
                return;
            }

            if (activeLogin == null ||
                (activeLogin.Role != UserRole.Student &&
                 activeLogin.Role != UserRole.Adviser))
            {
                throw new UnauthorizedAccessException(
                    "Sign in as a student or adviser to open reports.");
            }
        }
    }
}
