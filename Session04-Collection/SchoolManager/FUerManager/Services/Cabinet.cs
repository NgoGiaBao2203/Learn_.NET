using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FUerManager.Services
{
    public class Cabinet<T>
    {
        //private T[] _arr;
        //private int _count = 0;
        private List<T> _arr = new(); // ko cần constructor để truyền theo yêu cầu size
        //KO CẦN BIẾN COUNT LUÔN, CO GIÃN SỐ PHẦN TỬ

        public void PrintItems()
        {
            if (_arr.Count == 0)
            {
                Console.WriteLine("The list is empty. Nothing to print");
                return;
            }
            Console.WriteLine($"There is/are {_arr.Count} item(s) in the list");
            foreach (T x in _arr)
                Console.WriteLine(x);
        }

        public void AddItem(T x)
        {
            //validation here, ví dụ kiểm tra id trùng...
            _arr.Add(x);
        }
    }
}
