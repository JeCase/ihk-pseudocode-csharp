using System;

public static class A1
{
    public static int ermittlePruefziffer(int[] ziffern)
    {
        int gewicht = 0;

        for (int i = 0; i < 9; i++)
        {
            if (i % 2 == 0)
            {
                gewicht += ziffern[i] * 1;
            }
            else
            {
                gewicht += ziffern[i] * 3;
            }
        }
        return gewicht % 10;
    }

    public static void Run()
    {
        int p = ermittlePruefziffer(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 });
        Console.WriteLine($"A1-Prüfziffer: {p}");
    }
}