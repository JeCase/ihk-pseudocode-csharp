using System;

public class Date
{
    DateTime dt;
    public Date(int jahr, int monat, int tag, int std, int min) { dt = new DateTime(jahr, monat, tag, std, min, 0); }
    public int GetDay() { return dt.Day; }
    public int GetHour() { return dt.Hour; }
    public int GetDaysOfMonth() { return DateTime.DaysInMonth(dt.Year, dt.Month); }
}

public class ComeLeave
{
    public required Date Date;
    public int ComeInOut;
    public int NoPeople;
}

public static class A6
{
    public static int[][] CountVisitors(ComeLeave[] entry)
    {
        int tage = entry[0].Date.GetDaysOfMonth();
        int[][] tab = new int[tage][];
        for (int t = 0; t < tage; t++)
        {
            tab[t] = new int[10];
        }

        for (int i = 0; i < entry.Length; i++)
        {
            int tag = entry[i].Date.GetDay() - 1;
            int spalte = entry[i].Date.GetHour() - 9;

            if (entry[i].ComeInOut == 0)
            {
                for (int s = spalte; s < 10; s++)
                {
                    tab[tag][s] = tab[tag][s] + entry[i].NoPeople;
                }
            }
            else
            {
                for (int s = spalte + 1; s < 10; s++)
                {
                    tab[tag][s] = tab[tag][s] - entry[i].NoPeople;
                }
            }
        }
        return tab;
    }

    static ComeLeave E(int std, int min, int art, int anz)
    {
        return new ComeLeave { Date = new Date(2023, 5, 22, std, min), ComeInOut = art, NoPeople = anz };
    }

    public static void Run()
    {
        ComeLeave[] entry =
        {
            E(9, 0, 0, 1), E(9, 0, 0, 2), E(9, 1, 0, 30),
            E(12, 0, 1, 1), E(12, 1, 0, 2), E(12, 2, 1, 1)
        };
        int[][] tab = CountVisitors(entry);
        Console.WriteLine(string.Join(" ", tab[21]));
    }
}
