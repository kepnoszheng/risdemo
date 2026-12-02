using RIS.Desktop.Models;
using RIS.Desktop.Services;

namespace RIS.Desktop.ViewModels;

public class LoginViewModel : ViewModelBase
{
    private string _username = "";
    private string? _error;

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string? Error
    {
        get => _error;
        set => SetProperty(ref _error, value);
    }

    public bool TryLogin(string password, out User? user)
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(password))
        {
            Error = "请输入用户名和密码";
            user = null;
            return false;
        }

        user = AuthService.Login(Username.Trim(), password);
        if (user is null)
        {
            Error = "用户名或密码错误，或账号已停用";
            return false;
        }

        Error = null;
        return true;
    }
}
