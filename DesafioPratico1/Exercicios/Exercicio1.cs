namespace DesafioPratico1.Exercicios;
using util;

internal class Exercicio1
{
    public static void Exercicio()
    {
        Console.Write("Digite seu nome: ");
        var name = Leitura.Ler();
        Console.WriteLine($"Olá, {name}! Seja muito bem-vindo!");
    }
}
