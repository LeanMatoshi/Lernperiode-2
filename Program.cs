using TextAdventure;

// --- Name abfragen und begrüssen ---
Console.Write("Wie heisst du? ");
string? name = Console.ReadLine()?.Trim();
if (string.IsNullOrEmpty(name))
{
    name = "Unbekannter";
}
Console.WriteLine($"Hallo, {name}");

// --- Räume anlegen und verbinden ---
var keller = new Raum("Keller", "Es ist kalt und feucht. Irgendwo tropft es.") { IstDunkel = true };
var halle = new Raum("Eingangshalle", "Eine grosse Halle mit knarrendem Holzboden.");
var turm = new Raum("Turmzimmer", "Ein enger Raum mit Aussicht auf nichts Besonderes.");
var bibliothek = new Raum("Bibliothek", "Deckenhohe Regale voller Bücher, die garantiert niemand liest.");
var garten = new Raum("Garten", "Ein verwilderter Garten. In der Mitte steht ein Brunnen, der seit Jahren trocken ist.");

keller.Nord = halle;
halle.Sued = keller;
halle.Nord = turm;
turm.Sued = halle;
halle.West = bibliothek;
bibliothek.Ost = halle;
halle.Ost = garten;
garten.West = halle;

// --- Gegenstände verteilen ---
halle.Items.Add(new Gegenstand("Fackel", "Eine brennende Holzfackel. Praktisch gegen dunkle Keller."));
keller.Items.Add(new Gegenstand("Schlüssel", "Ein schwerer, rostiger Schlüssel. Passt bestimmt zu einer Tür weiter oben."));
bibliothek.Items.Add(new Gegenstand("Buch", "Ein verstaubtes Buch. Auf der letzten Seite steht: 'Wer unten etwas sucht, braucht Licht.'"));
turm.Items.Add(new Gegenstand("Krone", "Eine goldene Krone. Ziemlich schwer für etwas, das so wenig bringt."));
garten.Items.Add(new Gegenstand("Schwert", "Ein altes, aber scharfes Schwert. Wer hat das im Garten vergessen?"));
garten.Items.Add(new Gegenstand("Apfel", "Ein erstaunlich frischer Apfel. Gibt dir 25 Leben zurück.", 25));

// --- Verschlossene Tür: Turm geht nur mit Schlüssel ---
turm.BenoetigtesItem = "Schlüssel";

// --- Wächter im Turm: 3 Leben, schlägt mit 15 Schaden zurück ---
turm.Gegner = new Gegner("Wächter", 3, 15);

var inventar = new List<Gegenstand>();
var spieler = new Spieler();
Raum aktuellerRaum = halle;
int zuege = 0;
bool gewonnen = false;

Console.WriteLine();
Console.WriteLine("Ziel: Hol die Krone aus dem Turmzimmer und bring sie zurück in die Eingangshalle.");
Console.WriteLine("Tipp: Mit 'hilfe' siehst du alle Befehle.");
aktuellerRaum.Ausgeben(KannSehen(aktuellerRaum, inventar));

