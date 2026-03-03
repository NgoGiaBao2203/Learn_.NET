using System;

namespace ArrayBasic
{
    internal class Program
    {

        //CHALLENGE 1: HÃY LƯU TRỮ VÀ IN RA DÃY SỐ 5 10 15 20 25 30 35 40 45 50
        //CHALLENGE 2: HÃY LƯU TRỮ LƯỢNG MƯA CỦA TỪNG NGÀY CỦA TỪNG NĂM
        //             QUY MÔ DATA: 365 X SỐ NĂM
        //mục tiêu 2 challenge: LƯU TRỮ NHIỀU DATA, CHƯA BÀN XỬ LÍ
        //LƯU DỮ LIỆU RAM: BIẾN
        //LƯU TRỮ DỮ LIỆU LÂU DÀI - THIẾT BỊ LƯU TRỮ HDD, SSD
        //                          CÂY THƯ MỤC, DATABASE
        //CẦN NHIỀU BIẾN THÌ LƯU ĐC NHIỀU VALUE

        //VÌ TẠI 1 THỜI ĐIỂM, 1 BIẾN LƯU 1 VALUE
        static void Main(string[] args)
        {
            //PlayWithIntergerListv2();
            //PlayWithIntergerListV3();
            //PlayWithIntergerListV4();
            //PlayWithIntergerListV5();
            PlayWithIntergerListV6();
        }

        static void PlayWithIntergerListV6()
        {
            int a = 10;
            int b = a; //primitive, value-type; b có value của a

            //mảng chơi trò gán bằng thì ra sao
            int[] arr1 = { 5, 10, 15, 20 };
            int[] arr2 = { 2, 4, 6, 8 };

            Console.WriteLine("arr2 at first....");
            foreach (int x in arr2) 
                Console.Write(x + " ");
            Console.WriteLine();

            arr2 = arr1; //2 chàng 1 nàng
            arr1[0] = 999;

            Console.WriteLine("arr2 after assigning to the....");
            foreach (int x in arr2)
                Console.Write(x + " ");
            Console.WriteLine();

            arr2[1] = 2025;
            Console.WriteLine("Check arr1 again after modifying by arr2.....");
            foreach (int x in arr2)
                Console.Write(x + " ");
            Console.WriteLine();
        }


        static void PlayWithIntergerListV5()
        {
            int[] arr = new int[10]; //10 element, 10 phần tử, 10 biến int lẻ nay đc gom chung trong tên arr. arr là biến má mì quản lý 10 biến con kiểu int arr[0] arr[1],....
            //                                                    int  a   ,   b   ,....
            arr[0] = 5;
            arr[1] = 10;
            arr[2] = 15;
            arr[3] = 20;
            //gán 4 giá trị chi 4 biến đầu, vậy còn 6 biến còn lại là mấy???
            //VÙNG 6 BIẾN INT CÒN LẠI MANG DEFAULT - OBJECT LÀ VẬY, KO ĐIỀN ĐỦ INFO LÀ MANG DEFAULT
            //số -> default 0 | boolean -> default false
            //object -> default là null, trỏ đáy ram
            Console.WriteLine("The fist of numbers (printed by using for i....)");
            //for (int i = 0; i < arr.Length; i++)
            for (int i = 0; i < 4; i++)
                Console.Write($"{arr[i]} ");
            Console.WriteLine();
            Console.WriteLine("The fist of numbers (printed by using for i....)");

            foreach (var x in arr) //toán tử với mọi x thuộc tập hợp - là đống biến int[i]
                //x có quyền bằng từng con số trong mảng, = phần tử thứ [i]
            {
                Console.Write($"{x} ");               
            }
            Console.WriteLine();
        }



