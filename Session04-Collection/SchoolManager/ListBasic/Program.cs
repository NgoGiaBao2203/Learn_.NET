using ListBasic.Entities;
using System.Collections;

namespace ListBasic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PlayWithIntergerList();
            //PlayWithListGenericV1();
            PlayWithListGenericV2();
        }

        static void PlayWithListGenericV2()
        {
            List<Student> arr = new();
            arr.Add(new Student() { Id = "SE1", Name = "An" });
            arr.Add(new Student() { Id = "SE2", Name = "Bao" });
            arr.Add(new Student() { Id = "SE3", Name = "Cuong" });

            Console.WriteLine("The list of student");
            foreach (var x in arr) //for tới vunggf new() mảng co giãn
                x.ShowProfile();
        }
   static void PlayWithListGenericV1()
        {
            List<int> arr = new List<int>();
            //LIST TRONG c# CHÍNH LÀ ARRAYLIST<> BEN JAVA
            //ARRAYLIST TRONG C# KO GIỐNG ARRAYLIST<> BÊN JAVA
            arr.Add(5);
            arr.Add(10);
            arr.Add(15);
            arr.Add(20);
            int sum = 0;
            //arr.Add(25.5); //ko type safe - KO AN TOÀN
            //arr.Add("Phuong Trinh");
            //arr.Add(new Student() { Id = "SE1", Name = "An" });

            foreach (var x in arr)
                sum += x;
            Console.WriteLine("Sum: " + sum);

            Console.WriteLine("The list of numbesr: ");
            for (int i = 0; i < arr.Count; i++)
            {
                //Console.WriteLine(arr[i]);
                Console.WriteLine(arr.ElementAt(i));  
            }
        }

        static void PlayWithIntergerList()
        {
            ArrayList arr = new ArrayList(); //là class thùng chứa tựa mảng, co giãn, và ko generic thì

            arr.Add(5);
            arr.Add(10);
            arr.Add(15);
            arr.Add(20);
            arr.Add(25.5); //ko type safe - KO AN TOÀN
            arr.Add("Phuong Trinh");
            arr.Add(new Student() { Id = "SE1", Name = "An" });
            //mảng đang có 4 phần tử, có sẵn 4 value đc gán vào
            //4 biến int bên trong, tương lai còn thêm biến int nữa nếu đc Add ()thêm
            Console.WriteLine("The array list has value of.....");
            for (int i = 0; i < arr.Count; i++)
                Console.WriteLine(arr[i]); //[i] sài i như mảng khi Get()

            Console.WriteLine("The array list is printed by using for each");
            foreach (var x in arr) 
                Console.WriteLine(x);

            //int sum = 0;
            //foreach (var x in arr)
            //    sum += x;
            //Console.WriteLine("Sum: " + sum);
            //KO ĐÔNHG NHẤT DATA TYPE, KO THỂ CỘNG


        }
    }
}
