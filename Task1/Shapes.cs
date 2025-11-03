using Task1;

IShape sphere = new Sphere(5);
Console.WriteLine("Sphere:");
Console.WriteLine($"Area: {sphere.CalculateArea():F3}");
Console.WriteLine($"Volume: {sphere.CalculateVolume():F3}");
Console.WriteLine();

IShape cylinder = new Cylinder(3, 7);
Console.WriteLine("Cylinder:");
Console.WriteLine($"Area: {cylinder.CalculateArea():F3}");
Console.WriteLine($"Volume: {cylinder.CalculateVolume():F3}");
Console.WriteLine();

IShape rectangle = new Rectangle(4, 8);
Console.WriteLine("Rectangle:");
Console.WriteLine($"Area: {rectangle.CalculateArea():F3}");
Console.WriteLine($"Volume: {rectangle.CalculateVolume():F3}");
Console.WriteLine();

IShape cube = new Cube(4);
Console.WriteLine("Cube:");
Console.WriteLine($"Area: {cube.CalculateArea():F3}");
Console.WriteLine($"Volume: {cube.CalculateVolume():F3}");

namespace Task1
{
    public interface IShape
    {
        double CalculateArea();
        double CalculateVolume();
    }

    public class Cube(double side) : IShape
    {
        public double CalculateArea()
        {
            return 6 * (side * side);
        }

        public double CalculateVolume()
        {
            return side * side * side;
        }
    }

    public class Rectangle(double length, double width) : IShape
    {
        public double CalculateArea()
        {
            return length * width;
        }

        public double CalculateVolume()
        {
            return 0;
        }
    }

    public class Cylinder(double radius, double height) : IShape
    {
        public double CalculateArea()
        {
            return 2 * Math.PI * radius * (radius + height);
        }

        public double CalculateVolume()
        {
            return Math.PI * (radius * radius) * height;
        }
    }

    public class Sphere(double radius) : IShape
    {
        public double CalculateArea()
        {
            return 4 * Math.PI * (radius * radius);
        }

        public double CalculateVolume()
        {
            return (4.0 / 3.0) * Math.PI * (radius * radius * radius);
        }
    }
}