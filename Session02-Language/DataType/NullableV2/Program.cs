using System.Security.Cryptography.X509Certificates;

namespace NullableV2
{

    internal class Student
    {
        private string _id;
        private string _name;
        private int _yob;
        private double? _gpa;  //điểm gpa có thể bỏ trống

        public Student(string id, string name, int yob, double? gpa)
        {
            _id = id;
            _name = name;
            _yob = yob;
            _gpa = gpa;
        }

        public void ShowProfile()
        {
            Console.WriteLine($"Id: {_id} | Name: {_name} | Yob: {_yob} | Gpa: {_gpa}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("SE1", null, 2004, null);
            s1.ShowProfile();

            Student s2 = new Student("SE2", "Bao", 2004, 8.6);
            s2.ShowProfile();

            Student s3 = new Student("SE3", "Cuong", 2004, null);
            s3.ShowProfile();

            Student s4 = null;
            Console.WriteLine("Check object null?");
            s4?.ShowProfile(); //coi chừng bị runtime, đừng quên

            Student? s5 = null;
            Console.WriteLine("Check object null?");
            s5?.ShowProfile();

            //static void Main(string[] args)
            //{
            //    //double gpa = -1;
            //    //Console.WriteLine("gpa: " + gpa); //sẽ bị chửi nếu ko gán giá trị

            //    double? gpa = null;
            //    Console.WriteLine("gpa: " + gpa);


            //    //? đi kèm tên kiểu dữ liệu, áp dụng cho biến object hoặc primitive/ value-type đều đc mang ý nghĩa: BIẾM CÓ THỂ CHỨA GIÁ TRỊ NULL - VÔ THƯỜNG, CHƯA XÁC ĐỊNH
            //    //với biến primitive value-type (lưu value thuần - dùng luôn)
            //    //ngoài việc lưu value như truyền thống, còn việc lưu giá trị null mang ý nghĩa ko gì cả
            //    //int? long? char? bool? float? double?
            //    //vẫn lưu value thường, và thêm giá trị null
            //    //DATA TYPE LÚC NÀY ĐC GỌI LÀ: NULLABLE DATA TYPE

            //    //BIẾN OBJECT Student s; Student? s; bản chất như nhau
            //} 

        }
    }
}
