using PointsLib;
using ToolsForRunLabLib;
using ConsoleMenuLib;

namespace ConsoleOfTask2;

public static class Task2
{
    public static void Run()
    {
        while (true)
        {
            Console.Clear();
            ConsoleMenu.WriteTask(2);

            PointsLib.Point.SetPoint(out PointsLib.Point point);

            if (point.X is null && point.Y is null)
                break;

            ConsoleMenu.WriteFiller();
            ConsoleMenu.WriteLine(
                $"Вычисленное значение функции a: {ToolsForRunLab.CalcFuncA((double)point.X, (double)point.Y)}");
            ConsoleMenu.WriteLine(
                $"Вычисленное значение функции b: {ToolsForRunLab.CalcFuncB((double)point.X, (double)point.Y)}");
            ConsoleMenu.WriteContinue();
        }
    }
}
