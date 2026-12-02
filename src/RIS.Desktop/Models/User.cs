using System.ComponentModel.DataAnnotations.Schema;

namespace RIS.Desktop.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    [NotMapped]
    public string RoleText => Role.Text();

    [NotMapped]
    public string IsActiveText => IsActive ? "启用" : "停用";
}
