using StudentManagerV3EmptyConstructor.Entiities;

namespace StudentManagerV3EmptyConstructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //nếu khuôn class ko có phễu/constructor
            //ta vãn luôn khuôn ra đúc, đúc đc 1 object rỗng, object mang ko khí có chứa ko khí bên trong
            //JAVA, C# CUNG CẤP CHO BẠN 1 CÁI CONSTRUCTOR KHÔNG LÀM GÌ CẢ, KO ĐẦU VÀO, GIÚP MÔ TẢ HÀNH ĐỘNG ĐÚC 1 OBJECT MANG GIÁ TRỊ DEFAULT CHỨA KO KHÍ
            //PHOTO 1 CÁI FORM TRỐNG, TỪ TỪ ĐIỀN

            //object trống trơn, giống tờ giấy form trống
            //điềm từ từ sau, tương ứng làm Set()
            //Set() đến đâu mình xem đến đó, hàm Get()
            //object luôn đc tạo ra

            //JAVA, C# TỰ TẠO GIÙM CONSTRUCTOR RỖNG, EMPTY CONSTRUCTOR, DEFAULT - KO ĐẦU, KO ĐỔ VÀO FIELD GÌ CẢ LUÔN!!!

            Student s1 = new Student(); //constructor tự sinh ra ra
            Console.WriteLine(s1);
            s1.ShowProfile();

            s1.SetName("An");   
            s1.SetYob(2006);
            Console.WriteLine("Check by using empty constructor: ");
            s1.ShowProfile();
        }
    }
}
