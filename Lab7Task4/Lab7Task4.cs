using ToolsForRunLabLib;
using ConsoleMenuLib;

namespace ConsoleOfTask4;

public static class Task4
{
    public static void Run()
    {
        while (true)
        {
            Console.Clear();
            ConsoleMenu.WriteTask(4);
            ConsoleMenu.Write("Введите значение a: ");

            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return;

            if (!double.TryParse(input, out double a))
            {
                ConsoleMenu.WriteFiller();
                ConsoleMenu.WriteLine(
                    "Ошибка! Вы ввели невозможное значение. Попробуйте ещё раз.");
                ConsoleMenu.WriteContinue();
                continue;
            }

            ConsoleMenu.Write("Введите значение b: ");

            input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return;

            if (!double.TryParse(input, out double b))
            {
                ConsoleMenu.WriteFiller();
                ConsoleMenu.WriteLine(
                    "Ошибка! Вы ввели невозможное значение. Попробуйте ещё раз.");
                ConsoleMenu.WriteContinue();
                continue;
            }

            ConsoleMenu.WriteFiller();

            ToolsForRunLab.CalcU(a, b, out double u);

            ConsoleMenu.WriteLine($"Вычисленное значение u: {u}");

            ToolsForRunLab.CalcV(a, b, out double v);

            ConsoleMenu.WriteLine($"Вычисленное значение v: {v}");
            ConsoleMenu.WriteFiller();

            double k = 0;
            ToolsForRunLab.CalcK(u, v, ref k);

            ConsoleMenu.WriteLine($"Вычисленное значение k: {k}");
            ConsoleMenu.WriteContinue();
        }
    }
}
