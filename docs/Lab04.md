# Programowanie obiektowe C# — Laboratorium 4

**Treści kształcenia:** klasy abstrakcyjne, interfejsy i kolekcje w C#

W poprzednim laboratorium klasa bazowa `Robot` zawierała gotową metodę `WykonajAkcje()`. Zwykły robot wykonywał kontrolę terenu, a robot gaśniczy i poszukiwawczy nadpisywały tę metodę. Teraz przyjmujemy, że każdy robot ma określoną specjalizację. Za patrolowanie odpowiada więc osobna klasa `RobotPatrolowy`.

| Mechanizm | Zastosowanie w projekcie |
|---|---|
| Klasa abstrakcyjna | `Robot` przechowuje wspólne dane, takie jak nazwa i energia, oraz udostępnia metody obsługujące te dane. Instancje tworzymy za pomocą klas konkretnych. |
| Metoda `abstract` | `WykonajAkcje()` deklaruje wspólną operację. Każda konkretna klasa robota musi mieć jej implementację, własną lub odziedziczoną. |
| Metoda `virtual` | `WyswietlStan()` zapewnia gotową implementację. Klasa pochodna może jej użyć albo ją nadpisać. |
| Interfejs | `IUzupelnialnyWoda` określa operację, którą mają udostępniać obiekty obsługiwane przez stację serwisową. Interfejs mogą implementować klasy z różnych hierarchii. |
| Kolekcja `List<T>` | Umożliwia przechowywanie elementów wspólnego typu i dodawanie kolejnych elementów za pomocą `Add()`. |

---

## Przykład

### Klasa abstrakcyjna i lista urządzeń

Otwórz klasy `Urzadzenie`, `Drukarka` i `Projektor` z poprzedniego laboratorium. W pliku `Urzadzenie.cs` oznacz klasę jako `abstract`, zmień dostęp do konstruktora na `protected` i zastąp ciało metody `WykonajZadanie()` deklaracją metody abstrakcyjnej.

```csharp
using System;

public abstract class Urzadzenie
{
    public string Nazwa { get; }

    protected Urzadzenie(string nazwa)
    {
        if (string.IsNullOrWhiteSpace(nazwa))
        {
            throw new ArgumentException("Nazwa nie może być pusta.",
                nameof(nazwa));
        }

        Nazwa = nazwa.Trim();
    }

    public abstract void WykonajZadanie();

    public virtual void WyswietlInformacje()
    {
        Console.WriteLine($"Nazwa: {Nazwa}");
    }
}
```

`Drukarka` i `Projektor` mają już własne implementacje `WykonajZadanie()` oznaczone jako `override`. W `Program.cs` utwórz listę i dodaj do niej projektor po utworzeniu kolekcji.

```csharp
using System.Collections.Generic;

Drukarka drukarka = new Drukarka("Drukarka A", 20);
List<Urzadzenie> urzadzenia = new List<Urzadzenie>();
urzadzenia.Add(drukarka);
urzadzenia.Add(new Projektor("Projektor B"));

foreach (Urzadzenie urzadzenie in urzadzenia)
{
    urzadzenie.WyswietlInformacje();
    urzadzenie.WykonajZadanie();
}
```

### Interfejs jako wspólna operacja

Pracownia chce drukować zarówno za pomocą urządzenia fizycznego, jak i symulatora. Oba obiekty mają wykonać polecenie `Drukuj()`. Zapisz deklarację w pliku `IDrukujacy.cs`.

```csharp
public interface IDrukujacy
{
    void Drukuj();
}
```

W `Drukarka.cs` zmień nagłówek istniejącej klasy na `public class Drukarka : Urzadzenie, IDrukujacy`. Dodaj publiczną metodę `Drukuj()`, a dotychczasową metodę `WykonajZadanie()` zastąp poniższą wersją. Dzięki temu komunikat o drukowaniu jest zapisany w jednym miejscu.

```csharp
public void Drukuj()
{
    Console.WriteLine($"{Nazwa}: drukuję dokument.");
}

public override void WykonajZadanie()
{
    Drukuj();
}
```

W pliku `SymulatorDruku.cs` dodaj drugą implementację interfejsu.

```csharp
using System;

public class SymulatorDruku : IDrukujacy
{
    public void Drukuj()
    {
        Console.WriteLine("Symulator: wykonuję próbę wydruku.");
    }
}
```

Na końcu `Program.cs` dodaj kolejną listę. Wykorzystaj obiekt `drukarka` utworzony w pierwszym etapie.

```csharp
List<IDrukujacy> kolejkaDruku = new List<IDrukujacy>();
kolejkaDruku.Add(drukarka);
kolejkaDruku.Add(new SymulatorDruku());

foreach (IDrukujacy element in kolejkaDruku)
{
    element.Drukuj();
}
```

---

## Zadania do samodzielnego rozwiązania

### Centrum sterowania robotami ratowniczymi

Rozbuduj projekt z poprzedniego laboratorium. Każdy nowy typ umieść w osobnym pliku. Dane do sprawdzenia wpisz bezpośrednio w `Program.cs`.

### Etap A. Wprowadź robota patrolowego

