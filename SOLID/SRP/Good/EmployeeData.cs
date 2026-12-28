namespace SRP.Good;

// 1. Estrutura de dados compartilhada (sem regras de negócio dos atores)
public sealed class EmployeeData
{
    public required string Name { get; init; }
    public required decimal HourlyRate { get; init; }
    public required int HoursWorked { get; init; }
}
