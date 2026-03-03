using StudentManagerV8PropertyHybrid.Entities;

namespace StudentManagerV8PropertyHybrid
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student(); //new default bên trong
            s1.Id = "SE1"; //SET
            s1.Name = "An";
            s1.Yob = 2004;
            s1.Gpa = 8.6;
            Console.WriteLine("s1 details...." + s1.ToString());
            Console.WriteLine("s1 details...." + s1);

            //CÁCH MỚI ĐỂ NEW OBJECT, KO CÓ TRONG JAVA
            //VỪA NEW VỪA GÁN VALUE, VỪA NEW SET() TRÊN 1 DÒNG
            //CHAT GPT HAY DÙNG: 
            Student s2 = new Student() { Id = "SE2", Name = "Binh", Gpa = 8.7, Yob = 2005 }; //thoải mái đưa/set property theo bất kì thứ tự 
            Console.WriteLine("s2 details...." + s2);


            Student s3 = new Student()
            {
                Id = "SE3",
                Name = "Cuong",
                Gpa = 8.8,
                Yob = 2005
            };
            //STYLE VIẾT CHUẨN - NEW OBJECT KÈM SET() VALUE CHO PROPERTY
            //KĨ THUẬT NEW QUA SET() PROPERTY ĐC GỌI LÀ
            //OBJECTINTIALIZER - TẠO OBJECT VÀ KHỞI DDOONHJ LUÔN CÁC ĐẶC TÍNH
            Console.WriteLine("s3 details...." + s3);


        }
    }
}
