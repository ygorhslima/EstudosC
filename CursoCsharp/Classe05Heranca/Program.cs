namespace Classe05Heranca;

public class Veiculo
{
    public int VelMax {get;set;}
    public bool Ligado {get;set;}

    public void Ligar()
    {
        Ligado = true;
    }
    public void Desligar()
    {
        Ligado = false;
    }
}


public class Carro : Veiculo
{
    public string Nome {get;set;}
    public string Cor {get;set;}
    public int Rodas {get;set;}

    public Carro(string nome, string cor)
    {
        Desligar();
        Rodas = 4;
        VelMax = 120;
        Nome = nome;
        Cor = cor;
    }

    public void Info()
    {
        Console.WriteLine($"Cor: {Cor}");
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Rodas: {Rodas}");
        Console.WriteLine($"Vel.Máxima: {VelMax}");
        Console.WriteLine($"Ligado?: {(Ligado ? "sim":"não")}");
    }
}


public class Program
{
    public static void Main(string[] args)
    {
        Carro c1 = new Carro("Rapidão","Vermelho");
        c1.Info();
    }
}