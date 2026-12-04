using System.Collections.ObjectModel;
using RIS.Desktop.Models;
using RIS.Desktop.Services;

namespace RIS.Desktop.ViewModels;

public class WorklistViewModel : ViewModelBase
{
    private string _keyword = "";
    private ComboItem<ExamStatus?> _selectedStatusFilter;
    private Modality? _selectedModalityFilter;
    private Exam? _selectedExam;
    private DateTime _scheduleDate = DateTime.Today.AddDays(1);
    private string _scheduleTime = "09:00";
    private string? _message;

    public WorklistViewModel()
    {
        StatusFilterOptions = new List<ComboItem<ExamStatus?>>
        {
            new(null, "全部状态"),
            new(ExamStatus.Registered, ExamStatus.Registered.Text()),
            new(ExamStatus.Scheduled, ExamStatus.Scheduled.Text()),
            new(ExamStatus.InProgress, ExamStatus.InProgress.Text()),
            new(ExamStatus.Completed, ExamStatus.Completed.Text()),
            new(ExamStatus.Reported, ExamStatus.Reported.Text()),
            new(ExamStatus.Approved, ExamStatus.Approved.Text()),
        };
        _selectedStatusFilter = StatusFilterOptions[0];

        // 设备筛选：首项为“全部设备”（Id=0 表示不按设备过滤）
        var modalities = new List<Modality> { new() { Id = 0, Code = "", Name = "全部设备" } };
        modalities.AddRange(DictionaryService.GetModalities());
        Modalities = modalities;
        _selectedModalityFilter = Modalities[0];

        var role = AppSession.CurrentUser?.Role;
        CanSchedule = role is UserRole.Admin or UserRole.Registrar;
        CanOperate = role is UserRole.Admin or UserRole.Technician;

        SearchCommand = new RelayCommand(Search);
        ScheduleCommand = new RelayCommand(Schedule, () => SelectedExam is not null);
        StartCommand = new RelayCommand(Start, () => SelectedExam is not null);
        CompleteCommand = new RelayCommand(Complete, () => SelectedExam is not null);

        Search();
    }

    public List<ComboItem<ExamStatus?>> StatusFilterOptions { get; }
    public List<Modality> Modalities { get; }
    public ObservableCollection<Exam> Exams { get; } = new();

    public bool CanSchedule { get; }
    public bool CanOperate { get; }

    public string Keyword { get => _keyword; set => SetProperty(ref _keyword, value); }

    public ComboItem<ExamStatus?> SelectedStatusFilter
    {
        get => _selectedStatusFilter;
        set => SetProperty(ref _selectedStatusFilter, value);
    }

    public Modality? SelectedModalityFilter
    {
        get => _selectedModalityFilter;
        set => SetProperty(ref _selectedModalityFilter, value);
    }

    public Exam? SelectedExam
    {
        get => _selectedExam;
        set
        {
            if (SetProperty(ref _selectedExam, value))
            {
                ScheduleCommand.RaiseCanExecuteChanged();
                StartCommand.RaiseCanExecuteChanged();
                CompleteCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public DateTime ScheduleDate { get => _scheduleDate; set => SetProperty(ref _scheduleDate, value); }
    public string ScheduleTime { get => _scheduleTime; set => SetProperty(ref _scheduleTime, value); }

    public string? Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public RelayCommand SearchCommand { get; }
    public RelayCommand ScheduleCommand { get; }
    public RelayCommand StartCommand { get; }
    public RelayCommand CompleteCommand { get; }

    private void Search()
    {
        Exams.Clear();
        var modalityId = SelectedModalityFilter is { Id: > 0 } m ? m.Id : (int?)null;
        foreach (var e in ExamService.GetExams(SelectedStatusFilter?.Value, Keyword, modalityId))
            Exams.Add(e);
        Message = null;
    }

    private void Schedule()
    {
        if (SelectedExam is null) return;
        if (!TryParseSchedule(out var dt))
        {
            Message = "预约时间格式错误，请使用 HH:mm";
            return;
        }
        var (ok, msg) = ExamService.Schedule(SelectedExam.Id, dt);
        Message = msg;
        if (ok) Search();
    }

    private void Start()
    {
        if (SelectedExam is null) return;
        var (ok, msg) = ExamService.StartExam(SelectedExam.Id);
        Message = msg;
        if (ok) Search();
    }

    private void Complete()
    {
        if (SelectedExam is null) return;
        var (ok, msg) = ExamService.CompleteExam(SelectedExam.Id);
        Message = msg;
        if (ok) Search();
    }

    private bool TryParseSchedule(out DateTime result)
    {
        result = default;
        if (TimeSpan.TryParse(ScheduleTime, out var ts))
        {
            result = ScheduleDate.Date.Add(ts);
            return true;
        }
        return false;
    }
}
