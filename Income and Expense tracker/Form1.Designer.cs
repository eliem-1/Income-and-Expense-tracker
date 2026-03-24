using Microsoft.Data.SqlClient;
using System.Data;

namespace FinanceTrackerPro;

public partial class Form1 : Form
{
    private readonly string _connStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\FinanceDB.mdf;Integrated Security=True;TrustServerCertificate=True";

    public Form1()
    {
        InitializeComponent();
        _ = LoadData(); // Refresh on app start
    }

    private async void btnSave_Click(object sender, EventArgs e)
    {
        if (cbType.SelectedItem == null || numAmount.Value <= 0) return;

        var t = new Transaction
        {
            Type = cbType.SelectedItem.ToString()!,
            Amount = numAmount.Value,
            Category = cbCategory.SelectedItem?.ToString() ?? "General"
        };

        await SaveToDb(t);
        await LoadData();
        numAmount.Value = 0;
    }

    private async Task SaveToDb(Transaction t)
    {
        using var conn = new SqlConnection(_connStr);
        const string sql = "INSERT INTO Transactions (Type, Category, Amount) VALUES (@type, @cat, @amt)";
        var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@type", t.Type);
        cmd.Parameters.AddWithValue("@cat", t.Category);
        cmd.Parameters.AddWithValue("@amt", t.Amount);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    private async Task LoadData()
    {
        using var conn = new SqlConnection(_connStr);
        var cmd = new SqlCommand("SELECT Id, Type, Category, Amount, DateCreated FROM Transactions ORDER BY DateCreated DESC", conn);
        var dt = new DataTable();

        await conn.OpenAsync();
        dt.Load(await cmd.ExecuteReaderAsync());
        dgvHistory.DataSource = dt;

        // LINQ for real-time totals
        decimal inc = dt.AsEnumerable().Where(r => r.Field<string>("Type") == "Income").Sum(r => r.Field<decimal>("Amount"));
        decimal exp = dt.AsEnumerable().Where(r => r.Field<string>("Type") == "Expense").Sum(r => r.Field<decimal>("Amount"));

        lblIncome.Text = $"Total Income: ${inc:N2}";
        lblExpense.Text = $"Total Expenses: ${exp:N2}";
    }
}