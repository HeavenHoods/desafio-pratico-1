using DesafioPratico1.Exercicios;
using System;
using System.Globalization;
using System.Text.RegularExpressions;

while (true)
{
    Console.Clear();
    Console.WriteLine("=== Desafio prático - Setup do ambiente e Fundamentos do C# ===");
    Console.WriteLine("1) Boas-vindas personalizada");
    Console.WriteLine("2) Concatenar nome e sobrenome");
    Console.WriteLine("3) Operações com dois números (double)");
    Console.WriteLine("4) Contagem de caracteres (ignorando espaços)");
    Console.WriteLine("5) Validar placa brasileira (até 2018)");
    Console.WriteLine("6) Exibir data atual em diferentes formatos");
    Console.WriteLine("0) Sair");
    Console.Write("Escolha uma opção: ");
    var option = Console.ReadLine()?.Trim();

    Console.WriteLine();

    switch (option)
    {
        case "1":
            Exercicio1.Exercicio();
            break;
        case "2":
            Exercicio2.Exercicio();
            break;
        case "3":
            Exercicio3.Exercicio();
            break;
        case "4":
            Exercicio4.Exercicio();
            break;
        case "5":
            Exercicio5.Exercicio();
            break;
        case "6":
            Exercicio6.Exercicio();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Opção inválida.");
            Pause();
            continue;
    }

    Pause();
}
static void Pause()
{
    Console.WriteLine();
    Console.Write("Pressione Enter para continuar...");
    Console.ReadLine();
}