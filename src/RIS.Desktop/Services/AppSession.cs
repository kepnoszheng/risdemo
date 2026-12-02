using RIS.Desktop.Models;

namespace RIS.Desktop.Services;

public static class AppSession
{
    public static User? CurrentUser { get; set; }

    public static bool HasRole(UserRole role) => CurrentUser?.Role == role;

    public static bool IsAdmin => CurrentUser?.Role == UserRole.Admin;

    public static string CurrentUserName => CurrentUser?.DisplayName ?? CurrentUser?.Username ?? "";
}
