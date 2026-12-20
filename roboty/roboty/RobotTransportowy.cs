public class RobotTransportowy : Robot
{
    public int Ladownosc { get; }

    public RobotTransportowy(string nazwa, int energiaPoczatkowa, int ladownosc)
        : base(nazwa, energiaPoczatkowa)
    {
        if (ladownosc <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ladownosc),
                "Ładowność musi być większa od zera.");
        }

        Ladownosc = ladownosc;
    }

    public override void WykonajAkcje()
    {
        if (SprobujWykonacAkcje(25))
        {
            Console.WriteLine($"{Nazwa}: przewożę ładunek {Ladownosc} kg.");
        }
        else
        {
            Console.WriteLine($"{Nazwa}: brak energii na transport.");
        }
    }

    public override void WyswietlStan()
    {
        base.WyswietlStan();
        Console.WriteLine($"  Ładowność: {Ladownosc} kg");
    }
}
