using System.Text.Json;

public class Run
{
    private const string PlikTestowy = "raporty_test.json";

    public void RunExample()
    {
        SprawdzWalidacje();
        SprawdzPrzypadkiBrzegowe();
        UruchomSymulacje();
        SprawdzRaporty();
        SprawdzHistorie();
    }

    private void Sprawdz(string opis, bool warunek)
    {
        if (warunek)
        {
            Console.WriteLine($"OK: {opis}");
        }
        else
        {
            Console.WriteLine($"BŁĄD: {opis}");
        }
    }

    private void SprawdzWalidacje()
    {
        Console.WriteLine("--- Walidacja ---");

        bool wyjatek;

        wyjatek = false;
        try
        {
            new RobotPatrolowy(null!, 50);
        }
        catch (ArgumentException)
        {
            wyjatek = true;
        }
        Sprawdz("nazwa null jest odrzucana", wyjatek);

        wyjatek = false;
        try
        {
            new RobotPatrolowy("  A  ", 50);
        }
        catch (ArgumentException)
        {
            wyjatek = true;
        }
        Sprawdz("nazwa z jednym znakiem jest odrzucana", wyjatek);

        wyjatek = false;
        try
        {
            new RobotPatrolowy("Test", -1);
        }
        catch (ArgumentOutOfRangeException)
        {
            wyjatek = true;
        }
        Sprawdz("energia początkowa -1 jest odrzucana", wyjatek);

        wyjatek = false;
        try
        {
            new RobotPatrolowy("Test", 101);
        }
        catch (ArgumentOutOfRangeException)
        {
            wyjatek = true;
        }
        Sprawdz("energia początkowa 101 jest odrzucana", wyjatek);

        Robot robot = new RobotPatrolowy("  Test  ", 50);
        Sprawdz("spacje z nazwy są usuwane", robot.Nazwa == "Test");
        Sprawdz("energia początkowa 0 jest poprawna", new RobotPatrolowy("Test", 0).Energia == 0);
        Sprawdz("energia początkowa 100 jest poprawna", new RobotPatrolowy("Test", 100).Energia == 100);

        wyjatek = false;
        try
        {
            robot.Doladuj(0);
        }
        catch (ArgumentOutOfRangeException)
        {
            wyjatek = true;
        }
        Sprawdz("doładowanie o 0 jest odrzucane", wyjatek);

        wyjatek = false;
        try
        {
            robot.Doladuj(101);
        }
        catch (ArgumentOutOfRangeException)
        {
            wyjatek = true;
        }
        Sprawdz("doładowanie o 101 jest odrzucane", wyjatek);
        Sprawdz("błędne doładowanie nie zmienia energii", robot.Energia == 50);

        wyjatek = false;
        try
        {
            new RobotGasniczy("Test", 50, -1);
        }
        catch (ArgumentOutOfRangeException)
        {
            wyjatek = true;
        }
        Sprawdz("ujemny zapas wody jest odrzucany", wyjatek);

        wyjatek = false;
        try
        {
            new RobotPoszukiwawczy("Test", 50, 0);
        }
        catch (ArgumentOutOfRangeException)
        {
            wyjatek = true;
        }
        Sprawdz("zasięg skanera 0 jest odrzucany", wyjatek);

        wyjatek = false;
        try
        {
            new RobotTransportowy("Test", 50, 0);
        }
        catch (ArgumentOutOfRangeException)
        {
            wyjatek = true;
        }
        Sprawdz("ładowność 0 jest odrzucana", wyjatek);

        wyjatek = false;
        try
        {
            new ZbiornikWody(-1);
        }
        catch (ArgumentOutOfRangeException)
        {
            wyjatek = true;
        }
        Sprawdz("ujemny zapas wody w zbiorniku jest odrzucany", wyjatek);

        Console.WriteLine();
    }

