using System;

class Program
{
    static bool EhAbundante(int n)
    {
        int soma = 0;

        for (int i = 1; i < n; i++)
        {
            if (n % i == 0)
            {
                soma += i;
            }
        }

        return soma > n;
    }

    static void Main()
    {
        int[] abundantes = new int[20];

        int numero = 1;
        int posicao = 0;

        while (posicao < 20)
        {
            if (EhAbundante(numero))
            {
                abundantes[posicao] = numero;
                posicao++;
            }

            numero++;
        }

        Console.WriteLine("Primeiros 20 números abundantes:");

        for (int i = 0; i < 20; i++)
        {
            Console.WriteLine(abundantes[i]);
        }
    }
}