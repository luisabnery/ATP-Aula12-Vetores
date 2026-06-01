using System;

class Program2
{
    static int ConverterParaSegundos(
        int horas,
        int minutos,
        int segundos)
    {
        return horas * 3600 +
               minutos * 60 +
               segundos;
    }

    static void Main()
    {
        Console.Write("Horas: ");
        int horas = int.Parse(Console.ReadLine());

        Console.Write("Minutos: ");
        int minutos = int.Parse(Console.ReadLine());

        Console.Write("Segundos: ");
        int segundos = int.Parse(Console.ReadLine());

        int total =
            ConverterParaSegundos(
                horas,
                minutos,
                segundos);

        Console.WriteLine(
            $"Total: {total} segundos");
    }
}