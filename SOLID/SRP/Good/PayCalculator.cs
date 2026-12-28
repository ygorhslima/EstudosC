using System;

namespace SRP.Good;

// 2. Ator: CFO (Contabilidade)
public sealed class PayCalculator
{
    public decimal CalculatePay(EmployeeData data)
    {
        var regularHours = CalculateRegularHoursForPayroll(data.HoursWorked);
        return regularHours * data.HourlyRate;
    }

    private static int CalculateRegularHoursForPayroll(int hoursWorked)
        => Math.Min(hoursWorked, 40);
}