using DesafioPratico1.Exercicios.util;

namespace DesafioPratico1.Exercicios;

internal class Exercicio3
{
    public static void Exercicio()
    {
        Console.WriteLine("Insira dois números do tipo double.");
        var a = Leitura.LerDouble("Primeiro número: ");
        var b = Leitura.LerDouble("Segundo número: ");

        Console.WriteLine($"Soma: {a + b}");
        Console.WriteLine($"Subtração: {a - b}");
        Console.WriteLine($"Multiplicação: {a * b}");
        if (b == 0)
        {
            Console.WriteLine("Divisão: não é possível dividir por zero.");
        }
        else
        {
            Console.WriteLine($"Divisão: {a / b}");
        }
        Console.WriteLine($"Média: {(a + b) / 2}");
    }
}
