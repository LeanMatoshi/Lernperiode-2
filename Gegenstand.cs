namespace TextAdventure;

public class Gegenstand
{
    public string Name { get; }
    public string Beschreibung { get; }

    // Wie viele Leben man beim Essen zurückbekommt (0 = nicht essbar)
    public int Heilung { get; }

    public Gegenstand(string name, string beschreibung, int heilung = 0)
    {
        Name = name;
        Beschreibung = beschreibung;
        Heilung = heilung;
    }

    public override string ToString() => Name;
}
