// See https://aka.ms/new-console-template for more information
using System;

public class Quiz
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Pergunta 1: Qual a cor do céu 1)Azul 2)Verde 3)Branco");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int number))
        {
            if (number == 1)
            {
                Console.WriteLine("Pergunta 2: Qual a cor da terra? 1)Amarelo 2)Marrom 3)vermelho");
                string input2 = Console.ReadLine();
                if (int.TryParse(input2, out int number2))
                {
                    if (number2 == 2) { Console.Write("Parabéns"); }
                }

            }
            else
            {
                Console.WriteLine("Errou");
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida. Digite um número inteiro.");
        }

        Console.ReadKey(); // Para pausar a execução e ver a saída
    }
}