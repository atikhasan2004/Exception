
using System;
class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter the first number a is: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Enter the second number b is: ");
            int b = int.Parse(Console.ReadLine());
            int result = a/b;
            Console.WriteLine($"Result: {result}");
        }
        catch(Exception ex)// DivideByZeroException
        {
            Console.WriteLine("Error.");
        }    

    }
}
