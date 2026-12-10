using System;

public class Buchungsdat
{
    public DateTime vonDat;
    public DateTime bisDat;
}

public static class A3
{
    public static int ermittleVerfuegbarkeit(string geraeteTyp, DateTime entleihBeginn, int entleihDauer)
    {
        DateTime entleihEnde = entleihBeginn.AddDays(entleihDauer - 1);

        int[] ids = getGeraetListe(geraeteTyp);
        int ergebniss = 0;

        for (int i = 0; i < ids.Length; i++)
        {
            Buchungsdat[] res = getResDat(ids[i]);
            bool frei = true;

            for (int j = 0; j < res.Length; j++)
            {
                if (res[j].vonDat <= entleihEnde && res[j].bisDat >= entleihBeginn)
                {
                    frei = false;
                }

                if (frei == true && ergebniss == 0)
                {
                    ergebniss = ids[i];
                }
            }
        }
        return ergebniss;
    }

    static int[] getGeraetListe(string geraetTyp)
    {
        if (geraetTyp == "Radlader") return new int[] { 1, 2 };
        return new int[0];
    }

    static Buchungsdat[] getResDat(int geraetId)
    {
        if (geraetId == 1)
            return new Buchungsdat[]
            {
                new Buchungsdat { vonDat = new DateTime(2010, 6, 1),  bisDat = new DateTime(2010, 6, 5) },
                new Buchungsdat { vonDat = new DateTime(2010, 6, 10), bisDat = new DateTime(2010, 6, 12) }
            };
        return new Buchungsdat[] { new Buchungsdat { vonDat = new DateTime(2010, 6, 3), bisDat = new DateTime(2010, 6, 4) } };
    }

    public static void Run()
    {
        Console.WriteLine(ermittleVerfuegbarkeit("Radlader", new DateTime(2010, 6, 6), 3)); // erwartet 1
        Console.WriteLine(ermittleVerfuegbarkeit("Radlader", new DateTime(2010, 6, 5), 2)); // erwartet 2
        Console.WriteLine(ermittleVerfuegbarkeit("Radlader", new DateTime(2010, 6, 4), 3)); // erwartet 0
    }

}