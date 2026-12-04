using System;

namespace LAB
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");

            Person paul = new Person("paul", "paul@gmail.com", "10 rue du montargie", 2006);
            paul.ShowPersonInfo();
        }
    }
}