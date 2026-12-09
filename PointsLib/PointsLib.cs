using ConsoleMenuLib;

using System.Drawing;

namespace PointsLib;

public class Point
{
    double? _x = null,
            _y = null;

    public Point()
    {
    }

    public Point(double? X, double? Y)
    {
        _x = X;
        _y = Y;
    }

    public double? X
    {
        get => _x;
        set => _x = value;
    }

    public double? Y
    {
        get => _y;
        set => _y = value;
    }

    public static void SetPoint(out PointsLib.Point Point)
    {
        Point = new();

        ConsoleMenu.Write("Введите значение X: ");
        string? inputX = Console.ReadLine();

        ConsoleMenu.Write("Введите значение Y: ");
        string? inputY = Console.ReadLine();

        if (double.TryParse(inputX, out double X))
            Point.X = X;
        if (double.TryParse(inputY, out double Y))
            Point.Y = Y;
    }

    public void WhatIsQuater(out char? quater)
    {
        if (_x > 0 && _y > 0)
            quater = '1';
        else if (_x < 0 && _y > 0)
            quater = '2';
        else if (_x < 0 && _y < 0)
            quater = '3';
        else if (_x > 0 && _y < 0)
            quater = '4';
        else
            quater = null;
    }

    public static bool IsOneQuater(Point FirstPoint, Point SecondPoint)
    {
        FirstPoint.WhatIsQuater(out char? quaterOfFirstPoint);
        SecondPoint.WhatIsQuater(out char? quaterOfSecondPoint);

        return quaterOfFirstPoint == quaterOfSecondPoint;
    }

    public static void DistanceBetweenTwoPoints(
        Point FirstPoint, 
        Point SecondPoint, 
        out double? Distance)
    {
        if (FirstPoint.X is not null
            && SecondPoint.X is not null
            && FirstPoint.Y is not null
            && SecondPoint.Y is not null)
            Distance = Math.Sqrt(
            Math.Pow((double)(SecondPoint.X - FirstPoint.X), 2)
            + Math.Pow((double)(SecondPoint.Y - FirstPoint.Y), 2));
        else
            Distance = null;
    }

    public static void SetDefaultIfNull(
        Point FirstPoint,
        Point SecondPoint,
        Point ThirdPoint)
    {
        if (FirstPoint.X is null)
            FirstPoint.X = 0D;
        if (FirstPoint.Y is null)
            FirstPoint.Y = 0D;

        if (SecondPoint.X is null)
            SecondPoint.X = 2D;
        if (SecondPoint.Y is null)
            SecondPoint.Y = 0D;

        if (ThirdPoint.X is null)
            ThirdPoint.X = 1D;
        if (ThirdPoint.Y is null)
            ThirdPoint.Y = 2D;
    }

    public static void SquareOfTriangle(
        Point FirstPoint,
        Point SecondPoint,
        Point ThirdPoint,
        out double? Square)
    {
        SetDefaultIfNull(FirstPoint, SecondPoint, ThirdPoint);

        Point mp = new Point(
            ((double)(FirstPoint.X + SecondPoint.X) / 2D), (double)FirstPoint.Y
        );

        DistanceBetweenTwoPoints(mp, ThirdPoint, out double? h);
        DistanceBetweenTwoPoints(FirstPoint, SecondPoint, out double? a);

        Square = (a * h) / 2D;
    }

    public static void PerimetrOfTriangle(
        Point FirstPoint,
        Point SecondPoint,
        Point ThirdPoint,
        out double? Perimetr)
    {
        SetDefaultIfNull(FirstPoint, SecondPoint, ThirdPoint);

        DistanceBetweenTwoPoints(FirstPoint, SecondPoint, out double? firstSide);
        DistanceBetweenTwoPoints(SecondPoint, ThirdPoint, out double? secondSide);
        DistanceBetweenTwoPoints(ThirdPoint, FirstPoint, out double? thirdSide);

        Perimetr = firstSide + secondSide + thirdSide;
    }
}
