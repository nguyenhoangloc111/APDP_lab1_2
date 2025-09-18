using System;

namespace lab1_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Figure triangle = new Triangle(3, 4); // base=3, height=4
            Figure circle = new Circle(5); // radius=5
            Figure rectangle = new Rectangle(6, 2); // width=6, height=2

            Console.WriteLine($"Triangle area: {triangle.Area()}");
            Console.WriteLine($"Circle area: {circle.Area()}");
            Console.WriteLine($"Rectangle area: {rectangle.Area()}");
        }
    }
}
