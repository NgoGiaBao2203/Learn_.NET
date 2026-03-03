namespace FunctionBasic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PrintList1To100();
            PrintEvensFrom1To100();
            SumList1To100();
            Console.WriteLine($"Sum evens from 1..100 = {SumEvens1To10()}");

        }

        //CHALLENGE #1 (C#1): VIẾT 1 HÀM IN RA CÁC SỐ TỪ 1->100
        //CHALLENGE #2 (C#2): VIẾT HÀM IN RA CÁC SỐ CHẴN TỪ 1 ĐẾN 100
        //      #3 (C#3): VIẾT HÀM TÍNH RA TỔNG CÁCH SỐ TỪ 1..100 => 5050
        //      #4 (C#4): : VIẾT HÀM TÍNH RA TỔNG CÁCH SỐ CHẴN TỪ 1..10 VÀ TẢ VỀ
        static void PrintList1To100()
        {
            Console.WriteLine("The list of number from 1..100");
            for (int i = 1; i <= 100; i++)
                Console.Write("{0}_ ", i);
            Console.WriteLine();
        }

        static void PrintEvensFrom1To100()
        {
            Console.WriteLine("The List of evens numbers from 1 to 100");
            for (int i = 1; i <= 100; i++)
                if (i % 2 == 0)
                    Console.Write($"{i}_");
            Console.WriteLine();
        }

        static void SumList1To100()
        {
            int sum = 0;
            for (int i = 1; i <= 100; i++)
                sum += i;     
            Console.WriteLine("The sum of integer from 1 to 100 = " + sum);
        }
        static int SumEvens1To10()
        {
            int sum = 0;
            for (int i = 1; i <= 10; i++)
                if (i % 2 == 0)
                    sum += i;
            return sum;
                    
        }
    }
}
//HÀM/METHOD LÀ 1 DƠN VỊ CODE, 1 NHÓM CODE CÁC CÂU LỆNH ĐC ĐẶT CHUNG 1 TÊN CHUNG VÀ LÀM 1 VIỆC GÌ ĐÓ
//                      - IN RA 1 KẾT QUẢ GÌ ĐÓ, HÀM VOID
//                      - TRẢ VỀ 1 KẾT QUẢ GÌ ĐÓ, HÀM CÓ RETURN XXX
//HÀM TRUYỀN THÓNG XƯA NAY CHỈ TRẢ VỀ 1 GIÁ TRỊ QUA LỆNH/NGÕ RETURN XX

//C# HỖ TRỌ THÊM: HÀM CÓ THỂ TRẢ GIÁ TRỊ NHỮNG...

//VD: HÀM TÍNH CĂN BẬC 2, GỒM 1 ĐỐNG CÂU LỆNH, ĐC ĐẶT TÊN LÀ
//Java: sqrt()  -> trả về chứ ko in ra
//C#  : sqrt()  -> 