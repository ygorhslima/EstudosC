namespace Classe06ConstrutorBase;

public class Veiculo
{
    public int VelMax { get; set; }
    public bool Ligado { get; set; }
    
    private int rodas;
    public int Rodas { 
        get => rodas;
        set
        {
            if(value > 40)
            {
                rodas = 40;
            }
            else if(value < 0)
            {
                rodas = 0;
            }
            else
            {
                rodas = value;
            }
        } 
    }

    public Veiculo(int Rodas)
    {
        this.Rodas = Rodas;
    }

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
    public string Nome { get; set; }
    public string Cor { get; set; }

    public Carro(string Nome, string Cor, int Rodas) : base(Rodas)
    {
        Desligar();
        VelMax = 120;
        this.Nome = Nome;
        this.Cor = Cor;
        this.Rodas = Rodas;
    }

    public void Info()
    {
        Console.WriteLine($"Cor: {Cor}");
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Rodas: {Rodas}");
        Console.WriteLine($"Vel.Máxima: {VelMax}");
        Console.WriteLine($"Ligado?: {(Ligado ? "sim" : "não")}");
    }
}

public class CarroCombate : Carro
{
    public int Municao {get;set;}

    public CarroCombate(string Nome, string Cor, int Rodas) : base(Nome, Cor, Rodas)
    {
        Municao = 100;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Carro c1 = new Carro("Rapidão", "Vermelho",4);
        CarroCombate c2 = new CarroCombate("Monstrão","Verde",6);
        c1.Info();
        c2.Info();
    }
}