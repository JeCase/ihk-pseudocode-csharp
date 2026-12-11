using System;

public static class A5
{
    public static void erzeugeListe(int persnr, int monat, int jahr, int[,] zeiten)
    {
        schreibeKopf(persnr, jahr, monat);

        int anwMonat = 0;
        int idx = 0;
        int n = zeiten.GetLength(0);


        for (int tag = 0; tag <= tageImMonat(monat, jahr); tag++)
        {
            int std1 = -1, min1 = -1, std2 = -1, min2 = -1;
            int anzahl = 0;

            while (idx < n && zeiten[idx, 0] == tag)
            {
                if (anzahl == 0)
                {
                    std1 = zeiten[idx, 1];
                    min1 = zeiten[idx, 2];
                }
                else
                {
                    std2 = zeiten[idx, 1];
                    min2 = zeiten[idx, 2];
                }
                idx++;
                anzahl++;
            }

            int anwTag = 0;
            string bemerkung = "";

            if (anzahl == 2)
            {
                anwTag = (std2 * 60 + min2) - (std1 * 60 + min1);
            }
            else if (anzahl == 1)
            {
                bemerkung = "Buchung fehlt";
            }
            else
            {
                bemerkung = "nicht anwesend";
            }

            schreibeZeile(tag, std1, min1, std2, min2, anwTag, bemerkung);
            anwMonat += anwTag;
        }
        schreibeFuss(anwMonat);
    }

    static int tageImMonat(int monat, int jahr) { return DateTime.DaysInMonth(jahr, monat); }
    static void schreibeKopf(int persnr, int jahr, int monat)
    {
        Console.WriteLine($"Mitarbeiter: {persnr} {monat}/{jahr}");
        Console.WriteLine("Tag Kommen Gehen Anwesenheit Bemerkung");
        Console.WriteLine("=============================================");
    }
    static string zeit(int std, int min)
    {
        if (std == -1) { std = 0; min = 0; }
        return std.ToString("D2") + ":" + min.ToString("D2");
    }

    static void schreibeZeile(int tag, int std1, int min1, int std2, int min2, int anwTag, String bemerkung)
    {
        Console.WriteLine($"{tag,2}   {zeit(std1, min1)}   {zeit(std2, min2)}   {zeit(anwTag / 60, anwTag % 60)}   {bemerkung}");
    }

    static void schreibeFuss(int anwMonat)
    {
        Console.WriteLine("=============================================");
        Console.WriteLine("Summe Anwesenheit: " + zeit(anwMonat / 60, anwMonat % 60));
    }

    public static void Run()
    {
        int[,] zeiten =
{
            { 2, 8, 10 }, { 2, 17, 20 },
            { 3, 7, 50 },
            { 6, 8, 0 }, { 6, 16, 0 },
            { 7, 16, 30 },
            { 8, 8, 20 }, { 8, 16, 40 },
            { 30, 8, 10 }
        };
        erzeugeListe(12345, 10, 2019, zeiten);
    }
}