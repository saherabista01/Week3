using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


class Class5
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Enter a number:");
            String input = Console.ReadLine();
            int number = Convert.ToInt32(input);
            Console.WriteLine("you entered:" + number);

        }
        catch(FormatException)
        {
            Console.WriteLine("Invalid number format");

        }
        finally
        {
            Console.WriteLine("Program Executed");
        }
        try
        {
            Console.WriteLine("\nEnter Your Password:");
            string password = Console.ReadLine();

            if (password.Length <6)
            {
                throw new Exception("Password must be at least 6 characters.");
            }
            Console.WriteLine("Password satisfied the requirements");
            }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }

}