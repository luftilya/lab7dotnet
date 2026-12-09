namespace ToolsForRunLabLib;

public class ToolsForRunLab
{
    public static int FindCountRow(double[,] Numbers)
    {
        var count = 0;

        for (int i = 0; i < Numbers.GetLength(0); i++)
        {
            var summary = 0D;

            for (int j = 0; j < Numbers.GetLength(1); j++)
                summary += Numbers[i, j];

            if (summary / Numbers.GetLength(1) < 0)
                ++count;
        }

        return count;
    }

    public static double CalcFuncA(double X, double Y)
        => (Math.Sqrt(Math.Abs(X - 1D)) - Math.Sqrt(Math.Abs(Y)))
            / (1D + (Math.Pow(X, 2) / 2D) + (Math.Pow(Y, 2) / 4D));

    public static double CalcFuncB(double X, double Z)
        => X * (Math.Atan(Z) + Math.E);

    public static double SumElems(double[] Array)
        => Array.Sum();

    public static void CalcU(in double A, in double B, out double U)
        => U = Math.Max(A, B - A);

    public static void CalcV(in double A, in double B, out double V)
        => V = Math.Min(A * B, A + B);

    public static void CalcK(in double U, in double V, ref double K)
        => K = Math.Min(U + V * 2, Math.PI);
}
