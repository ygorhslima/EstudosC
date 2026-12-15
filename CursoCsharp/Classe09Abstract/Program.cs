public abstract class Veiculo
{
    protected int VelMax { get; set; }
    protected int VelAtual { get; set; }
    protected bool Ligado { get; set; }

    public Veiculo()
    {
        Ligado = false;
        VelAtual = 0;
    }

     public void Info()
    {
        Console.WriteLine($"""
        Velocidade Máxima: {VelMax}
        Velocidade Atual: {VelAtual}
        ligado?: {(Ligado ? "sim":"não")}
        """);
    }

    public abstract void Aceleracao(int mult);
}

public class Carro : Veiculo
{
    public Carro()
    {
        VelMax = 120;
    }
    public override void Aceleracao(int mult) => VelMax += 10 * mult;
}

public class Program
{
    public static void Main(string[] args)
    {
        Carro c1 = new Carro();
        c1.Aceleracao(10);
        c1.Info();
    }
}