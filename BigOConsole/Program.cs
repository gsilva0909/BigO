using System;

class Program
{
    static void Main()
    {
        int opcao;

        do
        {
            Console.Clear();

            Console.WriteLine("====================================");
            Console.WriteLine(" Trabalho Feito por:");
            Console.WriteLine(" Guilherme Silva");
            Console.WriteLine(" Savio Cardoso");
            Console.WriteLine(" João Dias");
            Console.WriteLine("====================================");
            Console.WriteLine("\n");
            Console.WriteLine("====================================");
            Console.WriteLine(" DEMONSTRAÇÃO DE COMPLEXIDADE BIG O ");
            Console.WriteLine("====================================");
            Console.WriteLine("1 - O(1)  - Constante");
            Console.WriteLine("2 - O(log n) - Logarítmica");
            Console.WriteLine("3 - O(n)  - Linear");
            Console.WriteLine("4 - O(n²) - Quadrática");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("====================================");

            Console.Write("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            if (opcao != 0)
            {
                Console.Write("Digite o tamanho do vetor (n): ");
                int n = int.Parse(Console.ReadLine());

                Console.WriteLine("\nExecutando...\n");

                switch (opcao)
                {
                    case 1:
                        ComplexidadeConstante(n);
                        break;

                    case 2:
                        ComplexidadeLogaritmica(n);
                        break;

                    case 3:
                        ComplexidadeLinear(n);
                        break;

                    case 4:
                        ComplexidadeQuadratica(n);
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                Console.ReadKey();
            }

        } while (opcao != 0);
    }

    static int[] CriarVetor(int n)
    {
        int[] vetor = new int[n];

        for (int i = 0; i < n; i++)
        {
            vetor[i] = i + 1;
        }

        return vetor;
    }

    static void ComplexidadeConstante(int n)
    {
        int[] vetor = CriarVetor(n);
        int operacoes = 1;

        Console.WriteLine("Exemplo de Complexidade O(1) - Constante");
        Console.WriteLine("Acessamos apenas um elemento do vetor.");

        int elemento = vetor[0];

        Console.WriteLine($"Elemento acessado: {elemento}");
        Console.WriteLine($"Número de operações: {operacoes}");
    }

    static void ComplexidadeLogaritmica(int n)
    {
        int[] vetor = CriarVetor(n);
        int operacoes = 0;

        int indice = vetor.Length - 1;

        while (indice > 0)
        {
            indice = indice / 2;
            operacoes++;
        }

        Console.WriteLine("Exemplo de Complexidade O(log n) - Logarítmica");
        Console.WriteLine("O índice do vetor é reduzido pela metade a cada passo.");
        Console.WriteLine($"Número de operações: {operacoes}");
    }

    static void ComplexidadeLinear(int n)
    {
        int[] vetor = CriarVetor(n);
        int operacoes = 0;

        for (int i = 0; i < vetor.Length; i++)
        {
            operacoes++;
        }

        Console.WriteLine("Exemplo de Complexidade O(n) - Linear");
        Console.WriteLine("Percorremos todos os elementos do vetor.");
        Console.WriteLine($"Número de operações: {operacoes}");
    }

    static void ComplexidadeQuadratica(int n)
    {
        int[] vetor = CriarVetor(n);
        int operacoes = 0;

        for (int i = 0; i < vetor.Length; i++)
        {
            for (int j = 0; j < vetor.Length; j++)
            {
                operacoes++;
            }
        }

        Console.WriteLine("Exemplo de Complexidade O(n²) - Quadrática");
        Console.WriteLine("Comparamos cada elemento do vetor com todos os outros.");
        Console.WriteLine($"Número de operações: {operacoes}");
    }
}