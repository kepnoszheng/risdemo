using RIS.Desktop.Data;
using RIS.Desktop.Models;

namespace RIS.Desktop.Services;

public static class PatientService
{
    public static List<Patient> Search(string? keyword = null)
    {
        using var db = new RisDbContext();
        IQueryable<Patient> q = db.Patients;
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim();
            q = q.Where(p => p.Name.Contains(k)
                          || p.PatientNo.Contains(k)
                          || p.IdCard.Contains(k)
                          || p.MedicalRecordNo.Contains(k)
                          || p.Phone.Contains(k));
        }
        return q.OrderByDescending(p => p.Id).Take(500).ToList();
    }

    public static Patient? GetById(int id)
    {
        using var db = new RisDbContext();
        return db.Patients.Find(id);
    }

    public static (bool Ok, string Message, Patient? Patient) Create(Patient patient)
    {
        if (string.IsNullOrWhiteSpace(patient.Name))
            return (false, "患者姓名不能为空", null);

        patient.PatientNo = GeneratePatientNo();
        patient.CreatedAt = DateTime.Now;

        using var db = new RisDbContext();
        db.Patients.Add(patient);
        db.SaveChanges();
        AuditService.Log("新增患者", $"{patient.PatientNo} {patient.Name}");
        return (true, "患者登记成功", patient);
    }

    public static (bool Ok, string Message) Update(Patient patient)
    {
        if (string.IsNullOrWhiteSpace(patient.Name))
            return (false, "患者姓名不能为空");

        using var db = new RisDbContext();
        var existing = db.Patients.Find(patient.Id);
        if (existing is null) return (false, "患者不存在");

        existing.Name = patient.Name;
        existing.Gender = patient.Gender;
        existing.BirthDate = patient.BirthDate;
        existing.Age = patient.Age;
        existing.IdCard = patient.IdCard;
        existing.Phone = patient.Phone;
        existing.MedicalRecordNo = patient.MedicalRecordNo;
        db.SaveChanges();
        AuditService.Log("修改患者", $"{existing.PatientNo} {existing.Name}");
        return (true, "患者信息已更新");
    }

    private static string GeneratePatientNo()
    {
        string prefix = "P" + DateTime.Now.ToString("yyyyMMdd");
        using var db = new RisDbContext();
        var max = db.Patients
            .Where(p => p.PatientNo.StartsWith(prefix))
            .Select(p => p.PatientNo)
            .ToList()
            .Select(no => int.TryParse(no.Substring(prefix.Length), out int n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max();
        return prefix + (max + 1).ToString("D3");
    }
}
