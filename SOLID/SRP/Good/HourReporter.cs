using System;

namespace SRP.Good;

// 3. Ator: COO (RH)
public sealed class HourReporter
{
    public string ReportHours(EmployeeData data)
    {
        var regularHours = CalculateRegularHoursForReport(data.HoursWorked);
        return $"Funcionário {data.Name}: {regularHours}h regulares no relatório.";
    }

    private static int CalculateRegularHoursForReport(int hoursWorked)
        => Math.Min(hoursWorked, 40);
}