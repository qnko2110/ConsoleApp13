using System;

namespace ConsoleApp13
{
    class Program
    {
        static void Main(string[] args)
        {
            Rectangle firstRect = new Rectangle(3, 6);
            Console.WriteLine("The area is" + firstRect.Area());

            Rectangle seconRect = new Rectangle();
            Console.WriteLine("The area is" + seconRect.Area());
            Circle cir1 = new Circle(2.4);
            Console.WriteLine("The area is" + cir1.Area());
            Circle cir2 = new Circle();
            Console.WriteLine("The area is" + cir2.Area());
        }
    }

    class Rectangle
    {
        private double height;
        private double width;
        public Rectangle()
        {
            height = 0.0;
            width = 0.0;
        }
        public Rectangle(double h, double w)
        {
            height = h;
            width = w;
        }
        public double Area()
        {
            return height * width;
        }
    }
    class Circle
    {
        private double radius;
        public Circle()
        {
            radius = 0.0;
        }
        public Circle(double r)
        {
            radius = r;

        }
        public double Area()
        {
            return radius * radius * Math.PI;
        }
    }
}



