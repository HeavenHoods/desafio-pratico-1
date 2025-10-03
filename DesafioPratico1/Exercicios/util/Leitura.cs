using System.Globalization;

namespace DesafioPratico1.Exercicios.util;

internal class Leitura
{
    public static string Ler()
    {
        while (true)
        {
            var s = Console.ReadLine();
            if (s != null)
            {
                s = s.Trim();
            }
            if (!string.IsNullOrEmpty(s))
            {
                return s;
            }
            Console.Write("Entrada vazia. Tente novamente: ");
        }
    }

    public static double LerDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.CurrentCulture, out var value))
            {
                return value;
            }
            Console.WriteLine("Valor inválido. Tente novamente.");
        }
    }
}
