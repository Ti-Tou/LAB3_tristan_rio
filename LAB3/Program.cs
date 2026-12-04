using System;

namespace LAB3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            string firstSubject = "Java";
            string secondSubject = "C#";
            Console.WriteLine("learning "+ firstSubject);

            Console.WriteLine($"then we can use {secondSubject}");


            string college = "  EFREI   ";

            string trimedCollege = college.Trim();
            Console.WriteLine(trimedCollege);


            string company = "ibm";

            Console.WriteLine(company.ToUpper());


            int x = 1 ;
            decimal y = 1.5M;
            double z = 56.67;
            float a =89.5f;

            
        }
    }
}