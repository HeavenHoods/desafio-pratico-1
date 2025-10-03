using DesafioPratico1.Exercicios.util;

namespace DesafioPratico1.Exercicios;

internal class Exercicio2
{
    public static void Exercicio()
    {
        Console.Write("Digite seu nome: ");
        var firstName = Leitura.Ler();
        Console.Write("Digite seu sobrenome: ");
        var lastName = Leitura.Ler();
        Console.WriteLine($"Nome completo: {firstName} {lastName}");
    }
}
