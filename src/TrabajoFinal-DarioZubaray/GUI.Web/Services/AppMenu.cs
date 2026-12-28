using BE.Entities;
using BE.Properties;
using BLL.Helpers;
using BLL.Services;
using GUI.Web.Components.Pages;

namespace GUI.Web.Services;

public sealed class MenuDefinition
{
    public required string Id { get; init; }
    public required string Group { get; init; }
    public required Func<string> Title { get; init; }
    public required string Icon { get; init; }
    public string? Permission { get; init; }
    public Func<SessionManagerBLL?, UserBE?, bool>? CustomVisible { get; init; }
    public Func<SessionManagerBLL?, UserBE?, Type?>? ComponentFactory { get; init; }
    public string? SourceFile { get; init; }
    public string? LogName { get; init; }
    public bool IsAction { get; init; }
}

public static class AppMenu
{
    public const string GroupFile = "file";
    public const string GroupAdmin = "admin";
    public const string GroupAcademic = "academic";
    public const string GroupSupport = "support";
    public const string GroupHelp = "help";

    public static readonly MenuDefinition[] All =
    {
        new()
        {
            Id = "preferences", Group = GroupFile, Icon = "settings",
            Title = () => Resources.Main_MenuPreferences,
            Permission = "FORM_PREFERENCES", LogName = "PreferencesForm",
            ComponentFactory = (s, u) => typeof(PreferencesPage),
            SourceFile = "PreferencesForm.cs"
        },
        new()
        {
            Id = "change-password", Group = GroupFile, Icon = "lock",
            Title = () => Resources.Main_MenuChangePassword,
            Permission = "FORM_CHANGE_PASS", LogName = "ChangePasswordForm",
            ComponentFactory = (s, u) => typeof(ChangePasswordPage),
            SourceFile = "ChangePasswordForm.cs"
        },
        new()
        {
            Id = "activity-history", Group = GroupFile, Icon = "clock",
            Title = () => Resources.Main_MenuActivityHistory,
            Permission = "FORM_ACTIVITY_HISTORY", LogName = "ActivityHistoryForm",
            ComponentFactory = (s, u) => typeof(ActivityHistoryPage),
            SourceFile = "ActivityHistoryForm.cs"
        },
        new()
        {
            Id = "logout", Group = GroupFile, Icon = "log-out",
            Title = () => Resources.Main_MenuLogout,
            Permission = "FORM_LOGOUT", IsAction = true
        },
        new()
        {
            Id = "users", Group = GroupAdmin, Icon = "users",
            Title = () => Resources.Main_MenuUsers,
            Permission = "FORM_USER_MGMT", LogName = "UserManagementForm",
            ComponentFactory = (s, u) => typeof(UsersPage)
        },
        new()
        {
            Id = "roles", Group = GroupAdmin, Icon = "shield",
            Title = () => Resources.Main_MenuRoles,
            Permission = "FORM_ROLE_MGMT", LogName = "RoleManagementForm",
            ComponentFactory = (s, u) => typeof(RolesPage)
        },
        new()
        {
            Id = "students", Group = GroupAdmin, Icon = "graduation",
            Title = () => Resources.Main_MenuStudents,
            Permission = "FORM_STUDENT_MGMT", LogName = "StudentManagementForm",
            ComponentFactory = (s, u) => typeof(StudentsPage)
        },
        new()
        {
            Id = "classrooms", Group = GroupAdmin, Icon = "grid",
            Title = () => Resources.Main_MenuClassrooms,
            Permission = "FORM_CLASSROOM_MGMT", LogName = "ClassroomManagementForm",
            ComponentFactory = (s, u) => typeof(ClassroomPage)
        },
        new()
        {
            Id = "integrity", Group = GroupAdmin, Icon = "alert",
            Title = () => Resources.Integrity_Title,
            CustomVisible = (s, u) => u != null && UserBLL.IsSysAdmin(u),
            ComponentFactory = (s, u) => typeof(IntegrityPage),
            LogName = "IntegrityAuditForm", SourceFile = "IntegrityAuditForm.cs"
        },
        new()
        {
            Id = "backup", Group = GroupAdmin, Icon = "database",
            Title = () => Resources.Main_MenuBackup,
            Permission = "FORM_BACKUP_MGMT", LogName = "BackupForm",
            ComponentFactory = (s, u) => typeof(BackupPage),
            SourceFile = "BackupForm.cs"
        },
        new()
        {
            Id = "courses", Group = GroupAcademic, Icon = "book",
            Title = () => Resources.Main_MenuCourses,
            Permission = "FORM_CURSO_MGMT", LogName = "CourseManagementForm",
            ComponentFactory = (s, u) => typeof(CoursesPage),
            SourceFile = "CourseManagementForm.cs"
        },
        new()
        {
            Id = "enrollments", Group = GroupAcademic, Icon = "layers",
            Title = () => Resources.Main_MenuEnrollments,
            Permission = "FORM_INSCRIPCION_MGMT", LogName = "EnrollmentManagementForm",
            ComponentFactory = (s, u) => typeof(EnrollmentsPage),
            SourceFile = "EnrollmentManagementForm.cs"
        },
        new()
        {
            Id = "attendance", Group = GroupAcademic, Icon = "clipboard",
            Title = () => Resources.Main_MenuAttendance,
            Permission = "FORM_ASISTENCIA_MGMT",
            CustomVisible = (s, u) =>
                (s != null && s.HasPermission("FORM_ASISTENCIA_MGMT"))
                || (s != null && s.HasPermission("FORM_ASISTENCIA_VIEW")),
            ComponentFactory = (s, u) =>
            {
                if (s == null)
                {
                    return null;
                }
                if (s.HasPermission("FORM_ASISTENCIA_MGMT"))
                {
                    return Type.GetType("GUI.Web.Components.Pages.AttendancePage, GUI.Web");
                }
                if (s.HasPermission("FORM_ASISTENCIA_VIEW"))
                {
                    return Type.GetType("GUI.Web.Components.Pages.AttendanceViewPage, GUI.Web");
                }
                return null;
            },
            LogName = "AttendanceForm", SourceFile = "AttendanceForm.cs / AttendanceViewForm.cs"
        },
        new()
        {
            Id = "evaluations", Group = GroupAcademic, Icon = "award",
            Title = () => Resources.Main_MenuEvaluations,
            Permission = "FORM_EVAL_MGMT", LogName = "EvaluationForm",
            ComponentFactory = (s, u) => typeof(EvaluationsPage),
            SourceFile = "EvaluationForm.cs"
        },
        new()
        {
            Id = "performance", Group = GroupAcademic, Icon = "chart",
            Title = () => Resources.Main_MenuPerformance,
            Permission = "FORM_REPORTS", LogName = "PerformanceForm",
            ComponentFactory = (s, u) => typeof(PerformancePage),
            SourceFile = "PerformanceForm.cs"
        },
        new()
        {
            Id = "reports", Group = GroupAcademic, Icon = "file-text",
            Title = () => Resources.Main_MenuReportsCustom,
            Permission = "FORM_REPORT_DETAIL", LogName = "ReportForm",
            ComponentFactory = (s, u) => typeof(ReportPage),
            SourceFile = "ReportForm.cs"
        },
        new()
        {
            Id = "tickets", Group = GroupSupport, Icon = "ticket",
            Title = () => Resources.Main_MenuTickets,
            Permission = "FORM_TICKET_CREATE", LogName = "TicketManagementForm",
            ComponentFactory = (s, u) => typeof(TicketsPage),
            SourceFile = "TicketManagementForm.cs"
        },
        new()
        {
            Id = "about", Group = GroupHelp, Icon = "info",
            Title = () => Resources.Main_MenuAbout,
            Permission = "FORM_ABOUT", LogName = "AboutForm",
            ComponentFactory = (s, u) => typeof(AboutPage)
        }
    };

    public static bool IsVisible(MenuDefinition menu, SessionManagerBLL? session, UserBE? user)
    {
        if (menu.CustomVisible != null)
        {
            return menu.CustomVisible(session, user);
        }

        if (menu.Permission != null)
        {
            return session != null && session.HasPermission(menu.Permission);
        }

        return session != null;
    }

    public static IEnumerable<MenuDefinition> VisibleIn(string group, SessionManagerBLL? session, UserBE? user)
    {
        return All.Where(m => m.Group == group && IsVisible(m, session, user));
    }

    public static bool IsGroupVisible(string group, SessionManagerBLL? session, UserBE? user)
    {
        return All.Any(m => m.Group == group && IsVisible(m, session, user));
    }

    public static string GroupTitle(string group)
    {
        return group switch
        {
            GroupFile => Resources.Main_MenuFile,
            GroupAdmin => Resources.Main_MenuAdministration,
            GroupAcademic => Resources.Main_MenuAcademic,
            GroupSupport => Resources.Main_MenuSupport,
            GroupHelp => Resources.Main_MenuHelp,
            _ => group
        };
    }
}
