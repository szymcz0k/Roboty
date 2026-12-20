# Programowanie obiektowe C# — Laboratorium 3

**Treści kształcenia:** dziedziczenie i polimorfizm, enkapsulacja

## Spis treści

1. [Przypomnienie: klasa, obiekt i enkapsulacja](#przypomnienie-klasa-obiekt-i-enkapsulacja)
2. [Dziedziczenie: klasa bazowa i klasy pochodne](#dziedziczenie-klasa-bazowa-i-klasy-pochodne)
3. [Konstruktor klasy bazowej i słowo kluczowe base](#konstruktor-klasy-bazowej-i-słowo-kluczowe-base)
4. [Dostęp do elementów klasy](#dostęp-do-elementów-klasy)
5. [Metody wirtualne — virtual](#metody-wirtualne--virtual)
6. [Nadpisywanie metod — override](#nadpisywanie-metod--override)
7. [Polimorfizm — wspólne polecenie, różne zachowania](#polimorfizm--wspólne-polecenie-różne-zachowania)
8. [Tablica obiektów typu bazowego](#tablica-obiektów-typu-bazowego)
9. [Zadania do samodzielnego rozwiązania](#zadania-do-samodzielnego-rozwiązania)

---

## Przypomnienie: klasa, obiekt i enkapsulacja

Klasa definiuje dane oraz operacje, które można na nich wykonywać. Obiekt jest konkretną instancją klasy i ma własny stan.

Stan obiektu powinien być zmieniany w sposób zgodny z regułami danej klasy. Przykładowo poziom energii urządzenia nie powinien przyjmować wartości ujemnej.

**Enkapsulacja** polega na ukryciu szczegółów przechowywania danych i udostępnieniu kontrolowanych sposobów korzystania z obiektu.

Możemy zastosować:

- prywatne pola;
- właściwości dostępne z zewnątrz tylko do odczytu;
- metody sprawdzające warunki przed zmianą stanu.

## Dziedziczenie: klasa bazowa i klasy pochodne

Dziedziczenie pozwala zdefiniować klasę, która korzysta z elementów istniejącej klasy oraz dodaje własne dane lub zachowania.

Wyróżniamy:

- **klasę bazową** — zawiera wspólne dane i operacje;
- **klasę pochodną** — dziedziczy po klasie bazowej i może ją rozszerzać.

Rozważmy urządzenia: każda drukarka jest urządzeniem. Każdy projektor również jest urządzeniem. Oba mogą mieć nazwę i możliwość wyświetlenia informacji, ale wykonują różne zadania.

Relację dziedziczenia zapisujemy za pomocą dwukropka:

```csharp
public class Drukarka : Urzadzenie
{
}
```

Odczytujemy to jako: „klasa `Drukarka` dziedziczy po klasie `Urzadzenie`”.

W C# klasa może bezpośrednio dziedziczyć po **jednej** klasie bazowej.

### Kiedy stosować dziedziczenie?

Dziedziczenie jest odpowiednie, gdy obiekt klasy pochodnej jest szczególnym rodzajem obiektu klasy bazowej.

Przykłady:

- drukarka **jest** urządzeniem;
- robot gaśniczy **jest** robotem;
- samochód osobowy **jest** pojazdem.

Samo podobieństwo kilku pól nie wystarcza do utworzenia takiej relacji.

Przykładowo robot **ma** akumulator, ale nie **jest** akumulatorem. Akumulator można w takim przypadku przechowywać jako osobny obiekt w polu robota. Jest to relacja posiadania, a nie dziedziczenia.

## Konstruktor klasy bazowej i słowo kluczowe base

Klasa bazowa powinna inicjalizować należące do niej dane. Klasa pochodna przekazuje potrzebne wartości do jej konstruktora.

Plik `Urzadzenie.cs`:

```csharp
public class Urzadzenie
{
    public string Nazwa { get; }

    public Urzadzenie(string nazwa)
    {
        if (string.IsNullOrWhiteSpace(nazwa))
        {
            throw new ArgumentException(
                "Nazwa nie może być pusta.");
        }

        Nazwa = nazwa.Trim();
    }
}
```

Plik `Drukarka.cs`:

```csharp
public class Drukarka : Urzadzenie
{
    public int LiczbaStronNaMinute { get; }

    public Drukarka(string nazwa, int liczbaStronNaMinute)
        : base(nazwa)
    {
        if (liczbaStronNaMinute <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(liczbaStronNaMinute),
                "Wydajność musi być większa od zera.");
        }

        LiczbaStronNaMinute = liczbaStronNaMinute;
    }
}
```

Zapis `: base(nazwa)` wywołuje konstruktor klasy bazowej i przekazuje mu nazwę.

Podczas tworzenia drukarki:

```csharp
Drukarka drukarka = new Drukarka("Drukarka A", 20);
```

najpierw wykonuje się ciało konstruktora klasy bazowej `Urzadzenie`, a następnie ciało konstruktora `Drukarka`.

Każdy konstruktor odpowiada za właściwe mu dane:

- `Urzadzenie` sprawdza i ustawia nazwę;
- `Drukarka` sprawdza i ustawia wydajność drukowania.

Konstruktory nie są dziedziczone. W klasie pochodnej definiujemy własny konstruktor.

Jeżeli nie zapiszemy jawnie `base(...)`, kompilator spróbuje wywołać bezparametrowy konstruktor klasy bazowej. W tym przykładzie taki konstruktor nie istnieje, dlatego należy przekazać nazwę przez `base(nazwa)`.

## Dostęp do elementów klasy

Dziedziczenie nie oznacza, że klasa pochodna może bezpośrednio zmieniać wszystkie dane klasy bazowej.

Modyfikatory dostępu:

| Modyfikator | Wewnątrz klasy deklarującej | W klasie pochodnej | W kodzie programu spoza tych klas |
|---|---|---|---|
| `public` | Dostępny | Dostępny | Dostępny |
| `protected` | Dostępny | Dostępny | Niedostępny |
| `private` | Dostępny | Brak bezpośredniego dostępu | Niedostępny |

Tabela dotyczy zwykłego układu osobnych klas stosowanego w tym laboratorium.

### `private` — dane kontrolowane przez klasę bazową

Prywatne pole klasy bazowej nie jest bezpośrednio dostępne w klasie pochodnej. Klasa pochodna może jednak korzystać z dostępnych właściwości i metod klasy bazowej, które operują na tym polu.

Dzięki temu reguły zmiany danych można zachować w jednym miejscu.

### `protected` — operacja dostępna dla klas pochodnych

Element `protected` jest przeznaczony do wykorzystania wewnątrz klasy i jej klas pochodnych.

Przykład niezależny od wcześniejszych klas:

```csharp
public class Modul
{
    public int LiczbaOperacji { get; private set; }

    protected void ZarejestrujOperacje()
    {
        LiczbaOperacji++;
    }
}

public class ModulPomiarowy : Modul
{
    public void WykonajPomiar()
    {
        ZarejestrujOperacje();
        Console.WriteLine("Pomiar wykonany.");
    }
}
```

Kod programu może wykonać pomiar i odczytać licznik:

```csharp
ModulPomiarowy modul = new ModulPomiarowy();
modul.WykonajPomiar();
Console.WriteLine(modul.LiczbaOperacji); // 1
```

Nie może natomiast samodzielnie zarejestrować operacji:

```csharp
// Błąd kompilacji:
// modul.ZarejestrujOperacje()
```

Nie może też bezpośrednio przypisać wartości licznika:

```csharp
// Błąd kompilacji:
// modul.LiczbaOperacji = 100;
```

Metoda `protected` pozwala klasie pochodnej skorzystać z określonej operacji bez udostępniania jej użytkownikowi obiektu.

Nie trzeba zmieniać pól na `protected`, aby korzystać z dziedziczenia. Często lepiej zachować prywatne dane i udostępnić klasom pochodnym operacje, które pilnują zasad ich zmiany.

## Metody wirtualne — virtual

Część zachowań może być wspólna dla wszystkich urządzeń, a część zależy od ich rodzaju.

Metoda oznaczona jako `virtual` ma implementację w klasie bazowej, ale może zostać nadpisana w klasie pochodnej.

Rozbudujmy klasę `Urzadzenie`:

```csharp
public class Urzadzenie
{
    public string Nazwa { get; }

    public Urzadzenie(string nazwa)
    {
        if (string.IsNullOrWhiteSpace(nazwa))
        {
            throw new ArgumentException(
                "Nazwa nie może być pusta.");
        }

        Nazwa = nazwa.Trim();
    }

    public virtual void WykonajZadanie()
    {
        Console.WriteLine(
            $"{Nazwa}: wykonuję podstawową kontrolę.");
    }

    public virtual void WyswietlInformacje()
    {
        Console.WriteLine($"Nazwa: {Nazwa}");
    }
}
```

Słowo `virtual` informuje, że klasy pochodne mogą dostarczyć własną wersję danej metody.

Klasa pochodna nie musi nadpisywać metody wirtualnej. Jeśli tego nie zrobi, korzysta z odziedziczonej implementacji.

## Nadpisywanie metod — override

Aby zdefiniować własną wersję odziedziczonej metody wirtualnej, używamy `override`:

```csharp
public class Drukarka : Urzadzenie
{
    public int LiczbaStronNaMinute { get; }

    public Drukarka(string nazwa, int liczbaStronNaMinute)
        : base(nazwa)
    {
        if (liczbaStronNaMinute <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(liczbaStronNaMinute),
                "Wydajność musi być większa od zera.");
        }

        LiczbaStronNaMinute = liczbaStronNaMinute;
    }

    public override void WykonajZadanie()
    {
        Console.WriteLine($"{Nazwa}: drukuję dokument.");
    }

    public override void WyswietlInformacje()
    {
        base.WyswietlInformacje();
        Console.WriteLine(
            $"Wydajność: {LiczbaStronNaMinute} stron/min");
    }
}
```

Metoda `WykonajZadanie()` **zmienia** zachowanie odziedziczone po urządzeniu.

Metoda `WyswietlInformacje()` **rozszerza** zachowanie klasy bazowej:

- `base.WyswietlInformacje()` wyświetla wspólną informację o nazwie;
- kolejna instrukcja wyświetla informację charakterystyczną dla drukarki.

Wywołanie `base.WyswietlInformacje()` dotyczy bazowej implementacji metody dla tego samego obiektu. Nie tworzy nowego urządzenia.

### Zasady stosowania override

W przedstawionych przykładach:

- metoda klasy bazowej jest oznaczona jako `virtual`;
- metoda klasy pochodnej jest oznaczona jako `override`;
- nazwa, parametry i typ zwracany są takie same;
- dostępność obu metod jest taka sama — `public`.

Nie należy definiować w klasie pochodnej metody o tej samej sygnaturze z pominięciem `override`. Może to prowadzić do ukrywania metody zamiast uzyskania oczekiwanego zachowania polimorficznego.

Nie należy również mylić nadpisywania z przeciążaniem:

| Mechanizm | Znaczenie |
|---|---|
| Przeciążanie | Kilka metod o tej samej nazwie, ale różnych listach parametrów |
| Nadpisywanie | Własna implementacja odziedziczonej metody wirtualnej |

## Polimorfizm — wspólne polecenie, różne zachowania

Zmienna typu bazowego może przechowywać referencję do obiektu klasy pochodnej:

```csharp
Urzadzenie urzadzenie = new Drukarka("Drukarka A", 20);
urzadzenie.WykonajZadanie();
```

Wynik:

```text
Drukarka A: drukuję dokument.
```

Chociaż zmienna ma typ `Urzadzenie`, rzeczywistym obiektem jest `Drukarka`. Dzięki `virtual` i `override` zostaje wykonana implementacja właściwa dla drukarki.

Polimorfizm pozwala korzystać ze wspólnego typu i wspólnej nazwy operacji, zachowując różne zachowania poszczególnych obiektów.

> **Typ zmiennej** określa, jakie elementy są dostępne w kodzie. **Rzeczywisty typ obiektu** decyduje o tym, która nadpisana implementacja metody wirtualnej zostanie wykonana.

Przykładowo:

```csharp
Urzadzenie urzadzenie = new Drukarka("Drukarka A", 20);

Console.WriteLine(urzadzenie.Nazwa);
urzadzenie.WykonajZadanie();

// Błąd kompilacji — tej właściwości nie ma w typie Urzadzenie:
// Console.WriteLine(urzadzenie.LiczbaStronNaMinute);
```

Do wykonania wspólnej operacji nie trzeba zmieniać typu zmiennej ani ręcznie rozpoznawać rodzaju urządzenia.

## Tablica obiektów typu bazowego

Dodajmy drugi rodzaj urządzenia:

```csharp
public class Projektor : Urzadzenie
{
    public Projektor(string nazwa)
        : base(nazwa)
    {
    }

    public override void WykonajZadanie()
    {
        Console.WriteLine($"{Nazwa}: wyświetlam prezentację.");
    }
}
```

Możemy teraz utworzyć tablicę typu `Urzadzenie[]`:

```csharp
Urzadzenie[] urzadzenia =
{
    new Urzadzenie("Moduł kontrolny"),
    new Drukarka("Drukarka A", 20),
    new Projektor("Projektor B")
};
```

Każdy element tablicy odnosi się do urządzenia, ale obiekty mogą należeć do różnych klas pochodnych.

Wspólne polecenie wykonujemy w jednej pętli:

```csharp
foreach (Urzadzenie urzadzenie in urzadzenia)
{
    urzadzenie.WykonajZadanie();
}
```

Oczekiwany wynik:

```text
Moduł kontrolny: wykonuję podstawową kontrolę.
Drukarka A: drukuję dokument.
Projektor B: wyświetlam prezentację.
```

Pętla nie zawiera osobnych warunków dla drukarki i projektora. Wybór implementacji wynika z rzeczywistego typu obiektu.

Dodanie kolejnej klasy pochodnej i umieszczenie jej obiektu w tablicy nie wymaga zmiany tej pętli.

> **Pamiętaj:** samo utworzenie tablicy o określonej długości nie tworzy jej obiektów:
>
> ```csharp
> Urzadzenie[] urzadzenia = new Urzadzenie[3];
> ```
>
> Elementy takiej tablicy początkowo mają wartość `null`. Przed wywołaniem metod należy przypisać im utworzone obiekty.

---

## Zadania do samodzielnego rozwiązania

### Centrum sterowania robotami ratowniczymi

Napisz aplikację konsolową symulującą działanie zespołu robotów ratowniczych. Wykorzystaj klasy, obiekty, konstruktory, właściwości, walidację, enkapsulację i tablice. Następnie zastosuj dziedziczenie oraz polimorfizm, aby różne rodzaje robotów mogły otrzymywać wspólne polecenia.

Zadanie wykonuj etapami, rozbudowując ten sam projekt. Każdą klasę umieść w osobnym pliku. Dane do sprawdzeń zapisz w `Program.cs`; nie trzeba tworzyć menu ani pobierać danych z klawiatury.

### Etap A. Wspólne dane i zachowanie – klasa Robot

Utwórz klasę `Robot` z właściwościami:

- `public string Nazwa { get; }`
- `public int Energia { get; private set; }`
- `public int LiczbaAkcji { get; private set; }`

Właściwości mają umożliwiać publiczny odczyt. Nazwy nie można zmienić po utworzeniu obiektu. Energię i liczbę akcji może zmieniać wyłącznie kod klasy `Robot`.

Dodaj konstruktor:

- `public Robot(string nazwa, int energiaPoczatkowa)`

Przyjmij następujące zasady:

- nazwa po zastosowaniu `Trim()` musi mieć co najmniej dwa znaki;
- nazwa nie może być `null`;
- energia początkowa musi należeć do przedziału od 0 do 100 włącznie;
- liczba wykonanych akcji początkowo wynosi 0.

Dla błędnej nazwy zgłoś `ArgumentException`, a dla energii poza zakresem — `ArgumentOutOfRangeException`.

**Metody**

Dodaj metodę:

- `public void Doladuj(int jednostki)`

Argument musi być liczbą od 1 do 100 włącznie. W przeciwnym razie zgłoś `ArgumentOutOfRangeException`.

Doładowanie zwiększa energię, ale jej końcowa wartość nie może przekroczyć 100. Przykładowo doładowanie robota mającego 90 jednostek o kolejne 20 ustawia energię na 100.

Dodaj metodę:

- `public virtual void WyswietlStan()`

Metoda wyświetla nazwę, energię i liczbę wykonanych akcji. Wyświetlanie nie zmienia stanu obiektu.

**Sprawdzenie:** utwórz dwa roboty. Doładuj jeden z nich i sprawdź, że energia drugiego się nie zmieniła.

### Etap B. Kontrolowana zmiana stanu – metoda protected

W klasie `Robot` dodaj metodę:

- `protected bool SprobujWykonacAkcje(int koszt)`

Metoda ma:

1. Odrzucić koszt mniejszy lub równy zero przez `ArgumentOutOfRangeException`.
2. Sprawdzić, czy robot ma co najmniej tyle energii, ile wynosi koszt.
3. Jeśli energii wystarcza:
   - zmniejszyć energię o koszt;
   - zwiększyć liczbę akcji o jeden;
   - zwrócić `true`.
4. Jeśli energii nie wystarcza:
   - pozostawić stan bez zmian;
   - zwrócić `false`.

Metoda jest `protected`, ponieważ mają z niej korzystać klasa `Robot` oraz jej klasy pochodne. Nie powinna być wywoływana bezpośrednio z `Program.cs`.

Dodaj również metodę:

- `public virtual void WykonajAkcje()`

Zwykły robot wykonuje kontrolę terenu, która kosztuje 10 jednostek energii. Metoda korzysta z `SprobujWykonacAkcje(10)` i wyświetla komunikat o powodzeniu albo braku energii.

**Sprawdzenie:** robot mający 10 jednostek energii wykonuje jedną akcję. Kolejna próba nie zmienia jego energii ani liczby wykonanych akcji.

### Etap C. Dziedziczenie – robot gaśniczy

Utwórz klasę:

- `public class RobotGasniczy : Robot`

Dodaj właściwość:

- `public int ZapasWody { get; private set; }`

oraz konstruktor:

- `public RobotGasniczy(string nazwa, int energiaPoczatkowa, int zapasWody)`

Konstruktor ma przekazywać nazwę i energię do konstruktora klasy bazowej przez `base(...)`.

Zapas wody podajemy w litrach. Musi być nieujemny; wartość ujemna powoduje `ArgumentOutOfRangeException`.

Nadpisz metodę `WykonajAkcje()` za pomocą `override`.

Jedna akcja gaśnicza wymaga:

- 20 jednostek energii;
- 10 litrów wody.

Najpierw sprawdź zapas wody. Jeżeli jest mniejszy niż 10, wyświetl komunikat o braku wody i zakończ metodę bez zmiany stanu.

Następnie spróbuj wykonać akcję przez chronioną metodę klasy bazowej. Wodę zmniejsz o 10 litrów wyłącznie wtedy, gdy akcja się powiedzie.

Nie zmieniaj bezpośrednio energii ani licznika akcji w klasie pochodnej.

Nadpisz `WyswietlStan()`. Wywołaj `base.WyswietlStan()`, a następnie wyświetl zapas wody.

### Etap D. Druga klasa pochodna – robot poszukiwawczy

Utwórz klasę:

- `public class RobotPoszukiwawczy : Robot`

Dodaj właściwość:

- `public int ZasiegSkanera { get; }`

oraz konstruktor:

- `public RobotPoszukiwawczy(string nazwa, int energiaPoczatkowa, int zasiegSkanera)`

Zasięg skanera jest podawany w metrach i musi być większy od zera. Niepoprawna wartość powoduje `ArgumentOutOfRangeException`.

Nadpisz `WykonajAkcje()`:

- skanowanie kosztuje 15 jednostek energii;
- wykorzystaj `SprobujWykonacAkcje(15)`;
- po powodzeniu wyświetl nazwę robota i zasięg skanowania;
- przy braku energii wyświetl odpowiedni komunikat.

Nadpisz `WyswietlStan()`, wykorzystując metodę klasy bazowej i dodając informację o zasięgu skanera.

### Etap E. Polimorfizm – wspólne sterowanie zespołem

W `Program.cs` utwórz tablicę:

```csharp
Robot[] zespol =
{
    new Robot("Patrol", 30),
    new RobotGasniczy("Strazak", 50, 20),
    new RobotPoszukiwawczy("Szukacz", 40, 100)
};
```

Wykonaj następujące czynności:

1. W pętli wyświetl stan wszystkich robotów.
2. W kolejnej pętli wywołaj `WykonajAkcje()` dla każdego robota.
3. Ponownie wyświetl stan zespołu.
4. Wykonaj drugą i trzecią rundę akcji.

Do sterowania używaj zmiennych typu `Robot`. Nie sprawdzaj typu obiektu przez `is`, `GetType()` ani instrukcje wybierające zachowanie na podstawie nazwy klasy.

Odpowiednią wersję metody ma wybierać mechanizm `virtual` i `override`.

**Oczekiwane wyniki**

| Robot | Stan początkowy | Po pierwszej rundzie | Po drugiej rundzie | Po trzeciej rundzie |
|---|---|---|---|---|
| Patrol | energia 30, akcje 0 | energia 20, akcje 1 | energia 10, akcje 2 | energia 0, akcje 3 |
| Strazak | energia 50, woda 20, akcje 0 | energia 30, woda 10, akcje 1 | energia 10, woda 0, akcje 2 | stan bez zmian — brak wody |
| Szukacz | energia 40, akcje 0 | energia 25, akcje 1 | energia 10, akcje 2 | stan bez zmian — brak energii |

Dokładny format komunikatów możesz wybrać samodzielnie.

### Etap F. Sprawdzenie przypadków brzegowych

Sprawdź dodatkowo:

- robot gaśniczy ma wodę, ale za mało energii — nie zużywa wody;
- robot gaśniczy ma energię, ale za mało wody — nie zużywa energii;
- robot ma dokładnie tyle energii, ile kosztuje akcja — wykonuje ją;
- nieudana akcja nie zwiększa licznika;
- doładowanie nie zwiększa energii powyżej 100;
- niepoprawne argumenty konstruktorów są odrzucane;
- nie można bezpośrednio przypisać energii z kodu programu.

Przewidywane wyjątki obsłuż przez `try`/`catch`. Instrukcje celowo powodujące błąd kompilacji pozostaw jako komentarze.

### Rozszerzenie. Nowy członek zespołu

Dodaj klasę `RobotTransportowy`, dziedziczącą po `Robot`.

Robot ma określoną podczas tworzenia dodatnią ładowność w kilogramach. Akcja transportowa kosztuje 25 jednostek energii i wyświetla informację o przewiezieniu ładunku.

Dodaj obiekt nowej klasy do tablicy zespołu.

Sprawdź, że istniejące pętle sterujące robotami działają bez zmian.

### Pytania do omówienia

1. Które elementy klas pochodnych zostały odziedziczone, a które dodano?
2. Do czego służy `base(...)` w konstruktorze?
3. Dlaczego energia ma prywatny zapis, mimo że korzystają z niej różne rodzaje robotów?
4. Dlaczego metoda `SprobujWykonacAkcje()` jest `protected`?
5. Czym różni się `base.WyswietlStan()` od wywołania metody na innym obiekcie?
6. Dlaczego tablica typu `Robot[]` może przechowywać roboty różnych klas pochodnych?
7. Co decyduje o wyborze wersji `WykonajAkcje()`?
8. Dlaczego dodanie nowego rodzaju robota nie wymaga zmiany pętli sterującej zespołem?

---

## Przykładowy diagram klas dla zadania

```mermaid
classDiagram
    class Robot {
        +string Nazwa
        +int Energia
        +int LiczbaAkcji
        +Robot(string nazwa, int energiaPoczatkowa)
        +Doladuj(int jednostki) void
        #SprobujWykonacAkcje(int koszt) bool
        +WykonajAkcje() void
        +WyswietlStan() void
    }
    class RobotGasniczy {
        +int ZapasWody
        +RobotGasniczy(string nazwa, int energiaPoczatkowa, int zapasWody)
        +WykonajAkcje() void
        +WyswietlStan() void
    }
    class RobotPoszukiwawczy {
        +int ZasiegSkanera
        +RobotPoszukiwawczy(string nazwa, int energiaPoczatkowa, int zasiegSkanera)
        +WykonajAkcje() void
        +WyswietlStan() void
    }
    class RobotTransportowy {
        +int Ladownosc
        +RobotTransportowy(string nazwa, int energiaPoczatkowa, int ladownosc)
        +WykonajAkcje() void
        +WyswietlStan() void
    }
    class Run {
        +RunExample() void
        -Sprawdz(string opis, bool warunek) void
        -SprawdzPrzypadkiBrzegowe() void
        -SprawdzWalidacje() void
        -UruchomSymulacje() void
        -WyswietlZespol(Robot[] zespol) void
    }
    Robot <|-- RobotGasniczy
    Robot <|-- RobotPoszukiwawczy
    Robot <|-- RobotTransportowy
```
