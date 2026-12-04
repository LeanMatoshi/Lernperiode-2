using TextAdventure;


Console.Write("Wie heisst du? ");
string? name = Console.ReadLine()?.Trim();
if (string.IsNullOrEmpty(name))
{
    name = "Unbekannter";
}
Console.WriteLine($"Hallo, {name}");


var halle = new Raum("Eingangshalle", "Eine grosse Halle mit knarrendem Holzboden.");
var keller = new Raum("Keller", "Es ist kalt und feucht. Irgendwo tropft es.");
var turm = new Raum("Turmzimmer", "Ein enger Raum. In der Ecke glänzt etwas.");
var kueche = new Raum("Küche", "Alte Töpfe, ein kalter Herd und ein Geruch, über den man nicht nachdenken will.");
var gang = new Raum("Dunkler Gang", "Im Licht der Fackel siehst du nasse Steinwände.");


halle.Nord = turm;
turm.Sued = halle;

halle.Sued = keller;
keller.Nord = halle;

halle.West = kueche;
kueche.Ost = halle;

keller.Sued = gang;
gang.Nord = keller;


kueche.Items.Add("Fackel");
gang.Items.Add("Schlüssel");
turm.Items.Add("Schatz");


turm.BenoetigtesItem = "Schlüssel";
turm.GesperrtText = "Die Tür zum Turm ist verschlossen. Du brauchst einen Schlüssel.";
turm.OeffnenText = "Du schliesst die Turmtür mit dem Schlüssel auf.";

gang.BenoetigtesItem = "Fackel";
gang.GesperrtText = "Es ist stockdunkel. Ohne Licht gehst du da nicht rein.";
gang.OeffnenText = "Du zündest die Fackel an und gehst in den dunklen Gang.";

var inventar = new List<string>();
Raum aktuellerRaum = halle;
int zuege = 0;
bool gewonnen = false;

Console.WriteLine("Tipp: Mit 'hilfe' siehst du alle Befehle.");
aktuellerRaum.Ausgeben();

bool laeuft = true;
while (laeuft)
{
    Console.Write("> ");
    string eingabe = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

   
    if (eingabe.StartsWith("gehe "))
    {
        string richtung = eingabe.Substring(5).Trim();
        Raum? ziel;

        switch (richtung)
        {
            case "nord":
                ziel = aktuellerRaum.Nord;
                break;
            case "süd":
            case "sued":
                ziel = aktuellerRaum.Sued;
                break;
            case "ost":
                ziel = aktuellerRaum.Ost;
                break;
            case "west":
                ziel = aktuellerRaum.West;
                break;
            default:
                Console.WriteLine("Welche Richtung? nord, süd, ost oder west.");
                continue;
        }

        Raum neuerRaum = Gehe(aktuellerRaum, ziel, inventar);
        if (neuerRaum != aktuellerRaum)
        {
            zuege++;
        }
        aktuellerRaum = neuerRaum;
        continue;
    }

   
    if (eingabe.StartsWith("nimm "))
    {
        string? genommen = Nimm(aktuellerRaum, inventar, eingabe.Substring(5).Trim());

        if (genommen == "Schatz")
        {
            Console.WriteLine();
            Console.WriteLine("*** Du hast den Schatz gefunden. GEWONNEN! ***");
            gewonnen = true;
            laeuft = false;
        }
        continue;
    }

    
    switch (eingabe)
    {
        case "beenden":
            laeuft = false;
            break;

        case "umschauen":
            aktuellerRaum.Ausgeben();
            break;

        case "inventar":
            if (inventar.Count == 0)
                Console.WriteLine("Du trägst nichts bei dir.");
            else
                Console.WriteLine($"Du trägst: {string.Join(", ", inventar)}");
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


if (gewonnen)
{
    Console.WriteLine($"Gut gemacht, {name}! Du hast {zuege} Züge gebraucht.");
}
else
{
    Console.WriteLine($"Tschüss, {name}! Du bist {zuege} Züge weit gekommen.");
}


static Raum Gehe(Raum aktuell, Raum? ziel, List<string> inventar)
{
    if (ziel == null)
    {
        Console.WriteLine("Da geht es nicht weiter.");
        return aktuell;
    }

    if (ziel.BenoetigtesItem != null)
    {
        bool hatItem = inventar.Any(i => i.Equals(ziel.BenoetigtesItem, StringComparison.OrdinalIgnoreCase));
        if (!hatItem)
        {
            Console.WriteLine(ziel.GesperrtText ?? $"Gesperrt. Dir fehlt: {ziel.BenoetigtesItem}");
            return aktuell;
        }

        Console.WriteLine(ziel.OeffnenText ?? $"Du benutzt: {ziel.BenoetigtesItem}");
        ziel.BenoetigtesItem = null;
    }

    ziel.Ausgeben();
    return ziel;
}

static string? Nimm(Raum raum, List<string> inventar, string itemName)
{
    string? gefunden = raum.Items.FirstOrDefault(i => i.Equals(itemName, StringComparison.OrdinalIgnoreCase));

    if (gefunden == null)
    {
        Console.WriteLine($"Hier gibt es kein '{itemName}'.");
        return null;
    }

    raum.Items.Remove(gefunden);
    inventar.Add(gefunden);
    Console.WriteLine($"Du nimmst: {gefunden}");
    return gefunden;
}

static void ZeigeHilfe()
{
    Console.WriteLine("Befehle:");
    Console.WriteLine("  gehe nord/süd/ost/west - Raum wechseln");
    Console.WriteLine("  umschauen              - Raum nochmal anzeigen");
    Console.WriteLine("  nimm [item]            - Gegenstand aufheben");
    Console.WriteLine("  inventar               - zeigt, was du trägst");
    Console.WriteLine("  hilfe                  - diese Liste");
    Console.WriteLine("  beenden                - Spiel beenden");
}

