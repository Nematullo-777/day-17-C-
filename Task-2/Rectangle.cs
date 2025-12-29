using System;

namespace Task_2;

public class Rectangle : Shape
{
    private double width;
    private double height;

    public Rectangle(string color, double width, double height) : base(color)
    {
        this.width = width;
        this.height = height;
    }

    public override string ToString()
    {
        return $"Rectangle: {base.ToString()}, Width: {width}, Height: {height}";
    }

    public override double Area()
    {
        return width * height;
    }

    public override double Perimeter()
    {
        return 2 * (width + height);
    }
}