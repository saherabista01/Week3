using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;


    class Class2
    {
    static void Main()
    {
        Console.WriteLine("Enter your age:");
        int age = Convert.ToInt32(Console.ReadLine());

        if (age<13)
        {
            Console.WriteLine("child");
        }
        else if(age >13 && age <=19)
        {
            Console.WriteLine("Teenagee");
        }
        else
        {
            Console.WriteLine("Adult");
        }
    }
    }

