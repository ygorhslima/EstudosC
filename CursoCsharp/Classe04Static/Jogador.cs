namespace Classe04Static
{
    public static class Jogador
    {
        public static int Energia {get;set;}
        public static bool Vivo {get;set;}
        public static string ?Nome {get;set;}

        public static void IniciarJogador(string nome)
        {
            Energia=100;
            Vivo=true;
            Nome=nome;
        }
        public static void Info()
        {
            Console.WriteLine($"Nome: {Nome}\nEnergia: {Energia}\nestá vivo?: {Vivo}");
        }
    }
}