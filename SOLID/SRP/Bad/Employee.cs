namespace SRP.Bad;

public class Employee
{
    public string Name { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public int HoursWorked { get; set; }

    // Ator: CFO (Contabilidade)
    public decimal CalculatePay()
    {
        var regularHours = RegularHours();
        return regularHours * HourlyRate;
    }

    // Ator: COO (RH)
    public string ReportHours()
    {
        var regularHours = RegularHours();
        return $"Funcionário {Name}: {regularHours}h regulares registradas.";
    }

    // Ator: CTO (DBA / Persistência)
    public void Save()
    {
        // Simula gravação no banco de dados
        Console.WriteLine($"Salvando {Name} no banco...");
    }

    // Regra interna compartilhada de forma perigosa
    private int RegularHours()
    {
        // Ex.: regra de corte de horas que o CFO pode alterar
        return Math.Min(HoursWorked, 40);
    }
}