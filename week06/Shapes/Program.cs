using System;

class Program
{
    static void Main(string[] args)
    {
        Square square = new Square("Blue", 5);
        Rectangle rectangle = new Rectangle("Red", 4, 6);
        Circle circle = new Circle("Green", 3);

        Console.WriteLine("SQUARE");
        Console.WriteLine($"Color: {square.GetColor()}");
        Console.WriteLine($"Area: {square.GetArea()}");

        Console.WriteLine("\nRECTANGLE");
        Console.WriteLine($"Color: {rectangle.GetColor()}");
        Console.WriteLine($"Area: {rectangle.GetArea()}");

        Console.WriteLine("\nCIRCLE");
        Console.WriteLine($"Color: {circle.GetColor()}");
        Console.WriteLine($"Area: {circle.GetArea():F2}");
    }
}