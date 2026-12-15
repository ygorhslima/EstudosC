struct Carro
{
    public string marca;
    public string modelo;
    public string cor;

    public Carro(string marca, string modelo, string cor)
    {
        this.marca = marca;
        this.modelo = modelo;
        this.cor = cor;
    }
    public void Info()
    {
        Console.WriteLine($"marca: {this.marca}");
        Console.WriteLine($"modelo: {this.modelo}");
        Console.WriteLine($"cor: {this.cor}");
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Carro[] carros = new Carro[2];
        carros[0].marca = "VW";
        carros[0].modelo = "Nivus";
        carros[0].cor = "Cinza";
    
        carros[1].marca = "Fiat";
        carros[1].modelo = "Uno";
        carros[1].cor = "Azul";
        
        for(int i = 0; i < carros.Length; i++)
        {
            carros[i].Info();
        }
    }
}