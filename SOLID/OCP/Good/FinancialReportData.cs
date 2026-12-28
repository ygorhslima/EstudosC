/*

2. Depois: Aplicando o OCP em C# (dependências apontando para dentro)
Seguindo a arquitetura do livro:

Regra de negócio / Modelo (FinancialReportData, FinancialReportCalculator): calcula e entrega os dados prontos.

Contrato de apresentação (IFinancialReportPresenter): define o que o núcleo espera de uma saída.

Controlador / Caso de uso (FinancialReportController): orquestra sem saber se vai virar HTML, PDF ou Excel.

Implementações externas (WebReportPresenter, PdfReportPresenter, ExcelReportPresenter): estendem o sistema sem alterar o núcleo.
*/

using System;

namespace OCP.Good;

// 1. Dados e regra de negócio (fechados para modificação ante novos formatos)
public sealed record FinancialReportData(
    string Period,
    decimal Revenue,
    decimal Expenses)
{
    // resultado líquido = receita - despesa
    public decimal NetIncome => Revenue - Expenses;
}

public sealed class FinancialReportCalculator
{
    // esse método calculará o período, receita e Despesa
    public FinancialReportData Calculate(string period, decimal revenue, decimal expenses)
        => new(period, revenue, expenses);
}

// 2. Interface de apresentação (abstração no centro)
public interface IFinancialReportPresenter
{
    string Present(FinancialReportData report);
}

// 3. Controlador (depende apenas da abstração)
public sealed class FinancialReportController(
    FinancialReportCalculator calculator,
    IFinancialReportPresenter presenter)
{
    public string GenerateReport(string period, decimal revenue, decimal expenses)
    {
        var data = calculator.Calculate(period, revenue, expenses);
        return presenter.Present(data);
    }
}

// 4. Views / Presenters (extensões)
public sealed class WebReportPresenter : IFinancialReportPresenter
{
    public string Present(FinancialReportData report) =>
        $"<html><body><h1>Relatório {report.Period}</h1><p>Lucro: {report.NetIncome:C}</p></body></html>";
}

public sealed class PdfReportPresenter : IFinancialReportPresenter
{
    public string Present(FinancialReportData report) =>
        $"[PDF] {report.Period} -> Receita: {report.Revenue:C} | Despesas: {report.Expenses:C} | Lucro: {report.NetIncome:C}";
}

// Novo formato adicionado SEM alterar Calculator ou Controller
public sealed class ExcelReportPresenter : IFinancialReportPresenter
{
    public string Present(FinancialReportData report) =>
        $"[XLSX] Period={report.Period};Revenue={report.Revenue};Expenses={report.Expenses};Net={report.NetIncome}";
}