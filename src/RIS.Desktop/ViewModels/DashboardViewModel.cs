using System.Collections.ObjectModel;
using RIS.Desktop.Models;
using RIS.Desktop.Services;

namespace RIS.Desktop.ViewModels;

public class DashboardViewModel : ViewModelBase
{
    public int PatientCount { get; }
    public int TodayExamCount { get; }
    public int PendingReportCount { get; }
    public int CompletedTodayCount { get; }

    public ObservableCollection<Exam> RecentExams { get; }

    public DashboardViewModel()
    {
        var exams = ExamService.GetExams();
        PatientCount = PatientService.Search().Count;
        TodayExamCount = exams.Count(e => e.CreatedAt.Date == DateTime.Today);
        CompletedTodayCount = exams.Count(e => e.StudyDateTime?.Date == DateTime.Today && e.Status >= ExamStatus.Completed);
        PendingReportCount = ReportService.GetPendingApprovals().Count;

        RecentExams = new ObservableCollection<Exam>(exams.Take(20));
    }
}
