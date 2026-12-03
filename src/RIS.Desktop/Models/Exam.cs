using System.ComponentModel.DataAnnotations.Schema;

namespace RIS.Desktop.Models;

public class Exam
{
    public int Id { get; set; }

    /// <summary>Accession Number（检查号），RIS 与 PACS 对接的业务主键。</summary>
    public string ExamNo { get; set; } = "";

    /// <summary>DICOM Study Instance UID，检查实例唯一标识，由模拟对接 PACS 时生成。</summary>
    public string StudyInstanceUid { get; set; } = "";

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    public int ExamItemId { get; set; }
    public ExamItem? ExamItem { get; set; }
    public int? ModalityId { get; set; }
    public Modality? Modality { get; set; }
    public string BodyPart { get; set; } = "";
    public int? RequestDeptId { get; set; }
    public Department? RequestDept { get; set; }
    public string RequestDoctor { get; set; } = "";
    public string ClinicalDiagnosis { get; set; } = "";
    public ExamStatus Status { get; set; } = ExamStatus.Registered;
    public ExamPriority Priority { get; set; } = ExamPriority.Normal;
    public DateTime? ScheduledTime { get; set; }
    public DateTime? StudyDateTime { get; set; }
    public int? TechnicianId { get; set; }
    public User? Technician { get; set; }
    public int? RegisterUserId { get; set; }
    public User? RegisterUser { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    [NotMapped] public string PatientName => Patient?.Name ?? "";
    [NotMapped] public string PatientNo => Patient?.PatientNo ?? "";
    [NotMapped] public string PatientGenderText => Patient?.Gender.Text() ?? "";
    [NotMapped] public string ExamItemName => ExamItem?.Name ?? "";
    [NotMapped] public string ModalityName => Modality?.Name ?? "";
    [NotMapped] public string RequestDeptName => RequestDept?.Name ?? "";
    [NotMapped] public string StatusText => Status.Text();
    [NotMapped] public string PriorityText => Priority.Text();
}
