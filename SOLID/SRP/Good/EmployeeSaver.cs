using System;

namespace SRP.Good;

// 4. Ator: CTO (Persistência / DBA)
public sealed class EmployeeSaver
{
    public void SaveEmployee(EmployeeData data)
    {
        // Aqui entra EF Core, Dapper, Stored Procedure, etc.
        Console.WriteLine($"Persistindo {data.Name} na tabela Employees...");
    }
}