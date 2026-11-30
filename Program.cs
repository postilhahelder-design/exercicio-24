// EXERCICIO 25
using System;

class Ponto
{
    public int X;
    public int Y;

    public Ponto(int x, int y)
    {
        X = x;
        Y = y;
    }
}

class Program
{
    static void Main()
    {
        Ponto p1 = new Ponto(5, 10);
        Ponto p2 = new Ponto(5, 10);

        Console.WriteLine(p1 == p2);

        Ponto p3 = p1;
        p3.X = 20;

        Console.WriteLine("P1: " + p1.X + ", " + p1.Y);
    }
}