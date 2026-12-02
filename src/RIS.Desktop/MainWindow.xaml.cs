using System.Windows;
using RIS.Desktop.Services;
using RIS.Desktop.ViewModels;

namespace RIS.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        AuditService.Log("退出登录", $"用户 {AppSession.CurrentUserName} 退出系统");
        AppSession.CurrentUser = null;
        new LoginWindow().Show();
        Close();
    }
}
