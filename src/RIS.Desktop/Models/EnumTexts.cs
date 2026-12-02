namespace RIS.Desktop.Models;

public static class EnumTexts
{
    public static string Text(this Gender v) => v switch
    {
        Gender.Male => "男",
        Gender.Female => "女",
        _ => "未知",
    };

    public static string Text(this UserRole v) => v switch
    {
        UserRole.Admin => "管理员",
        UserRole.Registrar => "登记员",
        UserRole.Technician => "技师",
        UserRole.Doctor => "诊断医生",
        UserRole.Auditor => "审核医生",
        _ => v.ToString(),
    };

    public static string Text(this ExamStatus v) => v switch
    {
        ExamStatus.Registered => "已登记",
        ExamStatus.Scheduled => "已预约",
        ExamStatus.InProgress => "检查中",
        ExamStatus.Completed => "已完成",
        ExamStatus.Reported => "已报告",
        ExamStatus.Approved => "已审核",
        _ => v.ToString(),
    };

    public static string Text(this ExamPriority v) => v switch
    {
        ExamPriority.Normal => "普通",
        ExamPriority.Urgent => "加急",
        ExamPriority.Emergency => "急诊",
        _ => v.ToString(),
    };

    public static string Text(this ReportStatus v) => v switch
    {
        ReportStatus.Draft => "草稿",
        ReportStatus.Pending => "待审核",
        ReportStatus.Approved => "已审核",
        ReportStatus.Rejected => "已退回",
        _ => v.ToString(),
    };
}