    private void SprawdzPrzypadkiBrzegowe()
    {
        Console.WriteLine("--- Przypadki brzegowe ---");

        // Doładowanie jednego robota nie zmienia drugiego
        Robot pierwszy = new RobotPatrolowy("Pierwszy", 50);
        Robot drugi = new RobotPatrolowy("Drugi", 50);
        pierwszy.Doladuj(20);
        pierwszy.WyswietlStan();
        drugi.WyswietlStan();
        Sprawdz("doładowany robot ma 70 energii", pierwszy.Energia == 70);
        Sprawdz("energia drugiego robota się nie zmieniła", drugi.Energia == 50);

        // Robot ma energię tylko na jedną akcję
        Robot slaby = new RobotPatrolowy("Slaby", 10);
        slaby.WykonajAkcje();
        Sprawdz("robot z energią 10 wykonał akcję", slaby.Energia == 0 && slaby.LiczbaAkcji == 1);
        slaby.WykonajAkcje();
        Sprawdz("druga próba nie zmieniła energii", slaby.Energia == 0);
        Sprawdz("druga próba nie zwiększyła licznika akcji", slaby.LiczbaAkcji == 1);

        // Błąd kompilacji - metoda jest protected:
        // slaby.SprobujWykonacAkcje(10);

        // Udana akcja gaśnicza zużywa energię i wodę
        RobotGasniczy gasniczy = new RobotGasniczy("Gasniczy", 50, 20);
        gasniczy.WykonajAkcje();
        gasniczy.WyswietlStan();
        Sprawdz("gaszenie zużyło 20 energii", gasniczy.Energia == 30);
        Sprawdz("gaszenie zużyło 10 litrów wody", gasniczy.ZapasWody == 10);
        Sprawdz("gaszenie zwiększyło licznik akcji", gasniczy.LiczbaAkcji == 1);

        // Skanowanie kosztuje 15 energii
        RobotPoszukiwawczy poszukiwawczy = new RobotPoszukiwawczy("Poszukiwawczy", 20, 100);
        poszukiwawczy.WykonajAkcje();
        poszukiwawczy.WyswietlStan();
        Sprawdz("skanowanie zużyło 15 energii", poszukiwawczy.Energia == 5 && poszukiwawczy.LiczbaAkcji == 1);
        poszukiwawczy.WykonajAkcje();
        Sprawdz("bez energii skanowanie nie zmienia stanu", poszukiwawczy.Energia == 5 && poszukiwawczy.LiczbaAkcji == 1);

        // Jest woda, ale za mało energii
        RobotGasniczy bezEnergii = new RobotGasniczy("BezEnergii", 19, 20);
        bezEnergii.WykonajAkcje();
        Sprawdz("brak energii: robot nie zużył wody", bezEnergii.ZapasWody == 20);
        Sprawdz("brak energii: energia i licznik bez zmian", bezEnergii.Energia == 19 && bezEnergii.LiczbaAkcji == 0);

        // Jest energia, ale za mało wody
        RobotGasniczy bezWody = new RobotGasniczy("BezWody", 50, 9);
        bezWody.WykonajAkcje();
        Sprawdz("brak wody: robot nie zużył energii", bezWody.Energia == 50);
        Sprawdz("brak wody: woda i licznik bez zmian", bezWody.ZapasWody == 9 && bezWody.LiczbaAkcji == 0);

        // Energii i wody jest dokładnie tyle, ile kosztuje akcja
        RobotGasniczy dokladny = new RobotGasniczy("Dokladny", 20, 10);
        dokladny.WykonajAkcje();
        Sprawdz("robot z dokładnie 20 energii i 10 l wody wykonał akcję",
            dokladny.Energia == 0 && dokladny.ZapasWody == 0 && dokladny.LiczbaAkcji == 1);

        RobotPoszukiwawczy dokladnySkaner = new RobotPoszukiwawczy("DokladnySkaner", 15, 50);
        dokladnySkaner.WykonajAkcje();
        Sprawdz("robot z dokładnie 15 energii wykonał skanowanie",
            dokladnySkaner.Energia == 0 && dokladnySkaner.LiczbaAkcji == 1);

        // Transport kosztuje 25 energii
        RobotTransportowy transportowy = new RobotTransportowy("Transportowy", 25, 200);
        transportowy.WykonajAkcje();
        Sprawdz("transport zużył 25 energii", transportowy.Energia == 0 && transportowy.LiczbaAkcji == 1);

        // Energia nie przekracza 100
        Robot pelny = new RobotPatrolowy("Pelny", 90);
        pelny.Doladuj(20);
        Sprawdz("doładowanie 90 + 20 daje 100", pelny.Energia == 100);

        // Błąd kompilacji - klasa Robot jest abstrakcyjna:
        // Robot zwykly = new Robot("Zwykly", 50);

        // Błąd kompilacji - energię może zmienić tylko klasa Robot:
        // pelny.Energia = 50;
    }

