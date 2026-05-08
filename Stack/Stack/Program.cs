using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stack
{
    class Stack
    {
        protected static readonly int Max = 1000;   // số phần tử tối đa
        protected int top;  // vị trí của phần tử trên cùng
        protected int[] data = new int[Max];    // mảng chứa các phần tử

        // constructor
        public Stack()
        {
            top = -1;   // khởi tạo ngăn xếp rỗng
        }


        public bool Push(int value)
        {
            // check if stack overflow
            if (top >= Max)
            {
                Console.WriteLine("Stack overflow.");
                return false;
            }
            else
            {
                data[++top] = value;
                return true;
            }
        }

        // Pop
        public int Pop()
        {
            if (top < 0)
            {
                Console.WriteLine("Stack empty.");
                return -1;
            }
            else
            {
                int value = data[top--];
                return value;
            }
        }

        //virtual method
        public virtual void Print() { }
    }

    // Derived classes
    class PrimeStack : Stack
    {

        public PrimeStack() : base() { }

        /*
        In ra dãy các thừa số nguyên tố của số tự nhiên (> 1) lưu trong ngăn xếp.
        */
        public override void Print()
        {
            int i;
            // In theo thứ tự ngược lại
            for (i = top; i > 0; i--)
                Console.Write("{0}*", data[i]);
            Console.WriteLine("{0}", data[i]);
        }
    }

    class HexaStack : Stack
    {
        public HexaStack() : base() { }

        /*
        In biểu diễn của các số tự nhiên trong ngăn xếp trong hệ 16.
        Ngăn xếp lưu các số nguyên là số dư của quá trình đổi sang hệ 16.
        Ví dụ, với data[]={2, 15, 9, 12} in ra {'2', 'F', '9', 'C'}
        */
        public override void Print()
        {
            string HexaDigits = "0123456789ABCDEF";
            for (int i = top; i >= 0; i--)
                Console.Write(HexaDigits[data[i]]);
        }
    }
    internal class Program
    {
        public static Stack PhanTichThuaSo(int n)
        {
            Stack stack = new PrimeStack();
            for (int i = 2; i <= n; i++)
            {
                while (n % i == 0)
                {
                    stack.Push(i);
                    n /= i;
                }
            }
            return stack;
        }

        // Hàm Dec2Hex số nhận vào số tự nhiên n 
        // và trả về ngăn xếp chứa các dư số của n chia cho 16
        public static Stack Dec2Hex(int n)
        {
            Stack stack = new HexaStack();
            while (n > 0)
            {
                int soDu = n % 16;
                stack.Push(soDu);
                n /= 16;
            }
            return stack;
        }

        // Chương trình chính
        static void Main(string[] args)
        {
            int n;

            // Input
            do
            {
                Console.Write("n = ");
                n = int.Parse(Console.ReadLine());
            } while (n < 2);

            // Phân tích n thành thừa số nguyên tô
            Stack stack1 = PhanTichThuaSo(n);
            Console.Write("{0} = ", n);
            // In ra kết quả
            stack1.Print();

            // Đổi n sang hệ 16
            Stack stack2 = Dec2Hex(n);
            Console.Write("So {0} bieu dien trong he 16 la ", n);
            // In kết quả
            stack2.Print();
        }
    }
}
