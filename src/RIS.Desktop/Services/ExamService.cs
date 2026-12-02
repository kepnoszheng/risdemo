using Microsoft.EntityFrameworkCore;
using RIS.Desktop.Data;
using RIS.Desktop.Models;

namespace RIS.Desktop.Services;

public static class ExamService
{
    public static List<Exam> GetExams(ExamStatus? status = null, string? keyword = null, int? modalityId = null)
    {
        using var db = new RisDbContext();
        IQueryable<Exam> q = db.Exams
            .Include(e => e.Patient)
            .Include(e => e.ExamItem)
            .Include(e => e.Modality)
            .Include(e => e.RequestDept);

        if (status.HasValue) q = q.Where(e => e.Status == status.Value);
        if (modalityId.HasValue) q = q.Where(e => e.ModalityId == modalityId.Value);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim();
            q = q.Where(e => e.ExamNo.Contains(k)
                          || e.Patient!.Name.Contains(k)
                          || e.Patient!.PatientNo.Contains(k)
                          || e.ExamItem!.Name.Contains(k));
        }
        return q.OrderByDescending(e => e.Id).Take(1000).ToList();
    }

    public static Exam? GetById(int id)
    {
        using var db = new RisDbContext();
        return db.Exams
            .Include(e => e.Patient)
            .Include(e => e.ExamItem)
            .Include(e => e.Modality)
            .Include(e => e.RequestDept)
            .FirstOrDefault(e => e.Id == id);
    }

    public static (bool Ok, string Message, Exam? Exam) Register(Exam exam)
    {
        if (exam.PatientId <= 0) return (false, "请选择患者", null);
        if (exam.ExamItemId <= 0) return (false, "请选择检查项目", null);

        exam.ExamNo = GenerateExamNo();
        exam.Status = ExamStatus.Registered;
        exam.RegisterUserId = AppSession.CurrentUser?.Id;
        exam.CreatedAt = DateTime.Now;
        exam.UpdatedAt = DateTime.Now;

        using var db = new RisDbContext();
        db.Exams.Add(exam);
        db.SaveChanges();
        AuditService.Log("检查登记", $"{exam.ExamNo}");
        return (true, "检查登记成功", exam);
    }

    public static (bool Ok, string Message) Schedule(int examId, DateTime time)
    {
        using var db = new RisDbContext();
        var exam = db.Exams.Find(examId);
        if (exam is null) return (false, "检查记录不存在");
        if (exam.Status is not (ExamStatus.Registered or ExamStatus.Scheduled))
            return (false, "当前状态不可预约");

        exam.ScheduledTime = time;
        exam.Status = ExamStatus.Scheduled;
        exam.UpdatedAt = DateTime.Now;
        db.SaveChanges();
        AuditService.Log("检查预约", $"{exam.ExamNo} → {time:yyyy-MM-dd HH:mm}");
        return (true, "预约成功");
    }

    public static (bool Ok, string Message) StartExam(int examId)
    {
        using var db = new RisDbContext();
        var exam = db.Exams.Find(examId);
        if (exam is null) return (false, "检查记录不存在");
        if (exam.Status is not (ExamStatus.Scheduled or ExamStatus.Registered))
            return (false, "当前状态不可开始检查");

        exam.Status = ExamStatus.InProgress;
        exam.TechnicianId = AppSession.CurrentUser?.Id;
        exam.StudyDateTime = DateTime.Now;
        exam.UpdatedAt = DateTime.Now;
        db.SaveChanges();
        AuditService.Log("开始检查", exam.ExamNo);
        return (true, "已开始检查");
    }

    public static (bool Ok, string Message) CompleteExam(int examId)
    {
        using var db = new RisDbContext();
        var exam = db.Exams.Find(examId);
        if (exam is null) return (false, "检查记录不存在");
        if (exam.Status != ExamStatus.InProgress)
            return (false, "仅检查中的记录可完成");

        exam.Status = ExamStatus.Completed;
        exam.TechnicianId = AppSession.CurrentUser?.Id;
        exam.StudyDateTime ??= DateTime.Now;
        exam.UpdatedAt = DateTime.Now;
        db.SaveChanges();
        AuditService.Log("完成检查", exam.ExamNo);
        return (true, "检查已完成");
    }

    private static string GenerateExamNo()
    {
        string prefix = "EX" + DateTime.Now.ToString("yyyyMMddHHmmss");
        return prefix + new Random().Next(10, 99).ToString();
    }
}
