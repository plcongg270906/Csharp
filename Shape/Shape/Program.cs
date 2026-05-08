using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shape
{
    public class Shape
    {
        private string Name { get; set; }
        public Shape(string name) { Name = name; }
        public virtual double Area() { return 0; }
        public virtual string GetName()
        {
            return "Shape";
        }
    }
    public class Rectangle : Shape
    {
        private double Width {  get; set; }
        private double Height { get; set; }
        public Rectangle(double width, double height) : base("Rectangle")
        {
            Width = width;
            Height = height;
        }
        public override double Area()
        {
            return Width * Height;
        }
        public override string GetName()
        {
            return "Rectangle";
        }
    }
    public class Square : Rectangle
    {
        public Square(double side) : base(side, side) { }
        public override string GetName()
        {
            return "Square";
        }
    }
    public class Circle : Shape
    {
        private double Radius { get; set; }
        public Circle(double radius) : base("Circle")
        {
            Radius = radius;
        }
        public override double Area()
        {
            return Radius * Radius * Math.PI;
        }
        public override string GetName()
        {
            return "Circle";
        }
    }
    public class Triangle : Shape
    {
        private double a {  get; set; }
        private double b { get; set; }
        private double c { get; set; }
        public Triangle(double a, double b, double c) : base("Triangle")
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }
        public override double Area()
        {
            double p = (a + b + c) / 2;
            return Math.Sqrt(p*(p - a)*(p - b)*(p - c));
        }
        public override string GetName()
        {
            return "Triangle";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Shape> ds = new List<Shape>()
            {
                new Rectangle(5,10),
                new Square(5),
                new Triangle(3,4,5),
                new Circle(5)
            };
            Console.WriteLine("Danh sach cac hinh va dien tich cua chung: ");
            foreach(Shape s in ds)
            {
                Console.WriteLine($"{s.GetName()} - {s.Area()}");
            }
            double maxArea = ds[0].Area();
            Shape maxShape = ds[0];
            foreach (Shape s in ds)
            {
                if(s.Area() > maxArea) { maxArea = s.Area(); maxShape = s; }
            }
            Console.Write("\nHinh co dien tich lon nhat la: ");
            Console.WriteLine(maxShape.GetName());
            ds = ds.OrderByDescending(s => s.Area()).ToList();
            Console.WriteLine("\nSau khi sap xep giam dan theo dien tich: ");
            foreach (Shape s in ds)
            {
                Console.WriteLine($"{s.GetName()} - {s.Area()}");
            }
        }
    }
}