        //TOÁN TỬ VỚI MỌI TRONG TẬP HỢP, CHỮ A NGƯỢC TRONG TOÁN HỌC
        static void PlayWithIntergerListV4()
        {
            int[] arr = { 5, 10, 15, 20, 25, 30, 35, 40, 45, 50, 55, 35, 35 }; //NEW NGẦM INT[10]
            Console.WriteLine("The list of 5....10 (printed by using for each)");

            foreach (int x in arr)
            {
                //với x rơi vào in tập arr, thì x có thể = arr[0], x = arr[1], x = arr[i] - toán tử với mọi trong tập hợp toán học
                //chơi với x la chơi với arri[i]
                Console.Write($"{x} ");
                //với mọi x sẽ quét qua hết từng phần tử trong mảng, để lấy value
            }
            Console.WriteLine();

            foreach (var x in arr)
            {
                //với x rơi vào in tập arr, thì x có thể = arr[0], x = arr[1], x = arr[i] - toán tử với mọi trong tập hợp toán học
                //chơi với x la chơi với arri[i]
                Console.Write($"{x} ");
                //với mọi x sẽ quét qua hết từng phần tử trong mảng, để lấy value
            }
            Console.WriteLine();
            //SQL NÓI CHUNG CÓ LỆNH KIỂU NÀY
            //SELECT * FROM STUDENT WHERE PROVINCE IN (N"BÌNH DƯƠNG", N"ĐỒNG NAI", N"TÂY NINH")

            //FORE TAB
            //FORE TAB ĐỂ GỢI Ý CỨU PHÁP IN MẢNG DÙNG TOÁN TỬ VỚI M

        }
        static void PlayWithIntergerListV3()
        {
            int[] arr = { 5, 10, 15, 20, 25, 30, 35, 40, 45, 50, 55, 35, 35 }; //NEW NGẦM INT[10]
            //má nì      [0] [1]
            //in mảng, in từng biến 1
            Console.WriteLine("The list of 5,10....");
            Console.WriteLine($"{arr[0]} {arr[1]}.....");

            //for (int i = 0; i < 11; i++)
            for (int i = 0; i < arr.Length; i++)
                {
                Console.Write($"{arr[i]} ");
            }
            Console.WriteLine();

            //tính tổng
            int sum = 0;
            Console.WriteLine("The sun of list of 5, 10....");
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            Console.WriteLine("Sum: " + sum);
        }
        static void PlayWithIntergerListv2()
        {
            //MẢNG LÀ KĨ THUẬT KHAI BÁO NHIỀU BIẾN CUGF LÚC, CÙNG KIỂU, CÙNG TÊN, VÀ SÁT NHAU TRONG RAM - Y CHANG DÃY NHÀ LIỀN KỀ
            //int[] arr1 //arr1 ko phải là 1 biến int, vì có dấu[]
            //       arr1 là 1 biến, ko phải biến int, mà là biến, mà là tên gọi, mà là tên biến đại diện cho nhiều biến int khác
            //TỨC LÀ BIẾN ARR KO MANG GIÁ TRỊ 5 10 15....; MÀ NÓ LÀ TÊN GỌI CHUNG
            //CHO NHIỀU BIẾN INT KHÁC MÀ NÓ NẮM GIỮ, QUẢN LÝ
            //int[] arr = 10; //gãy vì arr là ám chỉ cho nhiều biến

            int[] arr1 = { 1 };
            int[] arr2 = { 5, 10, 15, 20, 25, 30, 35, 40, 45, 50 };
            //new ngầm khi runtime
            //vietsub: arr2 đại diện cho 10 biến int khác
            //            5 là giá trị biến int đầu tien trong 10 biến int
            //            10 là giá trị của bieend thứ 10 trong 10 biến.....
            //MỖI BIẾN TRONG MẢNG THÌ GỌI LÀ 1 PHẦN TỬ CỦA MẢNG
            //CÒN GỌI LÀ ELEMENT OF AN ARRAY
            int[] arr3 = [5, 10, 15, 20, 25, 30, 35, 40, 45, 50];

            int[] arr4 = new int[10] { 5, 10, 15, 20, 25, 30, 35, 40, 45, 50 };

            int[] arr5 = new int[] { 5, 10, 15, 20, 25, 30, 35, 40, 45, 50 };

            int[] arr6;
            arr6 = new int[10];
            arr6[0] = 5;
            arr6[1] = 10;
            arr6[2] = 15;//.....

            int[] arr7 = new int[10];
            arr6[0] = 5;
            arr6[1] = 10;
            arr6[2] = 15;//....

            //TỔNG QUÁT: CÓ 2 CÁCH KHAI BÁO MẢNG - KHAI BÁO NHIỀU BIẾN
            //VỪA KHAI BÁO VỪA GÁN VALUE CHO TỪNG BIẾN/TỪNG PHẦN TỬ
            //kHAI BÁO MẢNG 1 CÂU LỆNH, SAU ĐO GÁM VALUE CHO TỪNG PHÂN TỬ
            //CÁCH NÀY GÕ TỪNG BIẾN 1 HƠI MẤT SỨC 1 TÍ

            //NEW INT[..]: CHÍNH LÀ XIN VÙNG NEW BỰ ĐỂ CHỨA BIẾN KHÁC/ELEMENT

            int[] arr8 = { 5, 10, 15, 20, 25, 30, 35, 40, 45, 50 };
            int[] arr9 = new int[] { 5, 10, 15, 20, 25, 30, 35, 40, 45, 50 };

            //ƯU ĐIỂM: DÙNG ÍT LỆNH MÀ QUÉT ĐC HẾT BIẾN
            //NHƯỢC: TÊN BIẾN PHỨC TẠP 1 XÍU, THÊM [I]

        }
    }
}

//CHỐT HẠN: MẢNG LÀ KHAI BÁO NHIỀU BIẾN CÙNG LÚC CÙNG KIỂU CÙNG TÊN, Ở SÁT NHAU TRONG RAM
//VẬY THÌ GÁN GIÁ TRỊ CHO NHIỀU BIẾN THÌ SẼ LÀ LOI TỪNG BIẾN THỨ [I] RA = VALUE
//THƯỜNG MẢNG LUÔN CHƯA ĐẦY, MỌI BIẾN SẼ CHƯA ĐC GÁN VALUE
//EX. LƯỢNG MƯA TỪNG NGÀY TRONG NĂM -> MẲNG 365 BIEEND DOUBLE
//    TẠI THỜI ĐIỂM -6/2025 MẢNG MỚI ĐẦY 1/2
//FOR HẾT NĂM LÀ KO CẦN THIẾT, DO 1/2 NĂM CÒN LẠI LÀ 0 - DEFAULT, ĐÃ SANG NGÀY MỚI ĐÂU MÀ ĐO MƯA!!!

//* CHƠI VỚI MẢNG TA HAY - LUÔN FOR ĐẾN COUNT - COUNT LÀ 1 BIẾN ĐẾM ĐỂ LƯU SỐ LƯỢNG BIẾN ĐANG CÓ VALUE!!!
//COUNT =4, MẢNG CÓ 10 BIẾN, BIẾT NGAY CÓ 6 BIẾN SẼ CẦN GÁN VALUE!!!

//CHỐT HẠ: GÁN MẢNG CHO MẢNG, MÁ MÌ = MÁ MÌ KHÁC, 2 CHÀNG 1 ,NÀNG
//2 MÁ MÌ CÙNG QUẢN 1 ĐÁM!!!!!!!!
