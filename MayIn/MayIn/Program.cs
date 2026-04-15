using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MayIn
{
    public class Printer
    {
        private string nsx;
        private double gia;
        public string NSX
        {
            get { return nsx; }
            set { nsx = value; }
        }
        public double Gia
        {
            get { return gia; }
            set {
                if (value < 0) throw new ArgumentException("Gia khong dc am");
                else gia = value;
            }
        }
        public Printer()
        {
            nsx = "";
            gia = 0;
        }
        public Printer(string nsx, double gia)
        {
            this.nsx = nsx;
            this.gia = gia;
        }
        public virtual void Nhap()
        {
            Console.Write("Nhap nha san xuat cua may in: ");
            nsx = Console.ReadLine();
            Console.Write("Nhap gia cua may in: ");
            gia = double.Parse(Console.ReadLine());
        }
        public virtual void Xuat()
        {
            Console.WriteLine("Nha san xuat: " + nsx);
            Console.WriteLine("Gia: " + gia);
        }
    }
    public class LaserPrinter : Printer 
    {
        private string doPhanGiai;
        public string DoPhanGiai
        {
            get { return doPhanGiai; }
            set { doPhanGiai = value; }
        }
        public LaserPrinter()
        {
            doPhanGiai = "";
        }
        public LaserPrinter(string nsx, double gia, string doPhanGiai) : base(nsx, gia)
        {
            this.doPhanGiai= doPhanGiai;
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap vao do phan giai cua may in: ");
            doPhanGiai = Console.ReadLine();
        }
        public override void Xuat()
        {
            base.Xuat();
            Console.WriteLine("Do phan giai: " + doPhanGiai);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            Console.Write("Nhap vao so luong may in laser: ");
            n = int.Parse(Console.ReadLine());
            List<Printer> ds= new List<Printer>();
            for(int i = 0; i < n; i++)
            {
                Console.WriteLine("Nhap vao thong tin cua may in thu {0}: ", i + 1);
                Printer pr = new LaserPrinter();
                pr.Nhap();
                ds.Add(pr);
            }
            int k = 1;
            Console.WriteLine();
            foreach(var pr in ds)
            {
                Console.WriteLine("Thong tin cua may in thu {0}:",k);
                pr.Xuat();
                k++;
            }

            double giaThapNhat = ds[0].Gia;
            Printer prMin = ds[0];
            double giaCaoNhat = ds[0].Gia;
            Printer prMax = ds[0];
            foreach (var pr in ds)
            {
                if(pr.Gia < giaThapNhat)
                {
                    giaThapNhat = pr.Gia;
                    prMin = pr;
                }
                if(pr.Gia > giaCaoNhat)
                {
                    giaCaoNhat = pr.Gia;
                    prMax = pr;
                }
            }
            Console.WriteLine("\nMay in co gia thap nhat: ");
            prMin.Xuat();
            Console.WriteLine("May in co gia cao nhat: ");
            prMax.Xuat();

            Console.Write("\nNhap vao nsx cua may in ma ban muon tim: ");
            string hang = Console.ReadLine();
            bool check = false;
            Console.WriteLine("Danh sach may in tim theo nsx ma ban yeu cau: ");
            foreach( var pr in ds)
            {
                if(pr.NSX.ToLower().Contains(hang.ToLower()))
                {
                    check = true;
                    pr.Xuat();
                }
            }
            if (check) Console.WriteLine("Da tim thay tat ca may in dua vao ten nsx ma ban yeu cau");
            else Console.WriteLine("Khong tim thay may in nao dua vao ten nsx ma ban yeu cau");
            
            for(int i = 0; i < n - 1; i++)
            {
                for(int j = i + 1; j < n; j++)
                {
                    if (ds[i].Gia > ds[j].Gia)
                    {
                        Printer temp = ds[i];
                        ds[i] = ds[j];
                        ds[j] = temp;
                    }
                }
            }
            Console.WriteLine("\nDanh sach may in sau khi sap xep tang dan theo gia ban: ");
            foreach(var pr in ds)
            {
                pr.Xuat(); 
            }
        }
    }
}
