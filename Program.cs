using System;
class Program
{
    static void Main()
    {
        Console.WriteLine($"int min: {int.MinValue}, max: {int.MaxValue}");
        Console.WriteLine($"float min: {float.MinValue}, max: {float.MaxValue}");
        Console.WriteLine($"long min: {long.MinValue}, max: {long.MaxValue}");
        Console.WriteLine($"double min: {double.MinValue}, max: {double.MaxValue}");
        Console.WriteLine($"char min: {char.MinValue}, max: {char.MaxValue}");
        Console.WriteLine($"bool min: False, max: True");


        double side1 = 10.5;
        double side2 = 5.0;
        Rectangle rec = new Rectangle(side1, side2);
        Console.WriteLine($"{rec.Area}, {rec.Perimeter}");


        Point p1 = new Point(0, 0);
        Point p2 = new Point(5, 0);
        Point p3 = new Point(3, 2);
        Figure triangle = new Figure(p1, p2, p3);
        Console.WriteLine($"Figure: {triangle.Name}");
        Console.WriteLine($"Perimeter: {triangle.PerimeterCalculator()}");
        Console.WriteLine($"LengthSide: {triangle.LengthSide(p1, p2)}, {triangle.LengthSide(p2, p3)}, {triangle.LengthSide(p3, p1)}");
    }
}
public class Rectangle
{
    private double sideA;
    private double sideB;
    public Rectangle(double a, double b)
    {
        sideA = a;
        sideB = b;
    }
    private double CalculatePerimeter()
    {
        return (sideA * 2 + sideB * 2);
    }
    private double CalculateArea()
    {
        return (sideA * sideB);
    }
    public double Area
    {
        get
        {
            return CalculateArea();
        }
    }
    public double Perimeter
    {
        get
        {
            return CalculatePerimeter();
        }
    }
}
public class Point
{
    public int X { get; }
    public int Y { get; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}
public class Figure
{
    public string Name { get; set; }
    private Point[] points;
    public Figure(Point p1, Point p2, Point p3)
    {
        points = new Point[] { p1, p2, p3 };
        Name = "Triangle";
    }
    public Figure(Point p1, Point p2, Point p3, Point p4)
    {
        points = new Point[] { p1, p2, p3, p4 };
        Name = "Quadrilateral";
    }
    public Figure(Point p1, Point p2, Point p3, Point p4, Point p5)
    {
        points = new Point[] { p1, p2, p3, p4, p5 };
        Name = "Pentagon";
    }
    public double LengthSide(Point A, Point B)
    {
        int deltaX = A.X - B.X;
        int deltaY = A.Y - B.Y;
        return Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
    }
    public double PerimeterCalculator()
    {
        double per = 0;
        for (int i = 0; i < points.Length; i++)
        {
            Point currPoint = points[i];
            Point nextPoint = points[(i + 1) % points.Length];
            per += LengthSide(currPoint, nextPoint);
        }
        return per;
    }
}
