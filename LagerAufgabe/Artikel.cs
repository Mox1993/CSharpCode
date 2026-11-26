public class Artikel
{
    public string Name { get; private set; }
    public decimal Preis { get; private set; }
    public int Bestand { get; private set; } 
  public Artikel(string name, decimal preis, int startBestand){
        if (preis < 0) 
            throw new ArgumentException("Preis darf nicht negativ sein.");
        if (startBestand < 0) 
            throw new ArgumentException("Bestand darf nicht negativ sein.");
        Name = name;
        Preis = preis;
        Bestand = startBestand;
    }
 public void Verkaufen(int anzahl){
  if (anzahl <= 0)
     throw new ArgumentException("Anzahl muss größer als 0 sein.");
  if (anzahl > Bestand)
     throw new InvalidOperationException($"Nicht genug '{Name}' auf Lager (Aktuell: {Bestand}).");
     Bestand -= anzahl;
    }
    public void Anlegen(int anzahl){
        if (anzahl <= 0)
            throw new ArgumentException("Anzahl muss größer als 0 sein.");
        Bestand += anzahl;}
}
