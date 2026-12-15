public class Carro
{
    private int velMax;
    public int VelMax{
        get{
            return velMax;
        }
        set{
            if (value < 0){
                velMax = 0;
            }
            else if (value > 300){
                velMax = 300;
            }
            else{
                velMax = value;
            }
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Carro c1 = new Carro();
        c1.VelMax = 200;
        Console.WriteLine($"Velocidade: {c1.VelMax}");
    }
}