    private void UruchomSymulacje()
    {
        Console.WriteLine();
        Console.WriteLine("--- Symulacja ---");

        Robot patrol = new RobotPatrolowy("Patrol", 30);
        RobotGasniczy strazak = new RobotGasniczy("Strazak", 50, 20);
        RobotPoszukiwawczy szukacz = new RobotPoszukiwawczy("Szukacz", 40, 100);

        List<Robot> zespol = new List<Robot>();
        zespol.Add(patrol);
        zespol.Add(strazak);
        zespol.Add(szukacz);

        // Raporty z symulacji trafiają do osobnego pliku testowego
        File.Delete(PlikTestowy);
        IMagazynRaportow magazyn = new MagazynRaportowJson(PlikTestowy);
        CentrumSterowania centrum = new CentrumSterowania(zespol, magazyn);

        Console.WriteLine("Stan początkowy:");
        WyswietlZespol(zespol);

        Console.WriteLine();
        Console.WriteLine("Runda 1:");
        RaportRundy raport1 = centrum.WykonajRunde(1);
        WyswietlZespol(zespol);
        Sprawdz("raport rundy 1: udane 3, nieudane 0, energia 45", CzyRaportZgodny(raport1, 1, 3, 0, 45));
        Sprawdz("runda 1: Patrol ma energię 20 i 1 akcję", patrol.Energia == 20 && patrol.LiczbaAkcji == 1);
        Sprawdz("runda 1: Strazak ma energię 30, wodę 10 i 1 akcję",
            strazak.Energia == 30 && strazak.ZapasWody == 10 && strazak.LiczbaAkcji == 1);
        Sprawdz("runda 1: Szukacz ma energię 25 i 1 akcję", szukacz.Energia == 25 && szukacz.LiczbaAkcji == 1);

        Console.WriteLine();
        Console.WriteLine("Runda 2:");
        RaportRundy raport2 = centrum.WykonajRunde(2);
        WyswietlZespol(zespol);
        Sprawdz("raport rundy 2: udane 3, nieudane 0, energia 45", CzyRaportZgodny(raport2, 2, 3, 0, 45));
        Sprawdz("runda 2: Patrol ma energię 10 i 2 akcje", patrol.Energia == 10 && patrol.LiczbaAkcji == 2);
        Sprawdz("runda 2: Strazak ma energię 10, wodę 0 i 2 akcje",
            strazak.Energia == 10 && strazak.ZapasWody == 0 && strazak.LiczbaAkcji == 2);
        Sprawdz("runda 2: Szukacz ma energię 10 i 2 akcje", szukacz.Energia == 10 && szukacz.LiczbaAkcji == 2);

        Console.WriteLine();
        Console.WriteLine("Runda 3:");
        RaportRundy raport3 = centrum.WykonajRunde(3);
        WyswietlZespol(zespol);
        Sprawdz("raport rundy 3: udane 1, nieudane 2, energia 10", CzyRaportZgodny(raport3, 3, 1, 2, 10));
        Sprawdz("runda 3: Patrol ma energię 0 i 3 akcje", patrol.Energia == 0 && patrol.LiczbaAkcji == 3);
        Sprawdz("runda 3: Strazak bez zmian (brak wody)",
            strazak.Energia == 10 && strazak.ZapasWody == 0 && strazak.LiczbaAkcji == 2);
        Sprawdz("runda 3: Szukacz bez zmian (brak energii)", szukacz.Energia == 10 && szukacz.LiczbaAkcji == 2);

        // Nowy robot dołącza po trzeciej rundzie
        Robot rezerwa = new RobotPatrolowy("Rezerwa", 10);
        zespol.Add(rezerwa);

        Console.WriteLine();
        Console.WriteLine("Runda 4:");
        RaportRundy raport4 = centrum.WykonajRunde(4);
        WyswietlZespol(zespol);
        Sprawdz("raport rundy 4: udane 1, nieudane 3, energia 10", CzyRaportZgodny(raport4, 4, 1, 3, 10));
        Sprawdz("runda 4: Rezerwa ma energię 0 i 1 akcję", rezerwa.Energia == 0 && rezerwa.LiczbaAkcji == 1);
        Sprawdz("centrum zapisało 4 raporty w magazynie", magazyn.WczytajWszystkie().Count == 4);
        File.Delete(PlikTestowy);

        // Stacja serwisowa uzupełnia wodę
        ZbiornikWody zbiornik = new ZbiornikWody(20);

        List<IUzupelnialnyWoda> stacja = new List<IUzupelnialnyWoda>();
        stacja.Add(strazak);
        stacja.Add(zbiornik);

        Console.WriteLine();
        Console.WriteLine("Stacja serwisowa uzupełnia po 5 l wody:");
        foreach (IUzupelnialnyWoda element in stacja)
        {
            element.UzupelnijWode(5);
        }

        Console.WriteLine($"Strazak: {strazak.ZapasWody} l");
        Console.WriteLine($"Zbiornik: {zbiornik.ZapasWody} l");
        Sprawdz("Strazak ma 5 l wody", strazak.ZapasWody == 5);
        Sprawdz("zbiornik ma 25 l wody", zbiornik.ZapasWody == 25);

        // Błędna liczba litrów nie zmienia zapasu
        bool wyjatek;

        wyjatek = false;
        try
        {
            strazak.UzupelnijWode(0);
        }
        catch (ArgumentOutOfRangeException)
        {
            wyjatek = true;
        }
        Sprawdz("Strazak: uzupełnienie o 0 l jest odrzucane", wyjatek);
        Sprawdz("Strazak: zapas po próbie 0 l bez zmian", strazak.ZapasWody == 5);

        wyjatek = false;
        try
        {
            strazak.UzupelnijWode(21);
        }
        catch (ArgumentOutOfRangeException)
        {
            wyjatek = true;
        }
        Sprawdz("Strazak: uzupełnienie o 21 l jest odrzucane", wyjatek);
        Sprawdz("Strazak: zapas po próbie 21 l bez zmian", strazak.ZapasWody == 5);

        wyjatek = false;
        try
        {
            zbiornik.UzupelnijWode(0);
        }
        catch (ArgumentOutOfRangeException)
        {
            wyjatek = true;
        }
        Sprawdz("zbiornik: uzupełnienie o 0 l jest odrzucane", wyjatek);
        Sprawdz("zbiornik: zapas po próbie 0 l bez zmian", zbiornik.ZapasWody == 25);

        wyjatek = false;
        try
        {
            zbiornik.UzupelnijWode(21);
        }
        catch (ArgumentOutOfRangeException)
        {
            wyjatek = true;
        }
        Sprawdz("zbiornik: uzupełnienie o 21 l jest odrzucane", wyjatek);
        Sprawdz("zbiornik: zapas po próbie 21 l bez zmian", zbiornik.ZapasWody == 25);

        // Błąd kompilacji - RobotPatrolowy nie implementuje IUzupelnialnyWoda:
        // stacja.Add(new RobotPatrolowy("Patrol", 30));
    }

