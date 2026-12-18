namespace TextAdventure;

public class Raum
{
    public string Name { get; }
    public string Beschreibung { get; }

    // Verbindungen zu anderen Räumen (null = dort geht's nicht weiter)
    public Raum? Nord { get; set; }
    public Raum? Sued { get; set; }
    public Raum? West { get; set; }
    public Raum? Ost { get; set; }

    // Gegenstände, die im Raum liegen
    public List<Gegenstand> Items { get; } = new();

    // Wenn gesetzt: Man braucht dieses Item, um den Raum zu betreten (verschlossene Tür)
    public string? BenoetigtesItem { get; set; }

    // Dunkle Räume sieht man nur mit einer Fackel
    public bool IstDunkel { get; set; }

    // Ein Gegner, der im Raum steht (null = niemand da)
    public Gegner? Gegner { get; set; }

    public Raum(string name, string beschreibung)
    {
        Name = name;
        Beschreibung = beschreibung;
    }

    public void Ausgeben(bool hell = true)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {Name} ===");

        if (hell)
        {
            Console.WriteLine(Beschreibung);

            if (Gegner != null)
            {
                Console.WriteLine($"Hier steht: {Gegner.Name} (Leben: {Gegner.Leben})");
            }

            if (Items.Count > 0)
            {
                Console.WriteLine($"Hier liegt: {string.Join(", ", Items)}");
            }
        }
        else
        {
            Console.WriteLine("Es ist stockdunkel. Du siehst absolut nichts.");
        }

        Console.WriteLine($"Ausgänge: {AusgaengeAlsText()}");
        Console.WriteLine();
    }

    private string AusgaengeAlsText()
    {
        var ausgaenge = new List<string>();
        if (Nord != null) ausgaenge.Add("Nord");
        if (Sued != null) ausgaenge.Add("Süd");
        if (West != null) ausgaenge.Add("West");
        if (Ost != null) ausgaenge.Add("Ost");

        return ausgaenge.Count > 0 ? string.Join(", ", ausgaenge) : "keine";
    }
}
