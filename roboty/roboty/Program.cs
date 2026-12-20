using System.Text.Json;

// Dzięki temu w konsoli widać polskie znaki
Console.OutputEncoding = System.Text.Encoding.UTF8;

Run run = new Run();
run.RunExample();

Console.WriteLine();
Console.WriteLine("--- Centrum sterowania ---");

string sciezka = "raporty.json";

List<Robot> zespol = new List<Robot>();
zespol.Add(new RobotPatrolowy("Patrol", 30));
zespol.Add(new RobotGasniczy("Strazak", 50, 20));
zespol.Add(new RobotPoszukiwawczy("Szukacz", 40, 100));

IMagazynRaportow magazyn = new MagazynRaportowJson(sciezka);
CentrumSterowania centrum = new CentrumSterowania(zespol, magazyn);

try
{
    List<RaportRundy> historia = magazyn.WczytajWszystkie();

    int pierwszaRunda = 1;
    int liczbaRund = 3;

    if (historia.Count == 0)
    {
        Console.WriteLine("Historia raportów jest pusta.");
    }
    else
    {
        Console.WriteLine("Historia raportów:");
        foreach (RaportRundy raport in historia)
        {
            WyswietlRaport(raport);

            // Szukamy największego numeru i dodajemy 1
            if (raport.NumerRundy >= pierwszaRunda)
            {
                pierwszaRunda = raport.NumerRundy + 1;
            }
        }

        // Przy kolejnym uruchomieniu wykonujemy jedną rundę
        liczbaRund = 1;
    }

    for (int i = 0; i < liczbaRund; i++)
    {
        int numer = pierwszaRunda + i;
        Console.WriteLine();
        Console.WriteLine($"Runda {numer}:");
        RaportRundy nowyRaport = centrum.WykonajRunde(numer);
        WyswietlRaport(nowyRaport);
    }
}
catch (JsonException)
{
    Console.WriteLine($"Plik {sciezka} zawiera niepoprawny JSON. Program kończy działanie.");
}
catch (IOException)
{
    Console.WriteLine($"Błąd odczytu lub zapisu pliku: {Path.GetFullPath(sciezka)}");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine($"Brak dostępu do pliku: {Path.GetFullPath(sciezka)}");
}

void WyswietlRaport(RaportRundy raport)
{
    Console.WriteLine($"Raport {raport.NumerRundy}: udane akcje: {raport.UdaneAkcje}, " +
        $"nieudane próby: {raport.NieudaneProby}, zużyta energia: {raport.ZuzytaEnergia}");
}
