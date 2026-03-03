namespace FunctionOut
{
    internal class Program
    {
        //CHALLENGE #1: KIỂM TRA KEYOUT THÌ ẢNH HƯỞNG THẾ NÀO ĐẾN BIẾN GỐC - BIẾM ĐC CHUYỀN VÀO TRONG HÀM
        static void Main(string[] args)
        {
            int x = 2005; // biến gốc, 1 biến riêng
            DoSomething(out x);
            Console.WriteLine("after calling method, x is " + x);
            
        }
        static void DoSomething(out int p) //1 biến riêng, BẮT BUỘC NẰM TRONG HÀM PHẢI CÓ P = ???
        {                        //tui hứa chắc kèo sẽ có value!!!
                                 //out chỉ lấy toạn độ, số nhà của 1 biến để em vào sửa nhà
                                 //p là pointer - con trỏ
            p = 6789;
        } 
    }
}

//OUT: LÀ KEYWORD NẰM Ở THAM SỐ HÀM, MANG Ý NGHĨA
//     TRONG HÀM PHẢI CÓ CÂU LỆNH GÁN GIÁ TRỊ CỤ THỂ NÀO ĐÓ (HOẶC 1 BIỂU THỨC TÍNH TOÁN) CHO BIẾT OUT!!!
//     CÓ THỂ CÓ NHIỀU BIẾN OUT TRONG THAM SỐ!!!
//     NHỚ PHẢI GÁN BIẾN OUT 1 GIÁ TRỊ NÀO ĐÓ
//     NƠI XÀI HÀM OUT, THÌ PHẢI DÙNG OUT Ở BIẾN HỨNG VALUE
//     KHAI BÁO BIẾN DÙNG HỨNG TRONG LỜI GỌI HÀM OUT LÀ CÁCH KHAI BÁO NGẮN GỌI
//     OUT LÀ BIẾN CON TRỎ NHẬN VÀO TỌA ĐỘ ĐỊA CHỈ SỐ NHÀ CỦA BIẾN NGOÀI, TRAO CHÌA KHÓA TRAO ĐỊA CHỈ
//     TRONG HÀM THAY ĐỔI, NGOÀI THAY ĐỔI