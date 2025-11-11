using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    class Class4
    {
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a number (N):");
        int N = int.Parse(Console.ReadLine());
        int sum = 0;

        for (int i = 1; i <= N; i++)
        {
            sum += i;

        }
        Console.WriteLine($"Sum from 1 to {N}= {sum}");
        Console.WriteLine("\nNumbers from 1 to 20 (skipping multiples of 4, stopping at 15):");
        int num = 1;
        while (num<=20)
        {
            if(num%4 ==0)
            {
                num++;
                continue;
            }
            if (num == 15)
                break;
            Console.WriteLine(num + " ");
            num++;
        }
        Console.WriteLine();

        int[] numbers = { 10, 20, 30, 40, 50 };
        int total = 0;

        foreach (int value in numbers)
        {
            total += value;
        }
        Console.WriteLine($"\nSum of array elements ={total}");
   }
   }

