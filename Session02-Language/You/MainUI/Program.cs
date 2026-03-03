namespace MainUI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GetBmi();
            
        }

        //CHALLENGE #1: Viết hàm tính và in ra chỉ số BMI - chỉ số Khối cơ thể - body mass index
        // Nói về tình trạng mập ốm của ai đó dựa trên chiều cao và cân nặng
        //BMI = Cân nặng(KG) / bình phương chiều cao(M)
        //nếu BMI từ 18.5 - 24.9 chuẩn form
        
        static void GetBmi()
        {
            double weight = 70;
            double height = 1.7;
            double bmi = weight / (height * height);
            Console.WriteLine($"BMI: (W: {weight} | H: {height}) : {bmi}");
        }
    }
    //Ăn đòn nhé Bảo không được viết code ở đây
}
