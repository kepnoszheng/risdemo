using RIS.Desktop.Models;
using RIS.Desktop.Services;

namespace RIS.Desktop.ViewModels;

public class MainViewModel : ViewModelBase
{
    private ViewModelBase _current;

    public ViewModelBase Current
    {
        get => _current;
        private set => SetProperty(ref _current, value);
    }

    public string CurrentUserName => AppSession.CurrentUserName;

    public string RoleText => AppSession.CurrentUser?.Role.Text() ?? "";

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
        Current = key switch
        {
            "dashboard" => new DashboardViewModel(),
            "patient" => new PatientViewModel(),
            "register" => new ExamRegisterViewModel(),
            "worklist" => new WorklistViewModel(),
            "report" => new ReportViewModel(),
            "approve" => new ReportApproveViewModel(),
            "users" => new UserViewModel(),
            _ => Current,
        };
    }
}
