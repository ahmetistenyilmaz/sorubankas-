namespace SoruBankasi.Models;

public class Subject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public ICollection<Test> Tests { get; set; } = new List<Test>();
}
