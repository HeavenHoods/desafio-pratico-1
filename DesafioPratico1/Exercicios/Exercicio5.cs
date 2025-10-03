namespace DesafioPratico1.Exercicios;

using System.Text.RegularExpressions;
using util;

internal class Exercicio5
{
    private static readonly Regex MeuRegex = new(@"^[A-Za-z]{3}[0-9]{4}$");
    public static void Exercicio()
    {
        Console.Write("Digite a placa do veículo: ");
        var plate = Leitura.Ler().Trim();

        var isValid = MeuRegex.IsMatch(plate);
        Console.WriteLine(isValid ? "Verdadeiro" : "Falso");
    }
}


