using ToolsForRunLabLib;
using ConsoleMenuLib;

namespace ConsoleOfTask1;

public static class Task1
{
    public static void Run()
    {
        while (true)
        {
            Console.Clear();
            ConsoleMenu.WriteTask(1);
            ConsoleMenu.Write("Введите кол-во строк для заполнения: ");

            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return;

            if (!int.TryParse(input, out int stringsCount) || stringsCount < 1)
            {
                ConsoleMenu.WriteLine(
                    "Ошибка! Вы ввели невозможное значение. Попробуйте ещё раз.");
                ConsoleMenu.WriteContinue();
                continue;
            }

            ConsoleMenu.Write("Введите длину строк для заполнения: ");

            input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return;

            if (!int.TryParse(input, out int stringsLength) || stringsCount < 1)
            {
                ConsoleMenu.WriteLine(
                    "Ошибка! Вы ввели невозможное значение. Попробуйте ещё раз.");
                ConsoleMenu.WriteContinue();
                continue;
            }

            ConsoleMenu.WriteFiller();

            var stringWithNumbers = new double[stringsCount, stringsLength];

            for (int i = 0; i < stringsCount; i++)
            {
                ConsoleMenu.WriteLine($"-ЗАПОЛНЕНИЕ-{i + 1}-СТРОКИ-{ConsoleMenu.SymbolFiller}");

                for (int j = 0; j < stringsLength; j++)
                {
                    ConsoleMenu.Write($"Введите значение элемента №{j + 1}: ");

                    input = Console.ReadLine();

                    if (!double.TryParse(input, out double value))
                        continue;

                    stringWithNumbers[i, j] = value;
                }

                ConsoleMenu.WriteLine($"-СТРОКА-{i + 1}-ЗАПОЛНЕНА-{ConsoleMenu.SymbolFiller}");
            }

            ConsoleMenu.WriteFiller();
            ConsoleMenu.WriteLine(
                $"Кол-во строк, в которых ср. ар. < 0: {ToolsForRunLab.FindCountRow(stringWithNumbers)}");
            ConsoleMenu.WriteContinue();
        }
    }
}
