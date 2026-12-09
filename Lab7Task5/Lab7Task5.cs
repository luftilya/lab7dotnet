using PointsLib;
using ToolsForRunLabLib;
using ConsoleMenuLib;

namespace ConsoleOfTask5;

public static class Task5
{
    public static void Run()
    {
        while (true)
        {
            Console.Clear();
            ConsoleMenu.WriteTask(5);
            ConsoleMenu.WriteLine(
                $"{ConsoleMenu.SymbolFiller}-ИНИЦИАЛИЗАЦИЯ-ПЕРВОЙ-ТОЧКИ-{ConsoleMenu.SymbolFiller}");

            PointsLib.Point.SetPoint(out PointsLib.Point firstPoint);

            if (firstPoint.X is null && firstPoint.Y is null)
                break;

            Console.WriteLine(
                $"{ConsoleMenu.SymbolFiller}-ИНИЦИАЛИЗАЦИЯ-ВТОРОЙ-ТОЧКИ-{ConsoleMenu.SymbolFiller}");

            PointsLib.Point.SetPoint(out PointsLib.Point secondPoint);

            if (secondPoint.X is null && secondPoint.Y is null)
                break;

            ConsoleMenu.WriteFiller();

            if (PointsLib.Point.IsOneQuater(firstPoint, secondPoint))
                ConsoleMenu.WriteLine("Точки лежат в одной четверти! :)");
            else
                ConsoleMenu.WriteLine("Точки не лежат в одной четверти! :(");
            ConsoleMenu.WriteContinue();
        }
    }
}
