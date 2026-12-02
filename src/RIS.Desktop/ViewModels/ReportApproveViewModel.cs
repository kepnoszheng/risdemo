using System.Collections.ObjectModel;
using RIS.Desktop.Models;
using RIS.Desktop.Services;

namespace RIS.Desktop.ViewModels;

public class ReportApproveViewModel : ViewModelBase
{
    private Report? _selectedReport;
    private string _findings = "";
    private string _impression = "";
    private string _rejectReason = "";
    private string? _message;

    public ReportApproveViewModel()
    {
        RefreshCommand = new RelayCommand(Refresh);
        ApproveCommand = new RelayCommand(Approve, () => SelectedReport is not null);
        RejectCommand = new RelayCommand(Reject, () => SelectedReport is not null);
        Refresh();
    }

    public ObservableCollection<Report> Reports { get; } = new();

    public Report? SelectedReport
    {
        get => _selectedReport;
        set
        {
            if (SetProperty(ref _selectedReport, value) && value is not null)
            {
                Findings = value.Findings;
                Impression = value.Impression;
                RejectReason = "";
            }
            ApproveCommand.RaiseCanExecuteChanged();
            RejectCommand.RaiseCanExecuteChanged();
        }
    }

    public string Findings { get => _findings; set => SetProperty(ref _findings, value); }
    public string Impression { get => _impression; set => SetProperty(ref _impression, value); }
    public string RejectReason { get => _rejectReason; set => SetProperty(ref _rejectReason, value); }

    public string? Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public RelayCommand RefreshCommand { get; }
    public RelayCommand ApproveCommand { get; }
    public RelayCommand RejectCommand { get; }

    private void Refresh()
    {
        var selectedId = _selectedReport?.Id;
        Reports.Clear();
        foreach (var r in ReportService.GetPendingApprovals())
            Reports.Add(r);

        if (selectedId is int id)
            SelectedReport = Reports.FirstOrDefault(r => r.Id == id);
        else if (Reports.Count > 0)
            SelectedReport = Reports[0];

        Message = null;
    }

    private void Approve()
    {
        if (SelectedReport is null) return;
        var (ok, msg) = ReportService.Approve(SelectedReport.Id);
        Message = msg;
        if (ok) Refresh();
    }

    private void Reject()
    {
        if (SelectedReport is null) return;
        var (ok, msg) = ReportService.Reject(SelectedReport.Id, RejectReason);
        Message = msg;
        if (ok) Refresh();
    }
}
