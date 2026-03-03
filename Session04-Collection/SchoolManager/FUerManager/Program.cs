using FUerManager.Entities;
using FUerManager.Services;

namespace FUerManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlayWithIntegerCabinet();
            PlayWithStudentCabinet();
        }

        static void PlayWithStudentCabinet()
        {
            Cabinet<Student> tuSE = new();
            tuSE.AddItem(new Student() { Id = "SE1", Name = "An" });
            tuSE.AddItem(new Student() { Id = "SE2", Name = "Bao" });
            tuSE.AddItem(new Student() { Id = "SE3", Name = "Cuong", Gpa = 8.6});

            tuSE.PrintItems();

        }
        static void PlayWithIntegerCabinet()
        {
            Cabinet<int> tuInt = new();
            tuInt.AddItem(1);
            tuInt.AddItem(2);
            tuInt.AddItem(3);
            tuInt.AddItem(4);
            tuInt.AddItem(5);

            tuInt.PrintItems();
        }
    }
}