// --- Hauptschleife: endet bei "beenden", Sieg oder Tod ---
bool laeuft = true;
while (laeuft)
{
    Console.Write("> ");
    string eingabe = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

    // Kurzbefehle für die Richtungen
    eingabe = eingabe switch
    {
        "n" => "gehe nord",
        "s" => "gehe süd",
        "w" => "gehe west",
        "o" => "gehe ost",
        _ => eingabe
    };

    // Zugzähler: alles ausser leeren Eingaben, "hilfe" und "status" zählt
    if (eingabe != "" && eingabe != "hilfe" && eingabe != "status")
    {
        zuege++;
    }

    if (eingabe.StartsWith("nimm "))
    {
        Nimm(aktuellerRaum, inventar, eingabe.Substring(5).Trim());
    }
    else if (eingabe.StartsWith("untersuche "))
    {
        Untersuche(aktuellerRaum, inventar, eingabe.Substring(11).Trim());
    }
    else if (eingabe.StartsWith("iss "))
    {
        Iss(inventar, spieler, eingabe.Substring(4).Trim());
    }
    else if (eingabe.Length > 8 && eingabe.StartsWith("lege ") && eingabe.EndsWith(" ab"))
    {
        Ablegen(aktuellerRaum, inventar, eingabe.Substring(5, eingabe.Length - 8).Trim());
    }
    else
    {
        switch (eingabe)
        {
            case "beenden":
                laeuft = false;
                break;

            case "gehe nord":
                aktuellerRaum = Gehe(aktuellerRaum, aktuellerRaum.Nord, inventar, spieler);
                break;

            case "gehe süd":
            case "gehe sued":
                aktuellerRaum = Gehe(aktuellerRaum, aktuellerRaum.Sued, inventar, spieler);
                break;

            case "gehe west":
                aktuellerRaum = Gehe(aktuellerRaum, aktuellerRaum.West, inventar, spieler);
                break;

            case "gehe ost":
                aktuellerRaum = Gehe(aktuellerRaum, aktuellerRaum.Ost, inventar, spieler);
                break;

            case "kämpfe":
            case "kaempfe":
                Kaempfe(aktuellerRaum, inventar, spieler);
                break;

            case "umschauen":
                aktuellerRaum.Ausgeben(KannSehen(aktuellerRaum, inventar));
                break;

            case "inventar":
                if (inventar.Count == 0)
                    Console.WriteLine("Du trägst nichts bei dir.");
                else
                    Console.WriteLine($"Du trägst: {string.Join(", ", inventar)}");
                break;

            case "status":
                Console.WriteLine($"Leben: {spieler.Leben}/{Spieler.MaxLeben} | Züge: {zuege}");
                break;

            case "hilfe":
                ZeigeHilfe();
                break;

            case "":
                break;

            default:
                Console.WriteLine("Unbekannter Befehl. Tipp: 'hilfe'");
                break;
        }
    }

    // Niederlage: keine Leben mehr
    if (spieler.IstTot)
    {
        laeuft = false;
    }
    // Siegbedingung: Krone in der Eingangshalle
    else if (laeuft && aktuellerRaum == halle && HatItem(inventar, "Krone"))
    {
        gewonnen = true;
        laeuft = false;
    }
}

Console.WriteLine();
if (spieler.IstTot)
{
    Console.WriteLine($"Du hast keine Leben mehr. Game Over, {name}.");
}
else if (gewonnen)
{
    Console.WriteLine($"Du hast die Krone zurückgebracht. Gewonnen, {name}!");
    Console.WriteLine($"Rang: {BerechneRang(zuege)}");
}
else
{
    Console.WriteLine($"Tschüss, {name}!");
}
Console.WriteLine($"Züge: {zuege} | Leben: {spieler.Leben}/{Spieler.MaxLeben}");

// ---------------------------------------------------------------

static string BerechneRang(int zuege)
{
    if (zuege <= 15) return "Meisterdieb";
    if (zuege <= 30) return "Abenteurer";
    return "Spaziergänger";
}

static bool HatItem(List<Gegenstand> liste, string itemName)
{
    return liste.Any(i => i.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));
}

static Gegenstand? FindeItem(List<Gegenstand> liste, string itemName)
{
    return liste.FirstOrDefault(i => i.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));
}

// Dunkle Räume sieht man nur mit Fackel im Inventar.
static bool KannSehen(Raum raum, List<Gegenstand> inventar)
{
    return !raum.IstDunkel || HatItem(inventar, "Fackel");
}

// Wechselt in den Zielraum, falls es einen gibt und die Tür nicht verschlossen ist.
static Raum Gehe(Raum aktuell, Raum? ziel, List<Gegenstand> inventar, Spieler spieler)
{
    if (ziel == null)
    {
        Console.WriteLine("Da geht es nicht weiter.");
        return aktuell;
    }

    if (ziel.BenoetigtesItem != null)
    {
        if (!HatItem(inventar, ziel.BenoetigtesItem))
        {
            Console.WriteLine($"Die Tür ist verschlossen. Dir fehlt: {ziel.BenoetigtesItem}");
            return aktuell;
        }

        Console.WriteLine($"Du schliesst die Tür mit dem {ziel.BenoetigtesItem} auf.");
        ziel.BenoetigtesItem = null;
    }

    bool hell = KannSehen(ziel, inventar);
    ziel.Ausgeben(hell);

    // Ohne Licht stolperst du im dunklen Raum herum
    if (!hell)
    {
        spieler.Schaden(10);
        Console.WriteLine($"Du stolperst in der Dunkelheit: -10 Leben. Du hast noch {spieler.Leben}.");
    }

    return ziel;
}

// Nimmt ein Item aus dem Raum ins Inventar.
static void Nimm(Raum raum, List<Gegenstand> inventar, string itemName)
{
    if (!KannSehen(raum, inventar))
    {
        Console.WriteLine("Es ist viel zu dunkel, um etwas zu finden.");
        return;
    }

    if (raum.Gegner != null)
    {
        Console.WriteLine($"{raum.Gegner.Name} versperrt dir den Weg. Besiege ihn zuerst (Befehl: kämpfe).");
        return;
    }

    Gegenstand? gefunden = FindeItem(raum.Items, itemName);
    if (gefunden == null)
    {
        Console.WriteLine($"Hier gibt es kein '{itemName}'.");
        return;
    }

    raum.Items.Remove(gefunden);
    inventar.Add(gefunden);
    Console.WriteLine($"Du nimmst: {gefunden.Name}");
}

