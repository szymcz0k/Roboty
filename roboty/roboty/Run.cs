public class Run
{
    public void RunExample()
    {
        SprawdzPrzypadkiBrzegowe();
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
    }
}
