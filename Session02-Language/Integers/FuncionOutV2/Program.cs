using System.Diagnostics.Metrics;

namespace FuncionOutV2
{
    internal class Program
    {

        //CHALLENGE #1: VIẾT HÀM TRẢ VỀ:
        //TỔNG CÁC SỐ TỪ 1...10       
        //SỐ LƯỢNG CÁC SỐ CHẴN TỪ 1...10
        //SỐ LƯỢNG CÁC SỐ CHẲN 1...10
        //TỔNG CÁC SỐ LẺ TỪ 1...10
        //SỐ LƯỢNG CÁC SỐ LẺ 1...10
        //EXPECTED VALUE: 55, 30, 5, 25, 5

        //static void Main(string[] args)
        //{
        //    //có 3 cách xài out
        //    //khai báo biến lẻ như bình thường; và gán sẵn value cho biến
        //    int sumA = 1000, sumE = 2000, countE = 3000, sumO = 4000, countO = 5000; //NGÁO
        //    //GÁN GIÁ TRỊ LÀM GÌ, ĐẰNG NÀO CX GỌI RETURN
        //    sumA = ComputeOnNumber(out sumE, out countE, out sumO, out countO);
        //    Console.WriteLine($"Sum All: {sumA} | Sum Evens: {sumE} | count Evens: {countE} | Sum Odds: {sumO} | Count Odds: {countO}");
        //}

        //static void Main(string[] args)
        //{
        //    //có 3 cách xài out
        //    //cách 2 khai báo biến lẻ như bình thường; và ko gán value, vì xíu sẽ nhận về
        //    int sumA, sumE, countE, sumO, countO; 
        //    sumA = ComputeOnNumber(out sumE, out countE, out sumO, out countO);
        //    Console.WriteLine($"Sum All: {sumA} | Sum Evens: {sumE} | count Evens: {countE} | Sum Odds: {sumO} | Count Odds: {countO}");
        //}

        static void Main(string[] args)
        {
            int sumAll = ComputeOnNumber(out int sumE, out int countE, out int sumO, out int countO);
            //XÀI HÀM, GỌI HÀM, TIỆN ĐG KHAI BÁO BIENS HỨNG VALUE TRẢ VỀ QUA THAM CHIẾU/THAM SỐ
            //in result 
            Console.WriteLine($"Sum All: {sumAll} | Sum Evens: {sumE} | count Evens: {countE} | Sum Odds: {sumO} | Count Odds: {countO}");
        }

        static int ComputeOnNumber(out int sumEvens, out int countEvens, out int sumtOdds, out int countOdds)
        {
            sumEvens = 0;
            countEvens = 0;
            sumtOdds = 0;
            countOdds = 0;
            int sumAll = 0; //biến dành cho return đường chánh đạo
            //1 lần duyệt for, hỏi đủ các câu
            for (int i = 1; i <= 10; i++)
            {
                //gặp i là sum => sumAll
                sumAll += i;
                //hoit có chẵn hay ko, thì cộng và đếm
                if (i % 2 == 0)
                {
                    sumEvens += i; //chẵn thì tính tổng chẵn
                    countEvens++; //chẵn thì đếm luôn
                }
                else //số lẻ theo đường lẻ
                {
                    sumtOdds += i; //lẻ thì tính tổng lẻ
                    countOdds++; ; //lẻ thì đếm luôn 
                }

            }
            return sumAll;
        }
    }
}
