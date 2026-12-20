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

    public virtual void WyswietlStan()
    {
        Console.WriteLine($"Robot: {Nazwa}, energia: {Energia}, akcje: {LiczbaAkcji}");
    }
}
