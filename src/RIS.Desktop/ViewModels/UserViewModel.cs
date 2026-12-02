using System.Collections.ObjectModel;
using RIS.Desktop.Models;
using RIS.Desktop.Services;

namespace RIS.Desktop.ViewModels;

public class UserViewModel : ViewModelBase
{
    private User? _selectedUser;
    private string _newUsername = "";
    private string _newDisplayName = "";
    private string _newPassword = "";
    private ComboItem<UserRole> _newRole;
    private string? _message;

    public UserViewModel()
    {
        RoleOptions = new List<ComboItem<UserRole>>
        {
            new(UserRole.Registrar, UserRole.Registrar.Text()),
            new(UserRole.Technician, UserRole.Technician.Text()),
            new(UserRole.Doctor, UserRole.Doctor.Text()),
            new(UserRole.Auditor, UserRole.Auditor.Text()),
            new(UserRole.Admin, UserRole.Admin.Text()),
        };
        _newRole = RoleOptions[0];

        AddUserCommand = new RelayCommand(AddUser);
        ResetPasswordCommand = new RelayCommand(ResetPassword, () => SelectedUser is not null);
        ToggleActiveCommand = new RelayCommand(ToggleActive, () => SelectedUser is not null);

        Refresh();
    }

    public List<ComboItem<UserRole>> RoleOptions { get; }
    public ObservableCollection<User> Users { get; } = new();

    public User? SelectedUser
    {
        get => _selectedUser;
        set
        {
            if (SetProperty(ref _selectedUser, value))
            {
                ResetPasswordCommand.RaiseCanExecuteChanged();
                ToggleActiveCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string NewUsername { get => _newUsername; set => SetProperty(ref _newUsername, value); }
    public string NewDisplayName { get => _newDisplayName; set => SetProperty(ref _newDisplayName, value); }
    public string NewPassword { get => _newPassword; set => SetProperty(ref _newPassword, value); }

    public ComboItem<UserRole> NewRole
    {
        get => _newRole;
        set => SetProperty(ref _newRole, value);
    }

    public string? Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public RelayCommand AddUserCommand { get; }
    public RelayCommand ResetPasswordCommand { get; }
    public RelayCommand ToggleActiveCommand { get; }

    private void Refresh()
    {
        Users.Clear();
        foreach (var u in AuthService.GetUsers())
            Users.Add(u);
        Message = null;
    }

    private void AddUser()
    {
        var (ok, msg) = AuthService.CreateUser(NewUsername, NewDisplayName, NewRole?.Value ?? UserRole.Registrar, NewPassword);
        Message = msg;
        if (ok)
        {
            NewUsername = "";
            NewDisplayName = "";
            NewPassword = "";
            Refresh();
        }
    }

    private void ResetPassword()
    {
        if (SelectedUser is null) return;
        var (ok, msg) = AuthService.ResetPassword(SelectedUser.Id, NewPassword);
        Message = msg;
        if (ok) NewPassword = "";
    }

    private void ToggleActive()
    {
        if (SelectedUser is null) return;
        var (ok, msg) = AuthService.SetActive(SelectedUser.Id, !SelectedUser.IsActive);
        Message = msg;
        if (ok) Refresh();
    }
}
