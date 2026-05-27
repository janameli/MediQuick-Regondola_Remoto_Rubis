namespace MediQuick.Filters
{
    /// <summary>
    /// Centralized session key constants and helpers.
    /// Use these throughout controllers and views to avoid magic strings.
    /// </summary>
    public static class SessionHelper
    {
        public const string UserId       = "UserId";
        public const string UserRole     = "UserRole";
        public const string UserFullName = "UserFullName";
        public const string UserEmail    = "UserEmail";

        public static bool IsLoggedIn(ISession session)
            => session.GetInt32(UserId) != null;

        public static bool IsInRole(ISession session, params string[] roles)
        {
            var role = session.GetString(UserRole);
            return role != null && roles.Contains(role);
        }

        public static int? GetUserId(ISession session)
            => session.GetInt32(UserId);

        public static string GetUserRole(ISession session)
            => session.GetString(UserRole) ?? string.Empty;

        public static string GetUserFullName(ISession session)
            => session.GetString(UserFullName) ?? string.Empty;

        public static void SetUser(ISession session, Models.ApplicationUser user)
        {
            session.SetInt32(UserId,       user.Id);
            session.SetString(UserRole,     user.Role);
            session.SetString(UserFullName, user.FullName);
            session.SetString(UserEmail,    user.Email);
        }

        public static void ClearUser(ISession session)
            => session.Clear();
    }
}
