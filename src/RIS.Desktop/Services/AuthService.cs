using RIS.Desktop.Data;
using RIS.Desktop.Models;

namespace RIS.Desktop.Services;

public static class AuthService
{
    public static User? Login(string username, string password)
    {
        using var db = new RisDbContext();
        var user = db.Users.FirstOrDefault(u => u.Username == username);
        if (user is null || !user.IsActive) return null;
        if (!PasswordHasher.Verify(password, user.PasswordHash)) return null;
        return user;
    }

    public static List<User> GetUsers()
    {
        using var db = new RisDbContext();
        return db.Users.OrderBy(u => u.Id).ToList();
    }

    public static (bool Ok, string Message) CreateUser(string username, string displayName, UserRole role, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return (false, "用户名和密码不能为空");

        using var db = new RisDbContext();
        if (db.Users.Any(u => u.Username == username.Trim()))
            return (false, "用户名已存在");

        db.Users.Add(new User
        {
            Username = username.Trim(),
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? username.Trim() : displayName.Trim(),
            Role = role,
            PasswordHash = PasswordHasher.Hash(password),
            IsActive = true,
            CreatedAt = DateTime.Now,
        });
        db.SaveChanges();
        AuditService.Log("新增用户", $"用户 {username}（{role.Text()}）");
        return (true, "用户创建成功");
    }

    public static (bool Ok, string Message) ResetPassword(int userId, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            return (false, "密码至少 6 位");

        using var db = new RisDbContext();
        var user = db.Users.Find(userId);
        if (user is null) return (false, "用户不存在");

        user.PasswordHash = PasswordHasher.Hash(newPassword);
        db.SaveChanges();
        AuditService.Log("重置密码", $"重置用户 {user.Username} 的密码");
        return (true, "密码已重置");
    }

    public static (bool Ok, string Message) SetActive(int userId, bool active)
    {
        using var db = new RisDbContext();
        var user = db.Users.Find(userId);
        if (user is null) return (false, "用户不存在");

        if (user.Id == AppSession.CurrentUser?.Id && !active)
            return (false, "不能停用当前登录账号");

        user.IsActive = active;
        db.SaveChanges();
        AuditService.Log(active ? "启用用户" : "停用用户", user.Username);
        return (true, active ? "已启用" : "已停用");
    }
}
