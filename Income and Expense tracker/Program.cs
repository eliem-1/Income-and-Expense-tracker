using Income_and_Expense_tracker;

static void Main()
{
    ApplicationConfiguration.Initialize();

    // Forces the modern Dark Mode theme for WinForms
    Application.SetColorMode(SystemColorMode.Dark);

    Application.Run(new Form1());
}