1. W `Robot.cs` zmień klasę `Robot` na abstrakcyjną, a jej konstruktor na `protected`.
2. Zastąp dotychczasowe ciało metody `WykonajAkcje()` deklaracją `public abstract void WykonajAkcje();`. Zachowaj wspólne właściwości, walidację, `Doladuj(...)`, `SprobujWykonacAkcje(...)` i gotową metodę `WyswietlStan()`.
3. W `RobotPatrolowy.cs` utwórz klasę dziedziczącą po `Robot`. Konstruktor ma przyjmować nazwę i energię początkową oraz przekazywać oba argumenty przez `base(...)`.
4. Nadpisz `WykonajAkcje()` w klasie `RobotPatrolowy`. Patrol kosztuje 10 jednostek energii. Użyj `SprobujWykonacAkcje(10)` i wypisz komunikat odpowiadający wynikowi próby.
5. W `Program.cs` zastąp dotychczasowe `new Robot(...)` obiektami odpowiednich klas konkretnych.

### Etap B. Zastąp tablicę dynamiczną listą

1. Utwórz `List<Robot>` i dodaj do niej obiekty z tabeli za pomocą `Add()`.
2. Wykonaj trzy rundy. W każdej rundzie użyj `foreach` i wywołaj `WykonajAkcje()` na każdym robocie. Wyświetl stan zespołu po każdej rundzie.
3. Po trzeciej rundzie dodaj do listy robota patrolowego `Rezerwa` z energią początkową 10. Uruchom tę samą pętlę w rundzie czwartej. Sprawdź, czy nowy robot wykonał akcję.

| Robot | Dane początkowe | Stan po trzeciej rundzie |
|---|---|---|
| Patrol | Energia 30 | Energia 0, 3 akcje |
| Strazak | Energia 50, zapas wody 20 l | Energia 10, zapas wody 0 l, 2 akcje |
| Szukacz | Energia 40, zasięg skanera 100 m | Energia 10, 2 akcje |

Po czwartej rundzie `Rezerwa` powinna mieć 0 jednostek energii i 1 wykonaną akcję. Wyboru implementacji `WykonajAkcje()` ma dokonywać mechanizm polimorfizmu. W pętli wystarczy wywołanie metody przez zmienną typu `Robot`.

### Etap C. Dodaj obsługę uzupełniania wody

Stacja serwisowa obsługuje dwa rodzaje obiektów — roboty gaśnicze i zapasowe zbiorniki wody. Do obsługi obu używa tej samej operacji.

1. W `IUzupelnialnyWoda.cs` zdefiniuj publiczny interfejs z metodą `void UzupelnijWode(int litry)`.
2. W `RobotGasniczy.cs` dodaj implementację interfejsu. Metoda ma zwiększać istniejący `ZapasWody` o podaną liczbę litrów.
3. W `ZbiornikWody.cs` utwórz klasę `ZbiornikWody` implementującą ten sam interfejs. Dodaj właściwość `ZapasWody` z publicznym odczytem i prywatnym zapisem oraz konstruktor przyjmujący nieujemny zapas początkowy. Dla zapasu ujemnego zgłoś `ArgumentOutOfRangeException`.
4. W obu implementacjach `UzupelnijWode(...)` dopuszczaj od 1 do 20 litrów na wywołanie. Dla wartości spoza zakresu zgłoś `ArgumentOutOfRangeException` przed zmianą zapasu. W tej symulacji przyjmij, że oba obiekty mogą przyjąć całą prawidłowo podaną porcję wody.
5. Po wykonaniu rund utwórz `List<IUzupelnialnyWoda>`. Dodaj do niej ten sam obiekt `Strazak`, który brał udział w rundach, oraz nowy zbiornik z zapasem 20 litrów. W jednej pętli wywołaj `UzupelnijWode(5)` dla każdego elementu. Po zakończeniu pętli odczytaj zapasy przez zmienne typu `RobotGasniczy` i `ZbiornikWody`.

### Etap D. Sprawdź rozwiązanie

| Przypadek | Oczekiwany wynik |
|---|---|
| Po rundach `Strazak` ma 0 l, a nowy zbiornik ma 20 l. Stacja uzupełnia oba obiekty o 5 l. | `Strazak` ma 5 l, a zbiornik ma 25 l. |
| Dla każdego z obiektów osobno wywołujesz `UzupelnijWode(0)` oraz `UzupelnijWode(21)`. | Każde wywołanie zgłasza `ArgumentOutOfRangeException`. Zapas obiektu zachowuje wartość sprzed próby. |
| Tymczasowo próbujesz dodać `RobotPatrolowy` do listy `List<IUzupelnialnyWoda>`. | Kompilator odrzuca tę instrukcję. Po sprawdzeniu komunikatu usuń ją lub zakomentuj. |

### Pytania

1. Dlaczego można utworzyć `List<Robot>`, chociaż instrukcja `new Robot(...)` powoduje błąd kompilacji?
2. Dlaczego `WykonajAkcje()` jest metodą abstrakcyjną, a `WyswietlStan()` pozostaje metodą wirtualną?
3. Jakie operacje można wywołać na robocie gaśniczym przez zmienną typu `Robot`, a jakie przez `IUzupelnialnyWoda`?
4. Dlaczego uzupełnienie wody przez listę serwisową zmienia stan robota widocznego także na liście zespołu?
5. Co daje użycie `List<Robot>` w scenariuszu, w którym kolejny robot dołącza po trzeciej rundzie?
