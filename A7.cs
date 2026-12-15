using System;

public static class A7
{

    public static void ErstelleLadungsliste(int[][] ladungsliste, Double nutzlast_kg, int maxAnzahl_Palette)
    {
        int lkw = 1;
        Double gewicht = 0;
        int anzahl = 0;

        for (int i = 0; i < ladungsliste.Length; i++)
        {
            if (lkw <= 10)
            {
                if (gewicht + ladungsliste[i][0] > nutzlast_kg || anzahl + 1 > maxAnzahl_Palette)
                {
                    gewicht = 0;
                    anzahl = 0;
                    lkw++;
                }

                if (lkw <= 10)
                {
                    ladungsliste[i][1] = lkw;
                    gewicht += ladungsliste[i][0];
                    anzahl++;
                }
            }

        }
    }
    static int[][] Liste(params int[] gewichte)
    {
        int[][] l = new int[gewichte.Length][];
        for (int i = 0; i < gewichte.Length; i++)
        {
            l[i] = new int[] { gewichte[i], 0, 276000 + i };
        }
        return l;
    }

    static void Zeige(int[][] l)
    {
        string s = "";
        for (int i = 0; i < l.Length; i++) { s = s + l[i][1] + " "; }
        Console.WriteLine(s);
    }

    public static void Run()
    {
        int[][] a = Liste(800, 500, 600, 700, 200, 200, 200, 200);
        ErstelleLadungsliste(a, 1500, 3);
        Zeige(a); // erwartet / diharapkan: 1 1 2 2 2 3 3 3

        int[][] b = Liste(10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10);
        ErstelleLadungsliste(b, 1500, 1);
        Zeige(b); // erwartet / diharapkan: 1 2 3 4 5 6 7 8 9 10 0 0
    }
}