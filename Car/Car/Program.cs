using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car
{
    class Xe
    {
        private string bienSo;
        private int namSX;
        private double gia; 

        public string BienSo {  
            get { return bienSo; } 
            set {
                if (string.IsNullOrWhiteSpace(value))
                {
                    bienSo = "Chua co";
                }
                bienSo = value; 
            } 
        }
        public int NamSX { 
            get { return namSX; } 
            set {
                if (namSX < 1990 || namSX > 2026) namSX = 2024;
                else namSX = value; 
            } 
        }  
        public double Gia { 
            get { return gia; } 
            set {
                if(gia < 0) gia = 0;
                else gia = value; } 
        }
        public Xe()
        {
            bienSo = "";
            namSX = 0;
            gia = 0;
        }
        public Xe(string bienSo, int namSX, double gia)
        {
            this.bienSo = bienSo;
            this.namSX = namSX;
            this.gia = gia;
        }
        public void Nhap()
        {
            Console.Write("Nhap bien so xe: ");
            bienSo = Console.ReadLine();
            Console.Write("Nhap nam san xuat: ");
            namSX = int.Parse(Console.ReadLine());
            Console.Write("Nhap gia: ");
            gia = double.Parse(Console.ReadLine());
        }
        public void Xuat()
        {
            Console.WriteLine("Bien so xe: {0}, nam: {1}, gia: {2}",bienSo,namSX,gia);
        }
    }
    class XeCon: Xe
    {
        private int soChoNgoi;
        private string loaiXe;
        public int SoChoNgoi
        {
            get { return soChoNgoi; } 
            set {
                if(soChoNgoi < 0 ) soChoNgoi = 0;
                soChoNgoi = value;
            }
        }
        public string LoaiXe
        {
            get { return loaiXe; }
            set { loaiXe = value; }
        }
        public XeCon():base() {
            soChoNgoi = 0;
            loaiXe = "";
        }
        public XeCon(string bienSo, int namSX, double gia, int soChoNgoi, string loaiXe) : base(bienSo, namSX, gia)
        {
            this.soChoNgoi= soChoNgoi;
            this.loaiXe= loaiXe;
        }
        public new void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap so cho ngoi: ");
            soChoNgoi = int.Parse(Console.ReadLine());
            Console.Write("Nhap loai xe: ");
            loaiXe = Console.ReadLine();
        }
        public new void Xuat()
        {
            base.Xuat();
            Console.WriteLine("So cho ngoi: {0}, Loai xe: {1}", soChoNgoi, loaiXe);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            Console.Write("Nhap so luong xe: ");
            n = int.Parse(Console.ReadLine());
            XeCon[] dsXeCon = new XeCon[n];

            for(int i = 0; i < n; i++)
            {
                XeCon xe = new XeCon();
                Console.WriteLine("Nhap thong so cua xe thu {0}:", i);
                xe.Nhap();
                dsXeCon[i] = xe;
            }

            Console.WriteLine("\nDanh sach xe va thong so cua xe:");
            for(int i = 0; i < n; i++)
            {
                dsXeCon[i].Xuat();
            }

            XeCon xeGiaCaoNhat = dsXeCon[0];
            for(int i = 0;i < n; i++)
            {
                if (dsXeCon[i].Gia > xeGiaCaoNhat.Gia)
                {
                    xeGiaCaoNhat = dsXeCon[i];
                }
            }
            Console.WriteLine("\nXe co gia cao nhat: ");
            xeGiaCaoNhat.Xuat();

            XeCon xeGiaThapNhat = dsXeCon[0];
            for (int i = 0; i < n; i++)
            {
                if (dsXeCon[i].Gia < xeGiaThapNhat.Gia)
                {
                    xeGiaThapNhat = dsXeCon[i];
                }
            }
            Console.WriteLine("\nXe co gia thap nhat: ");
            xeGiaThapNhat.Xuat();

            string temp;
            Console.Write("Nhap vao 2 chu so dau cua bien so: ");
            temp = Console.ReadLine();
            Console.WriteLine("Danh sach xe co bien so la 2 chu so vua nhap: ");
            for(int i = 0; i < n; i++)
            {
                bool check = true;
                for(int j = 0; j < temp.Length; j++)
                {
                    if (dsXeCon[i].BienSo[j] != temp[j])
                    {
                        check = false;
                        break;
                    }
                }
                if (check)
                {
                    dsXeCon[i].Xuat();
                }
            }

            for(int i = 0;i < n; i++)
            {
                for(int j = i + 1; j < n; j++)
                {
                    if (dsXeCon[i].NamSX > dsXeCon[j].NamSX)
                    {
                        XeCon xe_temp = dsXeCon[i];
                        dsXeCon[i] = dsXeCon[j];
                        dsXeCon[j] = xe_temp;
                    }
                }
            }
            Console.WriteLine("\nDanh sach xe con sau khi sap xep tang dan theo nam san xuat: ");
            for(int i = 0;i < n; i++)
            {
                dsXeCon[i].Xuat();
            }

        }
    }
}
