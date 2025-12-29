using System;

namespace Task_2;

public class Shape
{
    private string color;
    public Shape(string color)
    {
        this.color = color;
    }
    public abstract string ToString();
    public abstract double Area();
    public abstract double Perimeter();
}
