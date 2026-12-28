namespace ISP.Good;

public interface ISalaryCalculator
{
    void CalculateSalary();
}

public interface IBenefitsCalculator
{
    void CalculateBenefits();
}

public class FullTimeEmployee : ISalaryCalculator, IBenefitsCalculator
{
    public string Name { get; set; } = string.Empty;

    public void CalculateBenefits()
    {
        Console.WriteLine("Calculate Benefits");
    }

    public void CalculateSalary()
    {
        Console.WriteLine("Calculate Salary");
    }
}

// empregado temporário 
public class ContractEmployee : ISalaryCalculator /*aqui usa somente o salário, e não o benefício*/
{
    public string Name { get; set; } = string.Empty;
 
    public void CalculateSalary()
    {
        Console.WriteLine("Calculate Benefits");
    }
}