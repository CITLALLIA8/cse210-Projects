using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Prueba individual (paso "Test the Square class")
        Square testSquare = new Square("Red", 3);
        Console.WriteLine(testSquare.GetColor());  // Red
        Console.WriteLine(testSquare.GetArea());   // 9

        // Lista polimórfica
        List<Shape> shapes = new List<Shape>();

        shapes.Add(new Square("Red", 3));
        shapes.Add(new Rectangle("Blue", 4, 5));
        shapes.Add(new Circle("Green", 2));

        foreach (Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area = shape.GetArea();

            Console.WriteLine($"The {color} shape has an area of {area:F2}");
        }
    }
}