    private bool CzyRaportZgodny(RaportRundy raport, int numer, int udane, int nieudane, int energia)
    {
        return raport.NumerRundy == numer
            && raport.UdaneAkcje == udane
            && raport.NieudaneProby == nieudane
            && raport.ZuzytaEnergia == energia;
    }

    private void WyswietlZespol(List<Robot> zespol)
    {
        foreach (Robot robot in zespol)
        {
            robot.WyswietlStan();
        }
    }

    private void SprawdzRaporty()
    {
        Console.WriteLine();
        Console.WriteLine("--- Raporty ---");

        RaportRundy raport = new RaportRundy();
        raport.NumerRundy = 1;
        raport.UdaneAkcje = 3;
        raport.NieudaneProby = 0;
        raport.ZuzytaEnergia = 45;

        JsonSerializerOptions opcje = new JsonSerializerOptions();
        opcje.WriteIndented = true;
        string json = JsonSerializer.Serialize(raport, opcje);
        Console.WriteLine(json);
        Sprawdz("raport w JSON zawiera numer rundy", json.Contains("\"NumerRundy\": 1"));
        Sprawdz("raport w JSON zawiera zużytą energię", json.Contains("\"ZuzytaEnergia\": 45"));

        // Brak pliku oznacza pustą historię
        File.Delete(PlikTestowy);
        IMagazynRaportow magazyn = new MagazynRaportowJson(PlikTestowy);
        Sprawdz("brak pliku daje pustą listę", magazyn.WczytajWszystkie().Count == 0);

        magazyn.Zapisz(raport);
        Sprawdz("pierwszy zapis tworzy plik", File.Exists(PlikTestowy));

        bool wyjatek;

        // Plik zawiera null zamiast listy
        File.WriteAllText(PlikTestowy, "null");

        wyjatek = false;
        try
        {
            magazyn.WczytajWszystkie();
        }
        catch (JsonException)
        {
            wyjatek = true;
        }
        Sprawdz("null zamiast listy zgłasza JsonException", wyjatek);

        // Uszkodzony plik - brakuje końcowego znaku ]
        string uszkodzony = "[{\"NumerRundy\": 1}";
        File.WriteAllText(PlikTestowy, uszkodzony);

        wyjatek = false;
        try
        {
            magazyn.WczytajWszystkie();
        }
        catch (JsonException)
        {
            wyjatek = true;
        }
        Sprawdz("odczyt uszkodzonego pliku zgłasza JsonException", wyjatek);

        wyjatek = false;
        try
        {
            magazyn.Zapisz(raport);
        }
        catch (JsonException)
        {
            wyjatek = true;
        }
        Sprawdz("zapis do uszkodzonej historii zgłasza JsonException", wyjatek);
        Sprawdz("uszkodzony plik się nie zmienił", File.ReadAllText(PlikTestowy) == uszkodzony);

        File.Delete(PlikTestowy);
    }

