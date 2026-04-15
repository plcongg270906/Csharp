using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circle
{
    class Stack
    {
        private static readonly int Max = 1000;  // Số phần tử tối đa của ngăn xếp
        private int _top;               // chỉ số của phần tử trên cùng
        private int[] _stack = new int[Max];            // mảng chứa các phần tử

        // Hàm thiết lập
        public Stack()
        {
            _top = -1;      // Khởi tạo ngăn xếp rỗng
        }

        // phương thức thêm 1 phần tử vào ngăn xếp
        public void Push(int data)
        {
            if (_top >= Max)
                Console.WriteLine("Ngan xep day! Khong chua them duoc!");
            else
            {
                _top++;
                _stack[_top] = data;
            }
        }

        // Lấy phần tử trên cùng ra khỏi ngăn xếp & trả về cho lời gọi hàm
        public int Pop()
        {
            if (_top >= 0)
            {
                int data = _stack[_top];
                _top--;
                return data;
            }
            else return -1;
        }

        // In ra toàn bộ các phần tử trong stack
        public void Print()
        {
            if (_top < 0)
                Console.WriteLine("Ngan xep rong!");
            else
                for (int i = _top; i > 0; i--)
                    Console.Write("{0}*", _stack[i]);
            Console.Write("{0}", _stack[0]);
        }

        // Hàm in ra các phần tử (là số dư của phép chia cho 16)
        public void PrintHex()
        {
            string csHex = "0123456789ABCDEF";
            for (int i = _top; i >= 0; i--)
                Console.Write(csHex[_stack[i]]);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Sử dụng stack vào bài toán phân tích số tự nhiên ra thừa số nguyên tố.
            int n, n0;

            // Khởi tạo ngăn xếp
            Stack stack1 = new Stack();

            Console.Write("Nhap so tu nhien n: ");
            n = int.Parse(Console.ReadLine());
            n0 = n; // n0 lưu giá trị ban đầu của n

            // phân tích n ra thừa số nguyên tố
            for (int i = 2; i <= n; i++)
            {
                // Chừng nào n còn chia hết cho i -> đẩy i vào ngăn xếp, giảm n = n/i
                while (n % i == 0)
                {
                    stack1.Push(i);
                    n /= i;
                }
            }

            // In ra các phần tử trong ngăn xếp:
            Console.WriteLine("So {0} phan tich ra thua so nguyen to:", n0);
            stack1.Print();

            // Đổi số n sang hệ 16
            n = n0; // gán lại giá trị ban đầu của n
                    // Tạo 1 ngăn xếp mới (rỗng)
            Stack stack2 = new Stack();

            while (n > 0)
            {
                // Lấy ra số dư của phép chia n/16
                int soDu = n % 16;
                // Đẩy số dư vào stack
                stack2.Push(soDu);
                // Giảm n
                n = n / 16;
            }

            // In ra ngăn xếp (chứa các số dư theo thứ tự ngược lại)
            Console.WriteLine("\nSo {0} doi sang he 16 la:", n0);
            stack2.PrintHex();
        }
    }
}
