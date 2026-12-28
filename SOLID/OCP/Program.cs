
using OCP.Good;

var calculator = new FinancialReportCalculator();

var presenters = new Dictionary<string, IFinancialReportPresenter>
{
    ["web"] = new WebReportPresenter(),
    ["pdf"] = new PdfReportPresenter(),
    ["excel"] = new ExcelReportPresenter()
};

foreach (var (format, presenter) in presenters)
{
    var controller = new FinancialReportController(calculator, presenter);
    var output = controller.GenerateReport("2026-Q4", 150_000m, 92_000m);

    Console.WriteLine($"=== {format.ToUpperInvariant()} ===");
    Console.WriteLine(output);
    Console.WriteLine();
}