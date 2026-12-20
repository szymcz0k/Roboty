public class Robot
{
    public string Nazwa { get; }
    public int Energia { get; private set; }
    public int LiczbaAkcji { get; private set; }

    public Robot(string nazwa, int energiaPoczatkowa)
    {
        if (nazwa == null || nazwa.Trim().Length < 2)
        {
            throw new ArgumentException("Nazwa musi mieć co najmniej dwa znaki.");
        }

        if (energiaPoczatkowa < 0 || energiaPoczatkowa > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(energiaPoczatkowa),
                "Energia musi być od 0 do 100.");
        }

        Nazwa = nazwa.Trim();
        Energia = energiaPoczatkowa;
        LiczbaAkcji = 0;
    }

    public void Doladuj(int jednostki)
    {
        if (jednostki < 1 || jednostki > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(jednostki),
                "Można doładować od 1 do 100 jednostek.");
        }

        Energia = Energia + jednostki;

        // energia nie może przekroczyć 100
        if (Energia > 100)
        {
            Energia = 100;
        }
    }

    protected bool SprobujWykonacAkcje(int koszt)
    {
        if (koszt <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(koszt),
                "Koszt musi być większy od zera.");
        }

        if (Energia >= koszt)
        {
            Energia = Energia - koszt;
            LiczbaAkcji++;
            return true;
        }

        return false;
    }

    public virtual void WykonajAkcje()
    {
        if (SprobujWykonacAkcje(10))
        {
            Console.WriteLine($"{Nazwa}: wykonuję kontrolę terenu.");
        }
        else
        {
            Console.WriteLine($"{Nazwa}: brak energii na kontrolę terenu.");
        }
    }

    public virtual void WyswietlStan()
    {
        Console.WriteLine($"Robot: {Nazwa}, energia: {Energia}, akcje: {LiczbaAkcji}");
    }
}
