using Bmi;

namespace BmiTerter
{
    internal class Program
    {
        static void Main(string[] args)
        {
           //double bmi = BmiCalculator.GetBmi(70, 1.7);
           var bmi = BmiCalculator.GetBmi(70, 1.7);
            //var: làm biến khai báo data type
            //nhưng phải gán giá trị ngay cho biến ko xác định data type ngay lúc khai báo!!!
            //biến mang data type là value đc gán vào
            //bmi chính là double, do value đưa cho nó là double
            //kĩ thuật gọi là type inferent - suy luận ngầm kiểu data type của 1 biến.

            Console.WriteLine($"Bmi (70, 1m7): {bmi}");
       
        }
    }
}
