namespace Giaolang.CodeFirst.SqlServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    using (ProductContext db = new ProductContext())
            //    {
            //        db.Database.EnsureCreated(); //tạo database nếu chưa có
            //        var prod = new Product() { Name = "Sting xanh", Description = "quá tuyệt" };
            //        db.Products.Add(prod);
            //        db.Products.Add(new Product() { Name = "Sting ", Description = "Nước tăng lực" });
            //        db.Products.Add(new Product() { Name = "Cafe CHú Long", Description = "Uống vừa thoi" });
            //        db.SaveChanges();
            //        Console.WriteLine("Insert sucessfuly!!");
            //    }

            //lấy data show rau
            using (var db = new ProductContext())
            {
               var result = db.Products.Where(s => true).ToList(); //select *
                Console.WriteLine("All of product from DB");
                result.ForEach(s => Console.WriteLine(s.Id + " | " + s.Name + " | " + s.Description));
            }
        }
    }
}