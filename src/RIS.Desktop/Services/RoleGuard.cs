using RIS.Desktop.Models;

namespace RIS.Desktop.Services;

/// <summary>
/// 业务层角色守卫：权限判断在 Service 层收口，UI 只负责展示与隐藏。
/// 即使绕过界面直接调用服务方法，这里也会拦截越权操作。
/// </summary>
public static class RoleGuard
{
    public static (bool Ok, string Message) RequireAny(params UserRole[] roles)
    {
        var user = AppSession.CurrentUser;
        if (user is null) return (false, "当前未登录，请先登录");
        if (!roles.Contains(user.Role)) return (false, "当前角色无权执行该操作");
        return (true, string.Empty);
    }
}
