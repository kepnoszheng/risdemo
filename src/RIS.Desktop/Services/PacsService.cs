using System.Security.Cryptography;
using RIS.Desktop.Models;

namespace RIS.Desktop.Services;

/// <summary>
/// 模拟 RIS → PACS 的申请推送对接（对应 DICOM Worklist / 申请单下发）。
/// Demo 不解析、不存储 DICOM 图像（图像属于 PACS 职责），只模拟检查申请的下发与主键关联。
/// </summary>
public static class PacsService
{
    /// <summary>
    /// 把检查申请推送到 PACS。幂等：同一检查已有 StudyInstanceUID 时直接返回，避免重复推送生成多条申请。
    /// </summary>
    public static (bool Ok, string Message, string StudyInstanceUid) PushWorklist(Exam exam)
    {
        if (!string.IsNullOrWhiteSpace(exam.StudyInstanceUid))
            return (true, "申请已推送至 PACS", exam.StudyInstanceUid);

        var uid = GenerateStudyUid();
        exam.StudyInstanceUid = uid;
        AuditService.Log("推送PACS申请", $"AccessionNumber={exam.ExamNo}，StudyInstanceUID={uid}");
        return (true, "申请已推送至 PACS", uid);
    }

    /// <summary>
    /// 生成 DICOM Study Instance UID（Demo 用本地 OID 前缀模拟，不接入真实 DICOM 服务）。
    /// 结构：1.2.826.1.368.2026.时间戳.随机段，保证同一检查内唯一。
    /// </summary>
    private static string GenerateStudyUid()
    {
        var guid = Guid.NewGuid().ToString("N")[..12];
        return $"1.2.826.1.368.2026.{DateTime.Now:yyyyMMddHHmmss}.{RandomNumberGenerator.GetInt32(100000, 999999)}.{guid}";
    }
}
