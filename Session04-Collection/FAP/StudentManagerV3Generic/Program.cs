using StudentManagerV2.Entities;
using StudentManagerV3Generic.Services;

namespace StudentManagerV3Generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PlayWithInCabinet();
            PlayWithStudentAndLecturerCabinet();
        }

        static void PlayWithStudentAndLecturerCabinet()
        {
            CabinetFantasy<Student> tuSEStudent = new(10);
            tuSEStudent.AddAnItem(new Student() { Id = "SE1", Name = "An" }); //object initializer
            tuSEStudent.AddAnItem(new Student() { Id = "SE2", Name = "Bao" });
            tuSEStudent.AddAnItem(new Student() { Id = "SE3", Name = "Cuong" });

            CabinetFantasy<Lecturer> tuLecturer = new(10);
            tuLecturer.AddAnItem(new Lecturer() { Id = "000543", Name = "Tuan", Salary = 25_000_000 });
            tuLecturer.AddAnItem(new Lecturer() { Id = "040543", Name = "Dung", Salary = 20_000_000 });

            tuSEStudent.PrintItems();
            tuLecturer.PrintItems();

            CabinetFantasy<double> tuDouble = new(10);
            //tuDouble.AddAnItem();
            tuDouble.PrintItems();
        }

        static void PlayWithInCabinet()
        {
            CabinetFantasy<int> tuInt = new CabinetFantasy<int>(10);
            tuInt.AddAnItem(5);
            tuInt.AddAnItem(10);
            tuInt.AddAnItem(15);
            tuInt.AddAnItem(20);

            tuInt.PrintItems();
        }


    }
}
