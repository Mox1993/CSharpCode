var namen = new List<string>();
var preise = new List<decimal>();
var bestaende = new List<int>();

Anlegen(namen, preise, bestaende, "Schraube", 0.10m, 500);
Anlegen(namen, preise, bestaende, "Dübel", 0.05m, 300);
Anlegen(namen, preise, bestaende, "Hammer", 12.90m, 4);
Verkaufen(namen, bestaende, "Hammer", 2);

bestaende[2] -= 10;
namen.RemoveAt(0);

Console.WriteLine($"{namen[0]}: {preise[0]} €");
Console.WriteLine($"Bestand: {bestaende[0]}");
Console.WriteLine(Lagerwert(preise, bestaende));

void Anlegen(List<string> namensListe, List<decimal> preiseListe, List<int> bestaendeList, string name, decimal preis, int bestand)
{
    namensListe.Add(name);
    preiseListe.Add(preis);
    bestaende.Add(bestand);
}

void Verkaufen(List<string> namensList, List<int> bestandsListe, string name, int anzahl)
{
    for (int i = 0; i < namensList.Count; i++)
    {
        if (namensList[i] == name)
        {
            bestandsListe[i] -= anzahl;
        }
    }
}

decimal Lagerwert(List<decimal> preisListe, List<int> bestandsListe)
{
    decimal summe = 0m;
    
    for(int i = 0; i < preisListe.Count; i++)
    {
        summe += preisListe[i] * bestandsListe[i];
    }

    return summe;
}









public class Lager
{
    private readonly List<Artikel> _artikelListe = new();

    public void Anlegen(string name, decimal preis, int bestand)
    {
        var neuerArtikel = new Artikel(name, preis, bestand);
        _artikelListe.Add(neuerArtikel);
    }

    public void Verkaufen(string name, int anzahl)
    {
        var artikel = FindeArtikel(name);
        if (artikel == null)
        {
            Console.WriteLine($"Artikel '{name}' nicht gefunden!");
            return;
        }

        artikel.Verkaufen(anzahl);
    }

    public void Entfernen(string name)
    {
        var artikel = FindeArtikel(name);
        if (artikel != null)
        {
            _artikelListe.Remove(artikel); // Löscht Name, Preis UND Bestand sauber zusammen!
        }
    }

    public Artikel? FindeArtikel(string name)
    {
        foreach (var artikel in _artikelListe)
        {
            if (artikel.Name == name)
                return artikel;
        }
        return null;
    }

    public decimal Lagerwert()
    {
        decimal summe = 0m;
        foreach (var artikel in _artikelListe)
        {
            summe += artikel.Preis * artikel.Bestand;
        }
        return summe;
    }
}

