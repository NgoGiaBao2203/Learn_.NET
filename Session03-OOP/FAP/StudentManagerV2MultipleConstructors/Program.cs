using StudentManagerV2MultipleConstructors.Entities;

namespace StudentManagerV2MultipleConstructors
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new("SE1", "An", 2004, 8.6);
            Student s2 = new("SE2", "Bao", 2005, 8.7);
            var s3 = new Student("SE2", "Bao");

            Console.WriteLine("s3 details with default value inside");
            Console.WriteLine(s3); //gọi thầm tên em ToString();

            s3.SetYob(2006);
            s3.SetGpa(9.99);
            Console.WriteLine("s3 details with default value inside");
            Console.WriteLine(s3);

            Student s4 = new Student("SE4", "Dung standard", 2006, 9.0);
            //NEW trả về tọa độ, trả về địa chỉ căn nhà bự trong ram
            //trả về địa chỉ vùng new, bute thứ mấy trong ram
            //địa chỉ có đc gán cho s4, s4 hay gọi là con trỏ, pointer, points trong vùng new
            //s4. tức là vùng new. tức là vào vùng new xem có đưa nào public ko thì mình giao tiếp với nó
            //y chang đi đến cổng căn nhà, bấm chuoomng . đó
            //gia chủ có muốn ra tiếp hay ko - public hay private

            s4.ShowProfile();
            new Student("SE4", "Dung", 2005, 9.0).ShowProfile();
            //object đc tạo ra như lại ko có biến để móc vào để tham chiếu lâu dài
            //y chan con diều bay cao đứt dây
            //ta ko có cơ hội giựt giựt dây diều nhiều lần, gọi là hàm object nhiều lần
            //vùng new đc tạo ra mà ko có biến móc vào, vùng object này gọi là OBJECT vô danh, ANONYMOUS OBJECT
            //TA CHỈ CÓ CƠ HỘI GỌI HÀM CỦA NÓ, VÀO VÙNG NEW CHẤM ĐÚNG 1 LẦN, VÌ VỪA NEW LÀ CÓ TỌA ĐỘ, CHẤM ĐC NGAY!!!
            //SAU ĐÓ KO LƯU TỌA ĐỘ LÂU DÀI, LÀM SAO CHẤM TIẾP, LÀM SAO GỌI HÀM TIẾP ĐC
            //VÙNG RAM MÀ KO CÓ CON TRỎ MÓC VÀO, CHƠI TRÒ NÀY MAU HẾT RAM, LEAK MEMORY, CHO NÊN JAVA VÀ C# CÓ 1 CƠ CHẾ GIÁM XÁC VÙNG RAM, RUNTIME CÓ 1 ĐOẠN CODE NHO NHỎ, ĐỊNH KÌ QUÉT QUA VÙNG RAM COI CÓ CON DIỀU NÀO ĐỨT DÂY KO, OBJECT NÀO KO CÓ CON TRỎ, NÓ CLEAR, ĐÁNH DẤU VÙNG RAM TỰ DO, ĐỂ SAO NÀY NEW TIẾP. ĐOẠN CODE NÀY GỌI LÀ CTY MÔI TRUÒNG ĐÔ THỊ, DỌN RÁC OBJECT - GARBAGE COLLECTOR

            //KHI NÀO CHƠI TRÒ ANONYMOUS OBJECT 
            //TA CHỈ MUỐN TẠO OBJECT, GỌI HÀM, LẤY KẾT QUẢ TRẢ VỀ, RỒI THÔI KO CARE OBJECT
            //=========
            //JAVA:
            //Random rd = new Random(); //class chịu trách nhiệm sinh ra con số ngãu nhiên
            //double x = rd.nextDouble(); //0[0..1)
            //double x = new Ramdom().nextDouble();


            //NẾU TA MUONS LOẠI BỎ 1 OBJECT TRONG RAM, DẸP 1 VÙNG NEW KO DÙNG NỮA, THÌ LOẠI BỎ HẾT CÁC BIẾN TRỎ ĐẾN NÓ LÀ XONG
            //LOẠI = CÁCH CHO BIẾN TRỎ VÙNG NEW KHÁC HOẶC CHO BIẾN = NULL, TRỎ ĐÁY RAM LÀ XONG
            s4 = null; //vùng new trước đó bị trỏ bởi s4 đã mồ coi
            
            //= null dùng khi: reset biến object của ta, hoặc trả về not thing khi search 1 object ko thấy!!!!
            //thấy thì phải trỏ vùng new đã có!!!



            //CÓ BAO NHIÊU CONSTRUCTOR CÓ BẤY NHIÊU CÁCH NEW
            //VÀ NHỚ LÀ GIÁ TRỊ DEFAULT NẾU K ĐIỀN ĐỦ INFO (KO MANG RÁC NHUWBIEENS LOCAL)

            //HÀM SET() GỌI THOẢI MÁI N LẦN TRÊN TỪNG OBJECT MÀ  KO TẠO RA VÙNG NEW MỚI
            //NÓ CHỈNH SỬA INFO CỦA OBJECT, VÙNG NEW ĐÃ TẠO TRƯỚC ĐÓ
            //Y CHANG MIMNHF ĐỔI AVT CẢ VẠN LẦN, VẪN LÀ MÌNH

            //HÀM NEW KÈM CONSTRUCTOR -> VÙNG NEW MỚI, OBJECT ĐC TẠO RA, CỨ NEW LÀ VÙNG OBJECT RAM MỚI!!!

            //NEW PHẢI CÓ BIẾN ĐỂ THAM CHIẾU, NẾU KO!!!!!!

            //tui muốn lưu sv thứ 4
        }
    }
}