    private void SprawdzHistorie()
    {
        Console.WriteLine();
        Console.WriteLine("--- Historia raportów ---");

        File.Delete(PlikTestowy);
        IMagazynRaportow magazyn = new MagazynRaportowJson(PlikTestowy);

        // Pierwsze uruchomienie: trzy rundy
        CentrumSterowania pierwszeCentrum = new CentrumSterowania(UtworzZespol(), magazyn);
        pierwszeCentrum.WykonajRunde(1);
        pierwszeCentrum.WykonajRunde(2);
        pierwszeCentrum.WykonajRunde(3);

        List<RaportRundy> historia = magazyn.WczytajWszystkie();
        Sprawdz("po trzech rundach plik ma 3 raporty", historia.Count == 3);
        Sprawdz("zapisany raport 1: 3, 0, 45", CzyRaportZgodny(historia[0], 1, 3, 0, 45));
        Sprawdz("zapisany raport 2: 3, 0, 45", CzyRaportZgodny(historia[1], 2, 3, 0, 45));
        Sprawdz("zapisany raport 3: 1, 2, 10", CzyRaportZgodny(historia[2], 3, 1, 2, 10));

        // Drugie uruchomienie: świeży zespół i jedna runda
        CentrumSterowania drugieCentrum = new CentrumSterowania(UtworzZespol(), magazyn);
        drugieCentrum.WykonajRunde(4);

        historia = magazyn.WczytajWszystkie();
        Sprawdz("po ponownym uruchomieniu plik ma 4 raporty", historia.Count == 4);
        Sprawdz("zapisany raport 4: 3, 0, 45", CzyRaportZgodny(historia[3], 4, 3, 0, 45));

        File.Delete(PlikTestowy);
    }

    private List<Robot> UtworzZespol()
    {
        List<Robot> zespol = new List<Robot>();
        zespol.Add(new RobotPatrolowy("Patrol", 30));
        zespol.Add(new RobotGasniczy("Strazak", 50, 20));
        zespol.Add(new RobotPoszukiwawczy("Szukacz", 40, 100));
        return zespol;
    }
}