// Legt ein Item aus dem Inventar im aktuellen Raum ab.
static void Ablegen(Raum raum, List<Gegenstand> inventar, string itemName)
{
    Gegenstand? gefunden = FindeItem(inventar, itemName);
    if (gefunden == null)
    {
        Console.WriteLine($"Du hast kein '{itemName}'.");
        return;
    }

    inventar.Remove(gefunden);
    raum.Items.Add(gefunden);
    Console.WriteLine($"Du legst ab: {gefunden.Name}");
}

// Zeigt die Beschreibung eines Items (im Inventar oder im Raum).
static void Untersuche(Raum raum, List<Gegenstand> inventar, string itemName)
{
    Gegenstand? gefunden = FindeItem(inventar, itemName);

    if (gefunden == null && KannSehen(raum, inventar))
    {
        gefunden = FindeItem(raum.Items, itemName);
    }

    if (gefunden == null)
    {
        Console.WriteLine($"Du findest kein '{itemName}', das du untersuchen könntest.");
        return;
    }

    Console.WriteLine(gefunden.Beschreibung);
}

// Isst ein essbares Item aus dem Inventar und heilt dich.
static void Iss(List<Gegenstand> inventar, Spieler spieler, string itemName)
{
    Gegenstand? gefunden = FindeItem(inventar, itemName);
    if (gefunden == null)
    {
        Console.WriteLine($"Du hast kein '{itemName}'.");
        return;
    }

    if (gefunden.Heilung <= 0)
    {
        Console.WriteLine($"{gefunden.Name} ist nicht essbar. Netter Versuch.");
        return;
    }

    if (spieler.Leben >= Spieler.MaxLeben)
    {
        Console.WriteLine("Du bist schon bei voller Gesundheit. Heb dir das lieber auf.");
        return;
    }

    int vorher = spieler.Leben;
    inventar.Remove(gefunden);
    spieler.Heilen(gefunden.Heilung);
    Console.WriteLine($"Du isst: {gefunden.Name} (+{spieler.Leben - vorher} Leben). Jetzt: {spieler.Leben}/{Spieler.MaxLeben}.");
}

// Eine Kampfrunde gegen den Gegner im Raum. Mit Schwert 3 Schaden, mit Fäusten 1.
static void Kaempfe(Raum raum, List<Gegenstand> inventar, Spieler spieler)
{
    Gegner? gegner = raum.Gegner;
    if (gegner == null)
    {
        Console.WriteLine("Hier gibt es niemanden zum Kämpfen.");
        return;
    }

    bool hatSchwert = HatItem(inventar, "Schwert");
    int schaden = hatSchwert ? 3 : 1;
    gegner.Leben -= schaden;

    if (hatSchwert)
        Console.WriteLine($"Du schlägst mit dem Schwert zu ({schaden} Schaden).");
    else
        Console.WriteLine($"Du schlägst mit blossen Fäusten zu ({schaden} Schaden).");

    if (gegner.Leben <= 0)
    {
        Console.WriteLine($"{gegner.Name} sackt zusammen. Der Weg ist frei!");
        raum.Gegner = null;
        return;
    }

    spieler.Schaden(gegner.Schaden);
    Console.WriteLine($"{gegner.Name} schlägt zurück: -{gegner.Schaden} Leben. Du hast noch {spieler.Leben}.");
}

static void ZeigeHilfe()
{
    Console.WriteLine("Befehle:");
    Console.WriteLine("  gehe nord/süd/west/ost - Raum wechseln (Kurz: n, s, w, o)");
    Console.WriteLine("  umschauen              - Raum nochmal anzeigen");
    Console.WriteLine("  nimm [item]            - Gegenstand aufheben");
    Console.WriteLine("  lege [item] ab         - Gegenstand ablegen");
    Console.WriteLine("  untersuche [item]      - Gegenstand genauer ansehen");
    Console.WriteLine("  iss [item]             - etwas Essbares essen (heilt)");
    Console.WriteLine("  kämpfe                 - gegen einen Gegner im Raum kämpfen");
    Console.WriteLine("  inventar               - zeigt, was du trägst");
    Console.WriteLine("  status                 - zeigt Leben und Züge");
    Console.WriteLine("  hilfe                  - diese Liste");
    Console.WriteLine("  beenden                - Spiel beenden");
}
