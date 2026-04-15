using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point
{
    //Khai báo lớp Point
    public class Point
    {
        private double x;
        private double y;
        

        public double X
        {
            get { return x; }
            set { x = value;}
        }
        public double Y
        {
            get { return y; }
            set { y = value;}
        }
        
        public Point(double x, double y)
        {
            this.x = x;
            this.y = y;
        }
        public void Move(double dx, double dy)
        {
            x += dx;
            y += dy;
        }
        public double khoangCach(Point p)
        {
            return Math.Sqrt(Math.Pow(x - p.x, 2) +  Math.Pow(y - p.y, 2));
        }
        public void Nhap()
        {
            Console.Write("Nhap hoanh do X: ");
            x = double.Parse(Console.ReadLine());
            Console.Write("Nhap tung do Y: ");
            y = double.Parse(Console.ReadLine());
        }
        public void Xuat()
        {
            Console.WriteLine("({0},{1})",x,y);
        }
    } // End of Point

    //Khai báo lớp hình tròn
    public class Circle
    {
        private double r;
        private Point c;
        public double R
        {
            get { return r; }
            set {
                if (r < 0) throw new ArgumentException("Ban kinh khong the am");
                r = value; 
            }
        }
        public Point C
        {
            get { return c; }
            set { c = value; }
        }
        public Circle(double r, Point c)
        {
            this.r = r;
            this.c = c;
        }
        public double Area()
        {
            return Math.PI * r * r;
        }
        public void Move(double dx, double dy)
        {
            c.X += dx;
            c.Y += dy;
        }

    } // End of Circle class

    internal class Program
    {
        static void Main(string[] args)
        {
            //int nPoints;
            //const int Max = 100;
            //Point gocToaDo = new Point(0, 0);
            
            //do
            //{
            //    Console.Write("Nhap so diem: ");
            //    nPoints = int.Parse(Console.ReadLine());
            //}while (nPoints <= 0 || nPoints > Max);
            //Point[] pList = new Point[nPoints];

            //for(int i = 0; i < nPoints; i++)
            //{
            //    Console.WriteLine($"Nhap diem thu {i+1}: ");
            //    pList[i] = new Point(0, 0);
            //    pList[i].Nhap();
            //}
            //Console.WriteLine("Danh sach diem:");
            //for(int i = 0;i < nPoints; i++)
            //{
            //    pList[i].Xuat();
            //}

            //Point nearestPoint = pList[0];
            //double nearestDistance = pList[0].khoangCach(gocToaDo);
            //for(int i = 1; i < nPoints; i++ )
            //{
            //    if (pList[i].khoangCach(gocToaDo) < nearestDistance)
            //    {
            //        nearestPoint = pList[i];
            //    }
            //}
            //Console.WriteLine("Diem gan goc toa do nhat:");
            //nearestPoint.Xuat();

            //Point p1 = pList[0];
            //Point p2 = pList[1];
            //double nearestDistance_Points = p1.khoangCach(p2);
            //for(int i = 0; i < nPoints - 1; i++)
            //{
            //    for(int j = i + 1; j < nPoints; j++)
            //    {
            //        if (pList[i].khoangCach(pList[j]) < nearestDistance_Points)
            //        {
            //            nearestDistance_Points = pList[i].khoangCach(pList[j]);
            //            p1 = pList[i];
            //            p2 = pList[j];
            //        }
            //    }
            //}
            //Console.WriteLine("Cap diem gan nhau nhat:");
            //p1.Xuat();
            //p2.Xuat();

            
            Circle[] cList = new Circle[4];
            cList[0] = new Circle(1, new Point(1, 2));
            cList[1] = new Circle(2, new Point(1, 4));
            cList[2] = new Circle(3, new Point(1, 5));
            cList[3] = new Circle(4, new Point(1, 15));

            for(int i = 0;i < 4; i++)
            {
                Console.WriteLine("Dien tich hinh tron thu {0}: {1}", i+1, cList[i].Area());
            }
            cList[0].Move(1,1);
            Console.WriteLine("Tam hinh tron thu nhat sau khi di chuyen: ");
            cList[0].C.Xuat();
        }
    }
}
