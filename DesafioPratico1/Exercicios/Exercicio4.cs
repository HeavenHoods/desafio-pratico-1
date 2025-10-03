namespace DesafioPratico1.Exercicios;

internal class Exercicio4
{
    public static void Exercicio()
    {
        Console.Write("Digite uma ou mais palavras: ");
        var input = Console.ReadLine() ?? string.Empty;
        var count = 0;
        foreach (var ch in input)
        {
            if (!char.IsWhiteSpace(ch))
            {
                count++;
            }
        }
        Console.WriteLine($"Quantidade de caracteres (sem espaços): {count}");
    }
}
