
using Classe04Static;

public class Program
{
    public static void Main(string[] args)
    {
        Jogador.IniciarJogador("joao");
        Jogador.Info();

        Inimigo i1 = new Inimigo("Doido");
        Inimigo i2 = new Inimigo("Maluco");
        Inimigo i3 = new Inimigo("Pirado");
    
        // todos os inimigos estarão em alerta
        Inimigo.alerta = true;
        i1.Info();
        i2.Info();
        i3.Info();
    }
}