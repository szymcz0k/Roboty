public class RobotPoszukiwawczy : Robot
{
    public int ZasiegSkanera { get; }

    public RobotPoszukiwawczy(string nazwa, int energiaPoczatkowa, int zasiegSkanera)
        : base(nazwa, energiaPoczatkowa)
    {
        if (zasiegSkanera <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(zasiegSkanera),
                "Zasięg skanera musi być większy od zera.");
        }

        ZasiegSkanera = zasiegSkanera;
    }

    public override void WykonajAkcje()
    {
        if (SprobujWykonacAkcje(15))
        {
            Console.WriteLine($"{Nazwa}: skanuję teren w zasięgu {ZasiegSkanera} m.");
        }
        else
        {
            Console.WriteLine($"{Nazwa}: brak energii na skanowanie.");
        }
    }

    public override void WyswietlStan()
    {
        base.WyswietlStan();
        Console.WriteLine($"  Zasięg skanera: {ZasiegSkanera} m");
    }
}
