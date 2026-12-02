using RIS.Desktop.Data;
using RIS.Desktop.Models;

namespace RIS.Desktop.Services;

public static class AuditService
{
    public static void Log(string action, string detail = "")
    {
        try
        {
            using var db = new RisDbContext();
            db.AuditLogs.Add(new AuditLog
            {
                UserId = AppSession.CurrentUser?.Id,
                Username = AppSession.CurrentUser?.Username ?? "",
                Action = action,
                Detail = detail,
                CreatedAt = DateTime.Now,
            });
            db.SaveChanges();
        }
        catch
        {
            // 审计失败不应影响主流程
        }
    }
}
