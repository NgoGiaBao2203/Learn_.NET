using Bmi;

namespace BmiTester
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var bmi = BmiCalculator.GetBmi(70, 1.7);
            //type inferent - ngầm suy luận ta data type
            Console.WriteLine($"BMI: {bmi}");
        }
    }
}
