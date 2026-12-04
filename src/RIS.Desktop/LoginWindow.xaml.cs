using System.Windows;
using RIS.Desktop.Services;
using RIS.Desktop.ViewModels;

namespace RIS.Desktop;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _vm = new();

    public LoginWindow()
    {
        InitializeComponent();
        DataContext = _vm;
        UsernameBox.Focus();
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        if (_vm.TryLogin(PasswordBox.Password, out var user) && user is not null)
        {
            AppSession.CurrentUser = user;
            AuditService.Log("登录", $"用户 {user.Username} 登录系统");
            new MainWindow().Show();
            Close();
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();

    /// <summary>无边框窗口支持拖动移动。</summary>
    private void Window_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed) DragMove();
    }
}
