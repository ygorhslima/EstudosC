using System;

namespace OCP.Bad;


public sealed record FinancialReportData(
    string Period,
    decimal Revenue,
    decimal Expenses);

    
public sealed class FinancialReportService
{
    public string Generate(FinancialReportData data, string format)
    {
        return format switch
        {
            "web" => $"<html><body><h1>Relatório {data.Period}</h1><p>Lucro: {data.Revenue - data.Expenses:C}</p></body></html>",
            "pdf" => $"[PDF] Período: {data.Period} | Receita: {data.Revenue:C} | Despesas: {data.Expenses:C}",
            _ => throw new NotSupportedException($"Formato '{format}' não suportado.")
        };
    }
}
