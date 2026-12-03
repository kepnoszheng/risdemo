using Microsoft.EntityFrameworkCore;
using RIS.Desktop.Data;
using RIS.Desktop.Models;

namespace RIS.Desktop.Services;

public static class ReportService
{
    public static List<Exam> GetForWriting()
    {
        using var db = new RisDbContext();
        var exams = db.Exams
            .Include(e => e.Patient)
            .Include(e => e.ExamItem)
            .Include(e => e.Modality)
            .Where(e => e.Status == ExamStatus.Completed || e.Status == ExamStatus.Reported)
            .OrderByDescending(e => e.Id)
            .ToList();

        var ids = exams.Select(e => e.Id).ToList();
        var reportMap = db.Reports
            .Where(r => ids.Contains(r.ExamId))
            .ToDictionary(r => r.ExamId);

        return exams
            .Where(e => !reportMap.TryGetValue(e.Id, out var r)
                     || r.Status is ReportStatus.Draft or ReportStatus.Rejected)
            .ToList();
    }

    public static Report GetOrCreate(int examId)
    {
        using var db = new RisDbContext();
        var report = db.Reports
            .Include(r => r.Exam)
                .ThenInclude(e => e!.Patient)
            .Include(r => r.Exam)
                .ThenInclude(e => e!.ExamItem)
            .Include(r => r.Exam)
                .ThenInclude(e => e!.Modality)
            .FirstOrDefault(r => r.ExamId == examId);

        if (report is null)
        {
            report = new Report { ExamId = examId, Status = ReportStatus.Draft };
            db.Reports.Add(report);
            db.SaveChanges();
            report = db.Reports
                .Include(r => r.Exam)
                    .ThenInclude(e => e!.Patient)
                .Include(r => r.Exam)
                    .ThenInclude(e => e!.ExamItem)
                .Include(r => r.Exam)
                    .ThenInclude(e => e!.Modality)
                .First(r => r.ExamId == examId);
        }
        return report;
    }

    public static (bool Ok, string Message) Save(int examId, string findings, string impression, bool submit)
    {
        var (roleOk, roleMsg) = RoleGuard.RequireAny(UserRole.Admin, UserRole.Doctor);
        if (!roleOk) return (false, roleMsg);
        if (string.IsNullOrWhiteSpace(findings) && string.IsNullOrWhiteSpace(impression))
            return (false, "所见和诊断意见不能都为空");

        using var db = new RisDbContext();
        var exam = db.Exams.Find(examId);
        if (exam is null) return (false, "检查记录不存在");
        if (exam.Status is not (ExamStatus.Completed or ExamStatus.Reported))
            return (false, "仅检查完成后的记录可书写报告");

        var report = db.Reports.FirstOrDefault(r => r.ExamId == examId);
        if (report is null)
        {
            report = new Report { ExamId = examId };
            db.Reports.Add(report);
        }
        else if (report.Status == ReportStatus.Approved)
        {
            return (false, "已审核通过的报告不可修改；如需修改请先退回");
        }

        report.Findings = findings.Trim();
        report.Impression = impression.Trim();
        report.ReportDoctorId = AppSession.CurrentUser?.Id;

        if (submit)
        {
            report.Status = ReportStatus.Pending;
            report.ReportTime = DateTime.Now;
            report.RejectReason = "";
            exam.Status = ExamStatus.Reported;
        }
        else
        {
            report.Status = ReportStatus.Draft;
        }

        exam.UpdatedAt = DateTime.Now;
        db.SaveChanges();
        AuditService.Log(submit ? "提交报告" : "保存报告草稿", exam.ExamNo);
        return (true, submit ? "报告已提交审核" : "草稿已保存");
    }

    public static List<Report> GetPendingApprovals()
    {
        using var db = new RisDbContext();
        return db.Reports
            .Include(r => r.Exam)
                .ThenInclude(e => e!.Patient)
            .Include(r => r.Exam)
                .ThenInclude(e => e!.ExamItem)
            .Include(r => r.Exam)
                .ThenInclude(e => e!.Modality)
            .Where(r => r.Status == ReportStatus.Pending)
            .OrderBy(r => r.ReportTime)
            .ToList();
    }

    public static (bool Ok, string Message) Approve(int reportId)
    {
        var (roleOk, roleMsg) = RoleGuard.RequireAny(UserRole.Admin, UserRole.Auditor);
        if (!roleOk) return (false, roleMsg);

        using var db = new RisDbContext();
        var report = db.Reports.Find(reportId);
        if (report is null) return (false, "报告不存在");
        if (report.Status != ReportStatus.Pending) return (false, "仅待审核的报告可审核");

        report.Status = ReportStatus.Approved;
        report.ApproveDoctorId = AppSession.CurrentUser?.Id;
        report.ApproveTime = DateTime.Now;
        report.RejectReason = "";

        var exam = db.Exams.Find(report.ExamId);
        if (exam is not null)
        {
            exam.Status = ExamStatus.Approved;
            exam.UpdatedAt = DateTime.Now;
        }
        db.SaveChanges();
        AuditService.Log("审核通过报告", exam?.ExamNo ?? report.ExamId.ToString());
        return (true, "报告已审核通过");
    }

    public static (bool Ok, string Message) Reject(int reportId, string reason)
    {
        var (roleOk, roleMsg) = RoleGuard.RequireAny(UserRole.Admin, UserRole.Auditor);
        if (!roleOk) return (false, roleMsg);
        if (string.IsNullOrWhiteSpace(reason)) return (false, "请填写退回原因");

        using var db = new RisDbContext();
        var report = db.Reports.Find(reportId);
        if (report is null) return (false, "报告不存在");
        if (report.Status != ReportStatus.Pending) return (false, "仅待审核的报告可退回");

        report.Status = ReportStatus.Rejected;
        report.RejectReason = reason.Trim();
        report.ApproveDoctorId = AppSession.CurrentUser?.Id;
        report.ApproveTime = DateTime.Now;

        var exam = db.Exams.Find(report.ExamId);
        if (exam is not null)
        {
            exam.Status = ExamStatus.Completed;
            exam.UpdatedAt = DateTime.Now;
        }
        db.SaveChanges();
        AuditService.Log("退回报告", exam?.ExamNo ?? report.ExamId.ToString());
        return (true, "报告已退回");
    }
}
