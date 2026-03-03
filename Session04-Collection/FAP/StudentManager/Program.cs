using StudentManager.Entities;
using StudentManager.Services;

namespace StudentManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ĐI MUA TỦ, MUA 2 CÁI CHO MÁU
            Cabinet tuSE = new Cabinet(); //phòng có 30 chổ, tủ có 30 slot
            Cabinet tuBiz = new Cabinet(); //30 slot

            tuBiz.AddAstudent(new Student() { Id = "SE1", Name = "An" });
            tuBiz.AddAstudent(new Student() { Id = "SE2", Name = "Binh" });

            tuSE.AddAstudent(new Student() { Id = "SE10", Name = "An" });
            tuSE.AddAstudent(new Student() { Id = "SE11", Name = "Binh" });
            tuSE.AddAstudent(new Student() { Id = "SE12", Name = "Cuong" });

            tuSE.PrintStudentList();
            tuBiz.PrintStudentList();
        }
    }
}