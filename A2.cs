using System;

public class Abfahrtszeit
{
    public DateTime Datum { get; }
    public int halteStellenNr { get; }
    public int planAbfahrt { get; }
    public int istAbfahrt { get; }


    public Abfahrtszeit(DateTime datum, int nr, int plan, int ist)
    {
        Datum = datum; halteStellenNr = nr; planAbfahrt = plan; istAbfahrt = ist;
    }
}

public static class A2
{
    public static int[] ermittleFahrzeiten(Abfahrtszeit[] fahrzeit)
    {
        int[] anzahl = new int[16];

        for (int i = 0; i < fahrzeit.Length - 1; i++)
        {
            Abfahrtszeit a = fahrzeit[i];
            Abfahrtszeit b = fahrzeit[i + 1];

            if (a.Datum == b.Datum)
            {
                int planAbfahrt = b.planAbfahrt - a.planAbfahrt;
                int istAbfahrt = b.istAbfahrt - a.istAbfahrt;

                int prueft = istAbfahrt - planAbfahrt;

                if (prueft > 2)
                {
                    anzahl[a.halteStellenNr]++;
                }
            }

        }
        return anzahl;
    }

    public static void Run()
    {
        int[] plan = { 480, 483, 485, 488, 490, 493, 496, 499, 502, 505, 508, 512, 516, 520, 524, 528 };
        var liste = new Abfahrtszeit[32];
        for (int tag = 0; tag < 2; tag++)
            for (int h = 0; h < 16; h++)
            {
                int verz = 0;
                if (tag == 1 && h >= 2) verz += 4;
                liste[tag * 16 + h] = new Abfahrtszeit(new DateTime(2024, 9, 1 + tag), h, plan[h], plan[h] + verz);
            }

        int[] ergebnis = ermittleFahrzeiten(liste);
        for (int s = 0; s < ergebnis.Length; s++)
            Console.WriteLine($"Strecke {s}: {ergebnis[s]}");
    }
}