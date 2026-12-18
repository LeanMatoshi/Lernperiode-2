namespace TextAdventure;

public class Gegner
{
    public string Name { get; }
    public int Leben { get; set; }
    public int Schaden { get; }

    public Gegner(string name, int leben, int schaden)
    {
        Name = name;
        Leben = leben;
        Schaden = schaden;
    }
}
