
int tal = new Random().Next(1, 10);
int Attempts = 1;

Console.WriteLine("Hej där, vi kör ett spel, jag gissar ett nummer från 1-10 och du måste gissa den. Då gör vi");

while (true)
{
    int spelare = int.Parse(Console.ReadLine());

    if (tal == spelare)
    {
        Console.WriteLine("Du van");
        break;
    }
    else if (spelare < tal)
    {
        Console.WriteLine("Fel, talen är större");
        Attempts = Attempts + 1;
    }
    else
    {
        Console.WriteLine("Fel, talen är mindre");
        Attempts = Attempts + 1;
    }
}

Console.WriteLine("Det tog dig " + Attempts + " Försök");    