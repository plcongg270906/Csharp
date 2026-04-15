using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLNVien
{
    public class NhanVien
    {
        private string hoTen;
        private string ngaySinh;
        
        public string HoTen
        {
            get { return hoTen; }
            set { hoTen = value; }
        }
        public string NgaySinh
        {
            get { return ngaySinh; }
            set { ngaySinh = value; }
        }
        public virtual double luong()
        {
            return 0;
        }
        public NhanVien()
        {
            hoTen = "";
            ngaySinh = "";
        }
        public NhanVien(string hoTen, string ngaySinh)
        {
            this.hoTen = hoTen;
            this.ngaySinh = ngaySinh;
        }
        public virtual void Nhap()
        {
            Console.Write("Nhap ho ten nhan vien: ");
            hoTen = Console.ReadLine();
            Console.Write("Nhap ngay sinh nhan vien: ");
            ngaySinh = Console.ReadLine();
        }
        public virtual void Xuat()
        {
            Console.WriteLine($"Ho ten: {hoTen}, ngay sinh: {ngaySinh}, luong: {luong()}");
        }
    }
    public class NhanVienSanXuat : NhanVien
    {
        private int soSanPham;
        private double luongCoBan;
        public double LuongCoBan
        {
            get { return luongCoBan; }
            set { luongCoBan = value; }
        }
        public int SoSanPham
        {
            get { return  soSanPham; }
            set {  soSanPham = value; }
        }
        public override double luong() 
        {
            return luongCoBan + soSanPham * 5000;
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap so san pham: ");
            soSanPham = int.Parse(Console.ReadLine());
            Console.Write("Nhap luong co ban: ");
            luongCoBan = double.Parse(Console.ReadLine());
        }

        public override void Xuat()
        {
            base.Xuat();
        }
    }
    public class NhanVienVanPhong : NhanVien
    {
        private int soNgayLamViec;
        public int SoNgayLamViec
        {
            get { return soNgayLamViec; }
            set { soNgayLamViec = value; }
        }
        public override double luong()
        {
            return soNgayLamViec * 100000;
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.WriteLine("Nhap so ngay lam viec: ");
            soNgayLamViec = int.Parse(Console.ReadLine());
        }
        public override void Xuat()
        {
            base.Xuat();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<NhanVien> ds = new List<NhanVien>();
            Console.Write("Nhap so luong nhan vien: ");
            int n = int.Parse(Console.ReadLine());
            for(int i=0;i<n; i++)
            {
                Console.Write("Nhap loai nhan vien(1: Nhan vien san xuat, 2: Nhan vien van phong): ");
                int loai = int.Parse(Console.ReadLine());
                NhanVien nv;
                if(loai == 1)
                {
                    nv = new NhanVienSanXuat();
                } else nv = new NhanVienVanPhong();
                nv.Nhap();
                ds.Add(nv);
            }
            Console.WriteLine("Danh sach sinh vien");
            foreach(var nv in ds)
            {
                nv.Xuat();
            }

            ds = ds.OrderByDescending(nv => nv.luong()).ToList();

            // In sau khi sắp xếp
            Console.WriteLine("DANH SACH SAU KHI SAP XEP");
            foreach (var nv in ds)
            {
                nv.Xuat();
            }

        }
    }
}