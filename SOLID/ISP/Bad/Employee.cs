using System;

namespace ISP.Bad;

public interface IEmployee
{
    string Name {get;set;}
    void CalculateSalary();
    void CalculateBenefits();
};

public class FullTimeEmployee : IEmployee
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
public class ContractEmployee : IEmployee
{
    public string Name { get; set; } = string.Empty;

    // empregado temporário Não tem benefício, ou seja, isto é um método que ele não deveria implementar
    public void CalculateBenefits()
    {
        Console.WriteLine("Calculate Benefits");
    }

    public void CalculateSalary()
    {
        Console.WriteLine("Calculate Salary");
    }
}
