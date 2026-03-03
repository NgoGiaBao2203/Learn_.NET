namespace Bmi
{
    /// <summary>
    /// Class này cung cấp các hàm để tính chỉ số BMI của 1 cá nhân bất kì dựa trên chiều cao và cân nặng đồng thời cảnh báo mập ốm
    /// </summary>
    public class BmiCalculator
    {
        //QUY ƯỚC ĐẶT TÊN HÀM TRONG C#:  VERB + OBJECT
        //DÙNG CỨU PHÁP PASCAL - Pascal Cause Notation - Chữ hoa từng đầu từ.

        //VIẾT THÊM HÀM THEO STYLEN EXPRESSION BODY
        //VIẾT HÀM IN RA CHUỖI SAU: BMI STANDS FOR BODY MAS INDEX - CHỈ SỐ KHỐI CỦA CƠ THỂ - CON SỐ TÍNH TỪ CHIỀU CAO VÀ CÂN NẶNG
        public static void PrintBmiMessage()  => Console.WriteLine( "BMI stands for Body Mass Index - Chỉ số khối của cơ thể...");


        /// <summary>
        /// Hàm này trả về chỉ số Bmi dựa trên cân nặng và chiều cao. Bmi trong khoảng 18.8-24.9 bạn chuẩn form
        /// </summary>
        /// <param name="weight">Cân nặng đo bằng Kg</param>
        /// <param name="height">Chiều cao đo bằng m</param>
        /// <returns></returns>
        public static double GetBmi(double weight, double height) => weight / (height * height);
        //C# cung chấp kĩ thuật rút gọn hàm, than hàm khi chỉ có duy nhất 1 lệnh, cho pháp loại bỏ dấu {} của hàm
        //loại bỏ luôn từ khóa Return
        //Kĩ thuật này gọi là expresstion body, expesstion bodied

        //static double GetBmi(double weight, double height) =>
        // weight / (height * height);

        //static double GetBmi(double weight, double height)
        //{ 
        //    //tiêu chuẩn thiết kế hàm tốt, re-use ngon, giống Math.sqrt(??) Java Math.Sqrt(??) C#
        //    //hàm nhập vào và trả ra!!
        //    //tiêu chuẩn hàm y = f(x) = x^2
        //    //               y = f(5) = 25
        //    //ko lệnh nhập và lệnh xuất là tốt nhất

        //    return weight / (height * height);

        //}
    }
}
