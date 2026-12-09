using ConsoleMenuLib;

using ConsoleOfTask1;
using ConsoleOfTask2;
using ConsoleOfTask3;
using ConsoleOfTask4;
using ConsoleOfTask5;
using ConsoleOfTask6;

using WinFormsOfTask1;
using WinFormsOfTask2;
using WinFormsOfTask3;
using WinFormsOfTask4;
using WinFormsOfTask5;
using WinFormsOfTask6;

using System.Text;

namespace WinFormsOfTask1;

internal static class MainProg
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        ConsoleMenu.LabNumber = 7;
        ConsoleMenu.SymbolFiller = '^';
        ConsoleMenu.LabTasks = new List<StringBuilder>
        {
            new StringBuilder($"""
                Функция вычисления количества строк двумерного массива, в которых среднее арифметическое элементов меньше нуля.
                """),
            new StringBuilder($"""
                Составить программу, содержащую функцию вычисления значений в которых среднее арифметическое элементов меньше нуля.
                """),
            new StringBuilder($"""
                Составить программу, содержащую функцию для нахождения суммы элементов одномерного массива А длины N.
                """),
            new StringBuilder("Вычислить u, v, k."),
            new StringBuilder("Проверить, лежат ли точки в одной плоскости."),
            new StringBuilder("Найти площадь треугольника и периметр."),
        };
        ConsoleMenu.Init();

        while (true)
        {
            Console.Clear();
            ConsoleMenu.WriteMenu();

            string? choosedTaskNumber = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(choosedTaskNumber))
                continue;

            switch (choosedTaskNumber)
            {
                case "1":
                    Task1.Run();
                    break;
                case "2":
                    Task2.Run();
                    break;
                case "3":
                    Task3.Run();
                    break;
                case "4":
                    Task4.Run();
                    break;
                case "5":
                    Task5.Run();
                    break;
                case "6":
                    Task6.Run();
                    break;
                case "7":
                    Application.Run(new FormOf1());
                    break;
                case "8":
                    Application.Run(new FormOf2());
                    break;
                case "9":
                    Application.Run(new FormOf3());
                    break;
                case "10":
                    Application.Run(new FormOf4());
                    break;
                case "11":
                    Application.Run(new FormOf5());
                    break;
                case "12":
                    Application.Run(new FormOf6());
                    break;
            }
        }
    }
}