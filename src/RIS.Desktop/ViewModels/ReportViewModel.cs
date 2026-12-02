using System.Collections.ObjectModel;
using RIS.Desktop.Models;
using RIS.Desktop.Services;

namespace RIS.Desktop.ViewModels;

public class ReportViewModel : ViewModelBase
{
    private Exam? _selectedExam;
    private string _findings = "";
    private string _impression = "";
    private string _statusText = "";
    private string? _message;
    private int _currentReportExamId;

    public ReportViewModel()
    {
        RefreshCommand = new RelayCommand(Refresh);
        SaveDraftCommand = new RelayCommand(SaveDraft, () => SelectedExam is not null);
        SubmitCommand = new RelayCommand(Submit, () => SelectedExam is not null);
        Refresh();
    }

    public ObservableCollection<Exam> Exams { get; } = new();

    public Exam? SelectedExam
    {
        get => _selectedExam;
        set
        {
            if (SetProperty(ref _selectedExam, value) && value is not null)
            {
                LoadReport(value.Id);
            }
            SaveDraftCommand.RaiseCanExecuteChanged();
            SubmitCommand.RaiseCanExecuteChanged();
        }
    }

    public string Findings { get => _findings; set => SetProperty(ref _findings, value); }
    public string Impression { get => _impression; set => SetProperty(ref _impression, value); }
    public string StatusText { get => _statusText; set => SetProperty(ref _statusText, value); }

    public string? Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public RelayCommand RefreshCommand { get; }
    public RelayCommand SaveDraftCommand { get; }
    public RelayCommand SubmitCommand { get; }

    private void Refresh()
    {
        var selectedId = _selectedExam?.Id;
        Exams.Clear();
        foreach (var e in ReportService.GetForWriting())
            Exams.Add(e);

        if (selectedId is int id)
            SelectedExam = Exams.FirstOrDefault(e => e.Id == id);
        else if (Exams.Count > 0)
            SelectedExam = Exams[0];

        Message = null;
    }

    private void LoadReport(int examId)
    {
        var report = ReportService.GetOrCreate(examId);
        _currentReportExamId = examId;
        Findings = report.Findings;
        Impression = report.Impression;
        StatusText = report.Status.Text()
            + (string.IsNullOrWhiteSpace(report.RejectReason) ? "" : $"（退回原因：{report.RejectReason}）");
    }

    private void SaveDraft()
    {
        if (SelectedExam is null) return;
        var (ok, msg) = ReportService.Save(SelectedExam.Id, Findings, Impression, submit: false);
        Message = msg;
        if (ok) LoadReport(SelectedExam.Id);
    }

    private void Submit()
    {
        if (SelectedExam is null) return;
        var (ok, msg) = ReportService.Save(SelectedExam.Id, Findings, Impression, submit: true);
        Message = msg;
        if (ok) Refresh();
    }
}
