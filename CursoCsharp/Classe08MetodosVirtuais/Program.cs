public abstract class Base
{
    public virtual void Info()
    {
        Console.WriteLine("Base");
    }
}

class Derivada1 : Base
{
    public override void Info()
    {
        Console.WriteLine("Derivada 1");
    }
}

class Derivada2 : Derivada1
{
    public override void Info()
    {
        Console.WriteLine("Derivada 2");
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Derivada1 derivada1 = new Derivada1();
        Derivada2 derivada2 = new Derivada2();
        derivada1.Info();
        derivada2.Info();
    }
}