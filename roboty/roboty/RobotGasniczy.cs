public class RobotGasniczy : Robot, IUzupelnialnyWoda
{
    public int ZapasWody { get; private set; }

    public RobotGasniczy(string nazwa, int energiaPoczatkowa, int zapasWody)
        : base(nazwa, energiaPoczatkowa)
    {
        if (zapasWody < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(zapasWody),
                "Zapas wody nie może być ujemny.");
        }

        ZapasWody = zapasWody;
    }

    public override void WykonajAkcje()
    {
        if (ZapasWody < 10)
        {
            Console.WriteLine($"{Nazwa}: brak wody do gaszenia.");
            return;
        }

        if (SprobujWykonacAkcje(20))
        {
            ZapasWody = ZapasWody - 10;
            Console.WriteLine($"{Nazwa}: gaszę pożar.");
        }
        else
        {
            Console.WriteLine($"{Nazwa}: brak energii na gaszenie.");
        }
    }

    public void UzupelnijWode(int litry)
    {
        if (litry < 1 || litry > 20)
        {
            throw new ArgumentOutOfRangeException(
                nameof(litry),
                "Można uzupełnić od 1 do 20 litrów.");
        }

        ZapasWody = ZapasWody + litry;
    }

    public override void WyswietlStan()
    {
        base.WyswietlStan();
        Console.WriteLine($"  Zapas wody: {ZapasWody} l");
    }
}
