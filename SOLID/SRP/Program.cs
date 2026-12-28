using SRP.Good;

var employee = new EmployeeData
{
    Name = "Ana",
    HourlyRate = 120m,
    HoursWorked = 45
};

// Instancia apenas o que cada fluxo precisa
var payCalculator = new PayCalculator();
var hourReporter = new HourReporter();
var employeeSaver = new EmployeeSaver();

decimal payment = payCalculator.CalculatePay(employee);
string report = hourReporter.ReportHours(employee);
employeeSaver.SaveEmployee(employee);

Console.WriteLine($"pagamento: {payment:C}");
Console.WriteLine(report);