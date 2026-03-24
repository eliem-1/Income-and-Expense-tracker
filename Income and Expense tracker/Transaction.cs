namespace FinanceTrackerPro;

public class Transaction
{
    public int Id { get; set; }
    public string Type { get; set; } = "Expense";
    public string Category { get; set; } = "General";

    // C# 14 'field' keyword for easy validation
    public decimal Amount
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }

    public DateTime Date { get; set; } = DateTime.Now;
}