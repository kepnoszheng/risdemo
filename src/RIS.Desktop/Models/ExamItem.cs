using System.ComponentModel.DataAnnotations.Schema;

namespace RIS.Desktop.Models;

public class ExamItem
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public int ModalityId { get; set; }
    public Modality? Modality { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;

    [NotMapped]
    public string ModalityName => Modality?.Name ?? "";
}
