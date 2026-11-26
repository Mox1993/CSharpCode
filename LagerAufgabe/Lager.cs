public class Lager
{
    private readonly List<Artikel> _artikelListe = new();
    public void Anlegen(string name, decimal preis, int bestand)
    {
        var artikel = FindeArtikelIntern(name);
        if (artikel != null)
        {
            if (artikel.Preis == preis)
            {
                artikel.Anlegen(bestand);
                Console.WriteLine($"{bestand} {artikel.Name} hinzugefügt für {artikel.Preis} €");
                return;
            }

            var getrennt = name.IndexOf('*');
            var basisName = getrennt >= 0 ? name[..getrennt] : name;

            for (var nummer = 1; nummer <= _artikelListe.Count + 1; nummer++)
            {
                var variantName = $"{basisName}*{nummer}";
                var vorhandeneVariante = FindeArtikelIntern(variantName);

                if (vorhandeneVariante != null)
                {
                    if (vorhandeneVariante.Preis == preis)
                    {
                        vorhandeneVariante.Anlegen(bestand);
                        Console.WriteLine($"{bestand} {vorhandeneVariante.Name} hinzugefügt für {vorhandeneVariante.Preis} €");
                        return;
                    }
                    continue;
                }

                var variante = new Artikel(variantName, preis, bestand);
                _artikelListe.Add(variante);
                Console.WriteLine($"{bestand} {variante.Name} hinzugefügt für {variante.Preis} €");
                return;
            }
        }

        var neuerArtikel = new Artikel(name, preis, bestand);
        _artikelListe.Add(neuerArtikel);
        Console.WriteLine($"{bestand} {neuerArtikel.Name} hinzugefügt für {neuerArtikel.Preis} €");
    }
   
    public Artikel? FindeArtikel(string name){
        var getrennt = name.IndexOf('*');
        var basisName = getrennt >= 0 ? name[..getrennt] : name;

        Console.WriteLine($"Gefundene Artikel für '{basisName}':");
        foreach (var artikel in _artikelListe)
        {
            if (artikel.Name == basisName
                || artikel.Name.StartsWith(basisName + "*"))
            {
                Console.WriteLine(
                    $"{artikel.Name}: {artikel.Preis} € (Bestand: {artikel.Bestand})");
            }
        }

        return FindeArtikelIntern(name);
    }
    private Artikel? FindeArtikelIntern(string name) =>
        _artikelListe.Find(artikel => artikel.Name == name);


   public void Verkaufen(string name, int anzahl) {
        var artikel = FindeArtikelIntern(name);
        if (artikel == null)
        {
            Console.WriteLine($"Artikel '{name}' nicht gefunden!");
            return;
        }
        artikel.Verkaufen(anzahl);
        Console.WriteLine($"{anzahl} {artikel.Name} für {artikel.Preis} € verkauft");
    }
    public void Entfernen(string name){
        var artikel = FindeArtikelIntern(name);
        if (artikel != null)
        {
            _artikelListe.Remove(artikel);
            Console.WriteLine($"{artikel.Name} erfolgreich entfernt");
        }
    }


    public decimal Lagerwert() {
        decimal summe = 0m;
    foreach (var artikel in _artikelListe){
         summe += artikel.Preis * artikel.Bestand;
       }
       return summe;
    }
}
