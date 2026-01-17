
using System;
class Program
{
    static void Main()
    {
        //Console.Write("Введите n: ");
        //int n = int.Parse(Console.ReadLine());

        int h1 = 0, h2 = 0;

        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Sport 1 {i}");
            h1 += int.Parse(Console.ReadLine());

        }
        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Sport 2 {i}");
            h2 += int.Parse(Console.ReadLine());

        }

        Console.WriteLine($"Perviy: {h1}, Vtoroy: {h2}.");
    }
}