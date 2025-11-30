using System;

namespace LABA
{
    class Point
    {
        public double X { get; }
        public double Y { get; }
        public string Name { get; }

        public Point(double x, double y, string name)
        {
            X = x;
            Y = y;
            Name = name;
        }
    }

    class Figure
    {
        private Point[] points;

        public string Name
        {
            get
            {
                string name = "";
                foreach (var p in points)
                    name += p.Name;
                return name;
            }
        }

        public Figure(Point A, Point B, Point C)
        {
            points = new Point[] { A, B, C };
        }

        public Figure(Point A, Point B, Point C, Point D)
        {
            points = new Point[] { A, B, C, D };
        }

        public Figure(Point A, Point B, Point C, Point D, Point E)
        {
            points = new Point[] { A, B, C, D, E };
        }

        public double GetSideLength(Point A, Point B)
        {
            return Math.Sqrt(Math.Pow(B.X - A.X, 2) + Math.Pow(B.Y - A.Y, 2));
        }

        public double CalculatePerimeter()
        {
            double perimeter = 0;

            for (int i = 0; i < points.Length - 1; i++)
            {
                perimeter += GetSideLength(points[i], points[i + 1]);
            }

         
            perimeter += GetSideLength(points[points.Length - 1], points[0]);
            return perimeter;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Point A = new Point(0, 0, "A");
            Point B = new Point(4, 0, "B");
            Point C = new Point(4, 3, "C");

            Figure triangle = new Figure(A, B, C);

            Console.WriteLine($"Фігура: {triangle.Name}");
            Console.WriteLine($"Периметр: {triangle.CalculatePerimeter()}");

            Console.WriteLine("\n Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}