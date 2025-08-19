using System;

namespace week2.Converting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Give me a number with a decimal.");
            double parseddouble = double.Parse(Console.ReadLine());
            Console.WriteLine("You entered: " + parseddouble);
            int convertedint = (int)parseddouble;
            Console.WriteLine("I will now convert it into an Integer: " + convertedint + ". As you can see we lost the decimal.");
            Console.WriteLine("However, if we use a float instead of an Integer we can keep the deciaml (provided the number is not too big).");
            float convertedfloat = (float)parseddouble;
            Console.WriteLine("I will now convert it into a Float: " + convertedfloat + ".");


        }
    }
}
