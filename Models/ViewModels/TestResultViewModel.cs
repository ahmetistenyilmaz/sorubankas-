namespace SoruBankasi.Models.ViewModels;

public class QuestionResultItem
{
    public string Content { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    public string SelectedOption { get; set; } = string.Empty;
    public string CorrectOption { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }

    public string GetOptionText(string opt) => opt switch
    {
        "A" => OptionA,
        "B" => OptionB,
        "C" => OptionC,
        "D" => OptionD,
        _ => string.Empty
    };
}

public class TestResultViewModel
{
    public string TestName { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int SubjectId { get; set; }
    public List<QuestionResultItem> Results { get; set; } = new();
    public int CorrectCount => Results.Count(r => r.IsCorrect);
    public int TotalCount => Results.Count;
    public int Percentage => TotalCount > 0 ? (int)Math.Round((double)CorrectCount / TotalCount * 100) : 0;
}
