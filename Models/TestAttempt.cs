namespace SoruBankasi.Models;

public class TestAttempt
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int TestId { get; set; }
    public Test Test { get; set; } = null!;
    public int CorrectCount { get; set; }
    public int TotalCount { get; set; }
    public int Percentage { get; set; }
    public DateTime TakenAt { get; set; }
}
