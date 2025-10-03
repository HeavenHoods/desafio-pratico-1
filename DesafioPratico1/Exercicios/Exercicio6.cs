using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DesafioPratico1.Exercicios;

internal class Exercicio6
{
    public static void Exercicio()
    {
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");
        CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("pt-BR");

        var now = DateTime.Now;

        Console.WriteLine("Escolha o formato de exibição:");
        Console.WriteLine("1) Completo (dia, data, mês, ano, hora:min:seg)");
        Console.WriteLine("2) Apenas data (dd/MM/yyyy)");
        Console.WriteLine("3) Apenas hora (HH:mm:ss)");
        Console.WriteLine("4) Data com mês por extenso");
        Console.Write("Opção: ");
        var opt = Console.ReadLine()?.Trim();

        Console.WriteLine();

        switch (opt)
        {
            case "1":
                Console.WriteLine(now.ToString("F", CultureInfo.CurrentCulture));
                break;
            case "2":
                Console.WriteLine(now.ToString("dd/MM/yyyy"));
                break;
            case "3":
                Console.WriteLine(now.ToString("HH:mm:ss"));
                break;
            case "4":
                Console.WriteLine(now.ToString("dd 'de' MMMM 'de' yyyy", CultureInfo.CurrentCulture));
                break;
            default:
                Console.WriteLine("Opção inválida!");
                break;
        }
    }
}