public class Run
{
    public void RunExample()
    {
        SprawdzPrzypadkiBrzegowe();
        UruchomSymulacje();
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

    private void SprawdzPrzypadkiBrzegowe()
    {
        Console.WriteLine("--- Przypadki brzegowe ---");

        // Doładowanie jednego robota nie zmienia drugiego
        Robot pierwszy = new Robot("Pierwszy", 50);
        Robot drugi = new Robot("Drugi", 50);
        pierwszy.Doladuj(20);
        pierwszy.WyswietlStan();
        drugi.WyswietlStan();
        Sprawdz("doładowany robot ma 70 energii", pierwszy.Energia == 70);
        Sprawdz("energia drugiego robota się nie zmieniła", drugi.Energia == 50);

        // Robot ma energię tylko na jedną akcję
        Robot slaby = new Robot("Slaby", 10);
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
    }

    private void UruchomSymulacje()
    {
        Console.WriteLine();
        Console.WriteLine("--- Symulacja ---");

        Robot patrol = new Robot("Patrol", 30);
        RobotGasniczy strazak = new RobotGasniczy("Strazak", 50, 20);
        RobotPoszukiwawczy szukacz = new RobotPoszukiwawczy("Szukacz", 40, 100);

        Robot[] zespol =
        {
            patrol,
            strazak,
            szukacz
        };

        Console.WriteLine("Stan początkowy:");
        WyswietlZespol(zespol);

        Console.WriteLine();
        Console.WriteLine("Runda 1:");
        WykonajRunde(zespol);
        WyswietlZespol(zespol);
        Sprawdz("runda 1: Patrol ma energię 20 i 1 akcję", patrol.Energia == 20 && patrol.LiczbaAkcji == 1);
        Sprawdz("runda 1: Strazak ma energię 30, wodę 10 i 1 akcję",
            strazak.Energia == 30 && strazak.ZapasWody == 10 && strazak.LiczbaAkcji == 1);
        Sprawdz("runda 1: Szukacz ma energię 25 i 1 akcję", szukacz.Energia == 25 && szukacz.LiczbaAkcji == 1);

        Console.WriteLine();
        Console.WriteLine("Runda 2:");
        WykonajRunde(zespol);
        WyswietlZespol(zespol);
        Sprawdz("runda 2: Patrol ma energię 10 i 2 akcje", patrol.Energia == 10 && patrol.LiczbaAkcji == 2);
        Sprawdz("runda 2: Strazak ma energię 10, wodę 0 i 2 akcje",
            strazak.Energia == 10 && strazak.ZapasWody == 0 && strazak.LiczbaAkcji == 2);
        Sprawdz("runda 2: Szukacz ma energię 10 i 2 akcje", szukacz.Energia == 10 && szukacz.LiczbaAkcji == 2);

        Console.WriteLine();
        Console.WriteLine("Runda 3:");
        WykonajRunde(zespol);
        WyswietlZespol(zespol);
        Sprawdz("runda 3: Patrol ma energię 0 i 3 akcje", patrol.Energia == 0 && patrol.LiczbaAkcji == 3);
        Sprawdz("runda 3: Strazak bez zmian (brak wody)",
            strazak.Energia == 10 && strazak.ZapasWody == 0 && strazak.LiczbaAkcji == 2);
        Sprawdz("runda 3: Szukacz bez zmian (brak energii)", szukacz.Energia == 10 && szukacz.LiczbaAkcji == 2);
    }

    private void WykonajRunde(Robot[] zespol)
    {
        foreach (Robot robot in zespol)
        {
            robot.WykonajAkcje();
        }
    }

    private void WyswietlZespol(Robot[] zespol)
    {
        foreach (Robot robot in zespol)
        {
            robot.WyswietlStan();
        }
    }
}
