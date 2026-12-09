using PointsLib;
using ConsoleMenuLib;

namespace ConsoleOfTask6;

public static class Task6
{
    public static void Run()
    {
        Console.Clear();
        ConsoleMenu.WriteTask(6);
        ConsoleMenu.WriteLine(
            $"{ConsoleMenu.SymbolFiller}-ИНИЦИАЛИЗАЦИЯ-ПЕРВОЙ-ТОЧКИ-{ConsoleMenu.SymbolFiller}");

        PointsLib.Point.SetPoint(out PointsLib.Point firstPoint);

        Console.WriteLine(
            $"{ConsoleMenu.SymbolFiller}-ИНИЦИАЛИЗАЦИЯ-ВТОРОЙ-ТОЧКИ-{ConsoleMenu.SymbolFiller}");

        PointsLib.Point.SetPoint(out PointsLib.Point secondPoint);

        Console.WriteLine(
            $"{ConsoleMenu.SymbolFiller}-ИНИЦИАЛИЗАЦИЯ-ТРЕТЬЕЙ-ТОЧКИ-{ConsoleMenu.SymbolFiller}");

        PointsLib.Point.SetPoint(out PointsLib.Point thirdPoint);

        ConsoleMenu.WriteFiller();

        PointsLib.Point.SquareOfTriangle(firstPoint, secondPoint, thirdPoint, out double? S);
        PointsLib.Point.PerimetrOfTriangle(firstPoint, secondPoint, thirdPoint, out double? P);

        ConsoleMenu.WriteLine($"Площадь треугольника равна {S}");
        ConsoleMenu.WriteLine($"Периметр треугольника равен {P}");
        Console.WriteLine(
            $"точка 1: ({firstPoint.X},{firstPoint.Y}), точка 2: ({secondPoint.X},{secondPoint.Y}), точка 3: ({thirdPoint.X},{thirdPoint.Y})");
        ConsoleMenu.WriteContinue();
    }
}
