namespace FunctionOut
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DoSumThingV2(500);
        }
        static void DoSumThingV2(in int n)
        {                       //IN KHIẾN THAM SỐ ĐẦU VÀO THÀNH READONLY, CHỈ XÀI MÀ KO ĐC SỬA
                                //ĐẢM BẢO ĐẦU VÀO GIỮ NGUYÊN NHƯ Ý ĐỊNH TRUYỀN VÀO HÀM
            //in các số từ 1...n
            //n = 1000;   //READ ONLY, CẤM SỬA
            Console.WriteLine("The list of number from 1 to " + n);
            for (int i = 1; i <= n; i++)
            {
                Console.Write($"{i} ");
            }
            Console.WriteLine();

            //static void Main(string[] args)
            //{
            //    int x = 2005;
            //    DoSumThing(x);
            //    Console.WriteLine("x after calling method: {0}", x);
            //}
            //                              nơi gửi cho 1 biến, thực ra chỉ xin value
            static void DoSumThing(int n) //truyền tham trị - pass by value
            {
                //thay đỏi trê n biến n, thì chỉ là thay đổi trong n, ko ảnh hưởng đến cái biến mà đã từng đưa value cho n; ko ảnh hưởng đến biến lúc gọi hàm này
                n = 6789; //sbtc - san bằng tất cả
                Console.WriteLine($"n in method {n}");
            }
        }
     }
}


//ĐẶT VẤN ĐÊ: TRONG CÂU LỆNH SQL, THAO TÁC TRÊN TABLE, CÓ NHIỀU DÒNG
//VD TABLE STUDENTS CÓ NHIỀU DÒNG LÀ 1 BẠN SINH VIÊN
//VỚI CÁC INFO: ID, NAME, DOB, PALCE OF BIRTH, MAJOR, GPA...
//VD: TÍNH XEM HIỆN CÓ BAO NHIÊU SV
//    TÍNH XEM HIỆN CÓ BAO NHIÊU SV QUÊ Ở BÌNH DƯƠNG
//    TÍNH XEM HIỆN CÓ BAO NHIÊU SV ĐIỂM TB >=8
//    TÍNH XEM HIỆN CÓ BAO NHIÊU SV ĐIỂM TB < 5
//    TÍNH XEM HIỆN CÓ BAO NHIÊU SV ĐIỂM TB >=8 VÀ QUÊ BÌNH DƯƠNG
//nếu LÀM 5 HÀM => RẢNH PHÍ CÔNG DUYỆT FOR
//CÁCH MỚI: DUYỆT FOR 1 LẦN GẶP TỪNG ĐỨA HỎI HẾT 5 CÂU
//TRÚNG CÂU NÀO THÌ ++ BIẾN ĐẾM CÂU ĐÓ LÊN
//TA CẦN KĨ THUẬT GIÚP HÀM TRẢ VỀ NHIỀU HƠN 1 GIÁ TRỊ (MÀ KO PHẢI MẢNG)
//TA TRẢ GIÁ TRỊ VỀ QUA NGỎ/HẺM/NGẢ/ĐƯỜNG THAM SỐ PARAMETER CỦA HÀM
//HÀM CÓ THỂ NHẬN VÀO VÔ SỐ THAM SỐ, TA TRẢ VỀ DATA RA HÀM QUA THAM SỐ!!!
//TA DÙNG 2 KEYWORD: OUT, FER

//SELECT COUNT() SUM() AVERAGE() FEOM TABLE....
//CÙNG 1 SELECT TA TÍNH RA GIÁ TRỊ....