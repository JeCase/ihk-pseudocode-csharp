using System;

public class Messung
{
    public DateTime Datum;
    public string? Zeit;
    public int messArt;
    public double istWert;
    public double sollWert;
}

public static class A4
{
    public static void druckeReport(Messung[] messung, int messArtAnzahl, double maxToleranz)
    {
        int[] tagesProtokoll = SetArray(messArtAnzahl);

        for (int i = 0; i < Laenge(messung); i++)
        {

            if (i > 0 && messung[i].Datum != messung[i - 1].Datum)
            {
                DruckeTag(messung[i - 1].Datum, tagesProtokoll);
                tagesProtokoll = SetArray(messArtAnzahl);
            }

            double abweichung = Absolut(messung[i].istWert - messung[i].sollWert) * 100.0 / messung[i].sollWert;

            if (abweichung > maxToleranz)
            {
                tagesProtokoll[messung[i].messArt]++;
            }
        }

        if (Laenge(messung) > 0)
        {
            DruckeTag(messung[Laenge(messung) - 1].Datum, tagesProtokoll);
        }
    }

    static int[] SetArray(int laenge) { return new int[laenge]; }
    static int Laenge(Messung[] a) { return a.Length; }
    static double Absolut(double wert) { return Math.Abs(wert); }
    static void DruckeTag(DateTime datum, int[] tagesProtokoll)
    {
        Console.WriteLine(datum.ToString("yyyy-MM-dd"));
        for (int i = 0; i < tagesProtokoll.Length; i++)
        {
            Console.WriteLine($" messArt {i}: {tagesProtokoll[i]}");
        }
    }

    static Messung M(int tag, int art, double ist, double soll)
    {
        return new Messung { Datum = new DateTime(2019, 4, tag), Zeit = "06:00:00", messArt = art, istWert = ist, sollWert = soll };
    }

    public static void Run()
    {
        Messung[] messung =
        {
            M(1, 1, 76, 80), M(1, 2, 197, 200), M(1, 0, 3.2, 3.41),
            M(2, 0, 76.5, 78), M(2, 0, 220, 200),
            M(3, 2, 3.6, 3.4)
        };

        druckeReport(messung, 3, 5);
    }
}

