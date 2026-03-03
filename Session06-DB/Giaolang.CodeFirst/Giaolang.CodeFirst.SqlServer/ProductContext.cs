using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Giaolang.CodeFirst.SqlServer
{
    internal class ProductContext : DbContext //class cha, con đại diện cho 1 DB mình sẽ x
    {
        // SỬA LỖI CÚ PHÁP: Dùng Integrated Security=True và thêm TrustServerCertificate=True
        private string connectionString = @"Server=localhost,1433;Initial Catalog=productDB;Integrated Security=True;TrustServerCertificate=True;";

        public DbSet<Product> Products { get; set; }
        //tui table products trong tương lai sẽ chứa new product()

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(connectionString);
        }
    }
}
