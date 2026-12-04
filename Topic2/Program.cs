
namespace Topic2;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        double lbValue = 32; 
        double kgValue = ConvertLBtoKG(lbValue);
    }

    public static double ConvertLBtoKG(double lb)
    {
        double kg = lb/2.20462262;
        return kg;
    }
}
