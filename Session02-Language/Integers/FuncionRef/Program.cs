namespace FuncionRef
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 100;
            DoSomething(ref x); //tao ko hứa chắc là có value trả về hay ko, mày phải tự lo trước
            Console.WriteLine("after calling method, x = " + x);
        }

        static void DoSomething(ref int p)
        {
            p = 3979;
        }
        //REF RÁT GIỐNG OUT; CŨNG LÀ CHUYỀN THAM CHIẾU, NHƯNG
        //  REF KO HỨA TRONG HÀM SẼ THAI ĐỔI BIẾN BÊN NGOÀI XA XA
        //  NHƯ NẾU CÓ THAY ĐỔI THÌ BÊN NGOÀI CX BỊ THAY ĐỔI NHƯ OUT
        //  THAM CHIẾU NHƯ LỎNG LẺO HƠN OUT, KO HỨA RETURN
        //  XÀI SẼ KHÁC 2 XÍU
        //BẮT BUỘC BIẾN TRUYỀN VÀO REF PHẢI CÓ GIÁ TRỊ DEFAULT NÀO ĐÓ TRƯỚC KO THÌ GỌI
        //HÀM XONG, MANG TIẾNG GỌI HÀM LẠI KO CÓ VALUE, XÁU NHẤT LẤY VALUE MẶC ĐỊNH RA XÀI!!!
    }
}
