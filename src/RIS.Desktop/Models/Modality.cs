namespace RIS.Desktop.Models;

public class Modality
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string AETitle { get; set; } = "";
    public bool IsActive { get; set; } = true;
}
