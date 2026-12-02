using System.ComponentModel.DataAnnotations.Schema;

namespace RIS.Desktop.Models;

public class Patient
{
    public int Id { get; set; }
    public string PatientNo { get; set; } = "";
    public string Name { get; set; } = "";
    public Gender Gender { get; set; }
    public DateTime? BirthDate { get; set; }
    public int? Age { get; set; }
    public string IdCard { get; set; } = "";
    public string Phone { get; set; } = "";
    public string MedicalRecordNo { get; set; } = "";
    public DateTime CreatedAt { get; set; }

    [NotMapped]
    public string GenderText => Gender.Text();

    [NotMapped]
    public string DisplayName => $"{Name}（{PatientNo}）";
}
