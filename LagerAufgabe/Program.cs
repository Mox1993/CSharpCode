using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var lager = new Lager();
lager.Anlegen("Schraube", 0.10m, 500);
lager.Anlegen("Dübel", 0.05m, 300);
lager.Anlegen("Hammer", 12.90m, 4);
lager.Anlegen("Hammer", 14.90m, 2);
lager.Anlegen("Hammer", 12.90m, 3);
lager.Verkaufen("Hammer", 2);
lager.Entfernen("Schraube");
lager.FindeArtikel("Dübel");
lager.FindeArtikel("Hammer");
Console.WriteLine($"Gesamter Lagerwert: {lager.Lagerwert()} €");


