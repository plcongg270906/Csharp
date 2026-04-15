using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HinhHoc
{
    public class HinhVe
    {
        public virtual double DienTich()
        {
            return 0;
        }
    }
    public class HinhChuNhat : HinhVe
    {
        private double chieuDai;
        private double chieuRong;
        public double ChieuDai
        {
            get { return chieuDai; }
            set 
            { 
                if (chieuDai <= 0) {
                    throw new ArgumentException("Chieu dai khong duoc am hoac bang 0");
                } else chieuDai = value; 
            }
        }
        public double ChieuRong
        {
            get { return chieuRong; }
            set
            {
                if (chieuRong <= 0)
                {
                    throw new ArgumentException("Chieu rong khong duoc am hoac bang 0");
                }
                else chieuRong = value;
            }
        }
        public HinhChuNhat(double chieuDai, double chieuRong)
        {
            this.chieuDai= chieuDai;
            this.chieuRong= chieuRong;
        }
        public override double DienTich()
        {
            return chieuDai * chieuRong;
        }
    }
    public class HinhTron : HinhVe
    {
        private double banKinh;
        public double BanKinh
        {
            get { return banKinh; }
            set
            {
                if (banKinh <= 0)
                {
                    throw new ArgumentException("Ban kinh khong duoc am hoac bang 0");
                }
                else banKinh = value;
            }
        }
        public HinhTron(double banKinh)
        {
            this.banKinh = banKinh;
        }
        public override double DienTich()
        {
            return Math.PI * banKinh * banKinh;
        }
    }
    public class HinhVuong : HinhChuNhat
    {
        public HinhVuong(double canh) : base(canh, canh)
        {

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hay chon 1 trong cac hinh ve sau de tinh dien tich: ");
            Console.WriteLine("1. Hinh chu nhat");
            Console.WriteLine("2. Hinh vuong");
            Console.WriteLine("3. Hinh tron");
            Console.Write("Lua chon cua ban: ");
            int choice = int.Parse(Console.ReadLine());
            HinhVe hinh = null;
            switch(choice)
            {
                case 1:
                    Console.Write("Nhap vao chieu dai: ");
                    double dai = double.Parse(Console.ReadLine());
                    Console.Write("Nhap vao chieu rong: ");
                    double rong = double.Parse(Console.ReadLine());
                    hinh = new HinhChuNhat(dai, rong);
                    break;
                case 2:
                    Console.Write("Nhap vao canh cua hinh vuong: ");
                    double canh = double.Parse(Console.ReadLine());
                    hinh = new HinhVuong(canh);
                    break;
                case 3:
                    Console.Write("Nhap vao canh cua ban kinh: ");
                    double r = double.Parse(Console.ReadLine());
                    hinh = new HinhTron(r);
                    break;
                default:
                    Console.WriteLine("Lua chon cua ban khong hop le");
                    return;
            }
            Console.Write("Dien tich cua hinh ban da chon: " + hinh.DienTich());
        }
    }
}
