using ToolsForRunLabLib;
using ConsoleMenuLib;

namespace ConsoleOfTask3;

public static class Task3
{
    public static void Run()
    {
        while (true)
        {
            Console.Clear();
            ConsoleMenu.WriteTask(3);
            ConsoleMenu.Write("Введите длину N массива A: ");

            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return;

            if (!int.TryParse(input, out int N))
                continue;

            var A = new double[N];

            Random r = new();
            for (int i = 0; i < N; i++)
                A[i] = r.Next(0, 100);

            ConsoleMenu.WriteFiller();
            ConsoleMenu.Write("Сгенерированный массив: ");

            foreach (var elem in A)
                Console.Write(elem + "; ");
            Console.WriteLine();

            ConsoleMenu.WriteFiller();
            ConsoleMenu.WriteLine($"Сумма элементов: {ToolsForRunLab.SumElems(A)}");
            ConsoleMenu.WriteContinue();
        }
    }
}
