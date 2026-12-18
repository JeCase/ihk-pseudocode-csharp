using System;

public class Strecke
{
    public string Start;
    public string Ziel;
    public double Preis;
    public Strecke(string start, string ziel, double preis) { Start = start; Ziel = ziel; Preis = preis; }
}

public class Route
{
    Strecke[] strecken;
    public Route(Strecke[] s) { strecken = s; }
    public Strecke[] GetStrecken() { return strecken; }
}

public class Angebot
{
    public int Angebotsnummer;
    public string? Kundennummer;
    public double PreisOhneRabatt;
    public double PreisMitRabatt;
    public double RabattProzentsatz;
    public Route? Route;
}

public class AngebotErstellung
{
    public Angebot ErstelleAngebot(string kundennummer, string startOrt, string zielOrt, double gewicht, DateTime versandTermin)
    {
        Angebot? angebot = null;
        Route[] routen = GetRouten(startOrt, zielOrt, versandTermin);
        int besteRoute = 0;

        double minPreis = 0;
        double rabatt = GetGewichtsRabattInProzent(gewicht);
        double kundenRabatt = GetKundenRabattInProzent(kundennummer);


        if (routen.Length == 0) return null;

        for (int r = 0; r < routen.Length; r++)
        {
            Strecke[] strecke = routen[r].GetStrecken();

            double summe = 0;
            for (int st = 0; st < strecke.Length; st++)
            {
                summe += strecke[st].Preis;
            }
            if (r == 0 || minPreis > summe)
            {
                minPreis = summe;
                besteRoute = r;
            }
        }


        if (rabatt < kundenRabatt)
        {
            rabatt = kundenRabatt;
        }


        double preisOhne = GetPreisOhneRabatt(minPreis, gewicht);

        angebot = new Angebot();
        angebot.Angebotsnummer = ErzeugeAngebotsnummer(kundennummer);
        angebot.Kundennummer = kundennummer;
        angebot.PreisOhneRabatt = preisOhne;
        angebot.PreisMitRabatt = preisOhne * (1 - (rabatt / 100));
        angebot.RabattProzentsatz = rabatt;
        angebot.Route = routen[besteRoute];

        return angebot;
    }

    public int ErzeugeAngebotsnummer(string kundenNummer) { return 1001; }
    public double GetPreisOhneRabatt(double routenpreis, double gewicht) { return routenpreis * gewicht; }
    public double GetGewichtsRabattInProzent(double gewicht) { return gewicht >= 100 ? 5 : 0; }
    public double GetKundenRabattInProzent(string kundenNummer) { return kundenNummer == "K1" ? 8 : 2; }

    public Route[] GetRouten(string startOrt, string zielOrt, DateTime versandTermin)
    {
        if (startOrt != "B" || zielOrt != "K") return new Route[0];
        return new Route[]
        {
            new Route(new Strecke[] { new Strecke("B", "HH", 1.80), new Strecke("HH", "K", 2.20) }),
            new Route(new Strecke[] { new Strecke("B", "K", 4.50) }),
            new Route(new Strecke[] { new Strecke("B", "L", 1.10), new Strecke("L", "F", 1.60), new Strecke("F", "K", 0.90) })
        };
    }
}

public static class A8
{
    public static void Run()
    {
        AngebotErstellung ae = new AngebotErstellung();
        DateTime tag = new DateTime(2015, 5, 15);

        Angebot a1 = ae.ErstelleAngebot("K1", "B", "K", 100, tag);
        Console.WriteLine($"{a1.PreisOhneRabatt} -> {a1.PreisMitRabatt} ({a1.RabattProzentsatz}%)");
        // erwartet / diharapkan: 360 -> 331.2 (8%)

        Angebot a2 = ae.ErstelleAngebot("K2", "B", "K", 100, tag);
        Console.WriteLine($"{a2.PreisOhneRabatt} -> {a2.PreisMitRabatt} ({a2.RabattProzentsatz}%)");
        // erwartet / diharapkan: 360 -> 342 (5%)

        Angebot a3 = ae.ErstelleAngebot("K1", "B", "X", 100, tag);
        Console.WriteLine(a3 == null ? "kein Angebot" : "Fehler");
        // erwartet / diharapkan: kein Angebot
    }
}