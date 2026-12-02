using Microsoft.EntityFrameworkCore;
using RIS.Desktop.Data;
using RIS.Desktop.Models;

namespace RIS.Desktop.Services;

public static class DictionaryService
{
    public static List<Department> GetDepartments()
    {
        using var db = new RisDbContext();
        return db.Departments.Where(d => d.IsActive).OrderBy(d => d.Code).ToList();
    }

    public static List<Modality> GetModalities()
    {
        using var db = new RisDbContext();
        return db.Modalities.Where(m => m.IsActive).OrderBy(m => m.Code).ToList();
    }

    public static List<ExamItem> GetExamItems(int? modalityId = null)
    {
        using var db = new RisDbContext();
        IQueryable<ExamItem> q = db.ExamItems.Include(x => x.Modality).Where(x => x.IsActive);
        if (modalityId.HasValue) q = q.Where(x => x.ModalityId == modalityId.Value);
        return q.OrderBy(x => x.Code).ToList();
    }
}
