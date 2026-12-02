using System.ComponentModel.DataAnnotations.Schema;

namespace RIS.Desktop.Models;

public class Report
{
    public int Id { get; set; }
    public int ExamId { get; set; }
    public Exam? Exam { get; set; }
    public string Findings { get; set; } = "";
    public string Impression { get; set; } = "";
    public ReportStatus Status { get; set; } = ReportStatus.Draft;
    public int? ReportDoctorId { get; set; }
    public User? ReportDoctor { get; set; }
    public DateTime? ReportTime { get; set; }
    public int? ApproveDoctorId { get; set; }
    public User? ApproveDoctor { get; set; }
    public DateTime? ApproveTime { get; set; }
    public string RejectReason { get; set; } = "";

    [NotMapped] public string StatusText => Status.Text();
    [NotMapped] public string ExamNo => Exam?.ExamNo ?? "";
    [NotMapped] public string PatientName => Exam?.Patient?.Name ?? "";
    [NotMapped] public string ExamItemName => Exam?.ExamItem?.Name ?? "";
    [NotMapped] public string ModalityName => Exam?.Modality?.Name ?? "";
}
