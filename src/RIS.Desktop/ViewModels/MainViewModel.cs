using RIS.Desktop.Models;
using RIS.Desktop.Services;

namespace RIS.Desktop.ViewModels;

public class MainViewModel : ViewModelBase
{
    private ViewModelBase _current;
    private string _currentPageTitle = "工作台";
    private string _currentPageSubtitle = "业务概览与今日放射检查动态";

    public ViewModelBase Current
    {
        get => _current;
        private set => SetProperty(ref _current, value);
    }

    public string CurrentPageTitle
    {
        get => _currentPageTitle;
        private set => SetProperty(ref _currentPageTitle, value);
    }

    public string CurrentPageSubtitle
    {
        get => _currentPageSubtitle;
        private set => SetProperty(ref _currentPageSubtitle, value);
    }

    public string CurrentUserName => AppSession.CurrentUserName;

    public string RoleText => AppSession.CurrentUser?.Role.Text() ?? "";

    /// <summary>头像占位文字：取显示名首字。</summary>
    public string UserInitial
    {
        get
        {
            var name = AppSession.CurrentUserName;
            return string.IsNullOrWhiteSpace(name) ? "U" : name[..1];
        }
    }

    public bool CanPatient => IsIn(UserRole.Admin, UserRole.Registrar);
    public bool CanRegister => IsIn(UserRole.Admin, UserRole.Registrar);
    public bool CanWorklist => true;
    public bool CanReport => IsIn(UserRole.Admin, UserRole.Doctor);
    public bool CanApprove => IsIn(UserRole.Admin, UserRole.Auditor);
    public bool CanUsers => AppSession.IsAdmin;

    public RelayCommand NavigateCommand { get; }

    public MainViewModel()
    {
        _current = new DashboardViewModel();
        NavigateCommand = new RelayCommand(p => Navigate(p?.ToString() ?? ""));
    }

    private bool IsIn(params UserRole[] roles)
        => AppSession.CurrentUser is { } u && roles.Contains(u.Role);

    private void Navigate(string key)
    {
        var (vm, title, subtitle) = key switch
        {
            "patient" => ((ViewModelBase)new PatientViewModel(), "患者管理", "患者建档、检索与基础信息维护"),
            "register" => ((ViewModelBase)new ExamRegisterViewModel(), "检查登记", "选择患者并开具放射检查申请"),
            "worklist" => ((ViewModelBase)new WorklistViewModel(), "检查工作台", "检查预约与技师检查状态流转"),
            "report" => ((ViewModelBase)new ReportViewModel(), "报告编写", "书写影像所见与诊断意见"),
            "approve" => ((ViewModelBase)new ReportApproveViewModel(), "报告审核", "审核通过或退回诊断报告"),
            "users" => ((ViewModelBase)new UserViewModel(), "用户管理", "账号、角色与启用状态管理"),
            "dashboard" => ((ViewModelBase)new DashboardViewModel(), "工作台", "业务概览与今日放射检查动态"),
            _ => (Current, CurrentPageTitle, CurrentPageSubtitle),
        };

        Current = vm;
        CurrentPageTitle = title;
        CurrentPageSubtitle = subtitle;
    }
}
