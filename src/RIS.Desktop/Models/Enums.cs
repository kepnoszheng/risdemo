namespace RIS.Desktop.Models;

public enum Gender
{
    Unknown = 0,
    Male = 1,
    Female = 2,
}

public enum UserRole
{
    Admin = 1,
    Registrar = 2,
    Technician = 3,
    Doctor = 4,
    Auditor = 5,
}

public enum ExamStatus
{
    Registered = 1,
    Scheduled = 2,
    InProgress = 3,
    Completed = 4,
    Reported = 5,
    Approved = 6,
}

public enum ExamPriority
{
    Normal = 1,
    Urgent = 2,
    Emergency = 3,
}

public enum ReportStatus
{
    Draft = 1,
    Pending = 2,
    Approved = 3,
    Rejected = 4,
}
