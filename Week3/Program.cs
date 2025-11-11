namespace Week3
{
    public class Operators
    {
        public void Add(int a, int b)

        {
            Console.WriteLine("Sum:" +(a+b));
        }
        public void Subtract(int a, int b)
        {
            Console.WriteLine("Difference:" + (a-b));

        }
        public void Multiply(int a, int b)
        {
            Console.WriteLine("Product:" +(a * b));

        }
        public void Divide(int a, int b)
        {
            if (b != 0)
                Console.WriteLine("Division Result:" + ((double)a / b));
            else
                Console.WriteLine("Cannot divide by zero!");
        }
        public void OddEvenFinder(int number)
        {
            string result = (number % 2 == 0) ? "Even Number" : "Odd Number";
            Console.WriteLine(result);
        }
    }
    public class Program
    {
        public static void Main()
        {
            Operators op = new Operators();
            op.Add(8, 5);
            op.Subtract(8, 5);
            op.Multiply(4, 2);
            op.Divide(8, 4);

            Console.WriteLine();
            op.OddEvenFinder(8);
            op.OddEvenFinder(5);
        }
    }
}
