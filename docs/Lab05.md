# Programowanie obiektowe C# — Laboratorium 5

**Treści kształcenia:** typ wyliczeniowy, wyjątki, pliki i serializacja JSON w C#

## Spis treści

1. [Typ wyliczeniowy](#typ-wyliczeniowy)
2. [Wyjątki](#wyjątki)
3. [Kolekcje](#kolekcje)
4. [Operacje na plikach](#operacje-na-plikach)
5. [Ćwiczenie](#ćwiczenie)
6. [Zadania do samodzielnego rozwiązania](#zadania-do-samodzielnego-rozwiązania)

---

## Typ wyliczeniowy

W C# typ wyliczeniowy (ang. *enum*) to specjalny typ wartości, który pozwala na definiowanie zbioru nazwanych stałych. Dzięki temu kod staje się bardziej czytelny, ponieważ zamiast używać liczb całkowitych, stosujemy nazwy, które mają bardziej zrozumiałe znaczenie.

```csharp
enum DniTygodnia
{
    Poniedzialek = 1,
    Wtorek = 2,
    Sroda = 3,
    Czwartek = 4,
    Piątek = 5,
    Sobota = 6,
    Niedziela = 7
}
```

W tym przypadku `DniTygodnia` to typ wyliczeniowy, który zawiera dni tygodnia. Każdemu dniu przypisano odpowiednią liczbę całkowitą (można to pominąć, a domyślnie przypisywana jest wartość liczbowa zaczynająca się od 0).

### Przykład: system zarządzania harmonogramem pracy

Załóżmy, że mamy aplikację do zarządzania harmonogramem pracy, gdzie każdy dzień tygodnia jest powiązany z określoną liczbą godzin pracy. Zdefiniowano `enum DniTygodnia`, który zawiera wszystkie dni tygodnia, przypisane do wartości liczbowych zaczynających się od 1.

```csharp
enum DniTygodnia
{
    Poniedzialek = 1,
    Wtorek,
    Sroda,
    Czwartek,
    Piątek,
    Sobota,
    Niedziela
}

class Program
{
    static void Main(string[] args)
    {
        // Wybieramy dzień tygodnia
        DniTygodnia dzien = DniTygodnia.Poniedzialek;

        // Wywołujemy funkcję do obliczenia liczby godzin pracy na podstawie dnia
        int godzinyPracy = ObliczGodzinyPracy(dzien);
        Console.WriteLine($"Godziny pracy w {dzien}: {godzinyPracy} godzin.");

        // Można także zmieniać dni tygodnia
        dzien = DniTygodnia.Sobota;
        godzinyPracy = ObliczGodzinyPracy(dzien);
        Console.WriteLine($"Godziny pracy w {dzien}: {godzinyPracy} godzin.");
    }

    /* Funkcja ObliczGodzinyPracy: Funkcja ta przyjmuje parametr typu DniTygodnia
     * i na podstawie dnia zwraca liczbę godzin pracy.
     * Dni robocze (poniedziałek do piątku) mają po 8 godzin pracy, natomiast
     * weekendy (sobota i niedziela) mają 0 godzin pracy.
     * Switch w metodzie ObliczGodzinyPracy:
     * Wykorzystanie switch na typie wyliczeniowym pozwala na przejrzystą obsługę
     * różnych dni tygodnia. */
    static int ObliczGodzinyPracy(DniTygodnia dzien)
    {
        switch (dzien)
        {
            case DniTygodnia.Poniedzialek:
            case DniTygodnia.Wtorek:
            case DniTygodnia.Sroda:
            case DniTygodnia.Czwartek:
            case DniTygodnia.Piątek:
                return 8; // Standardowe godziny pracy
            case DniTygodnia.Sobota:
            case DniTygodnia.Niedziela:
                return 0; // Weekend - brak pracy
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
```

---

## Wyjątki

W C# obsługa wyjątków jest realizowana za pomocą mechanizmu `try`, `catch`, `finally`. Umożliwia to przechwytywanie błędów podczas wykonywania programu i odpowiednie ich obsługiwanie. Dzięki temu program może reagować na błędy w sposób kontrolowany, zamiast się nieoczekiwanie zakończyć.

### Struktura obsługi wyjątków w C#

```csharp
try
{
    // Kod, który może generować wyjątek
}
catch (ExceptionType1 ex)
{
    // Obsługa wyjątku typu ExceptionType1
}
catch (ExceptionType2 ex)
{
    // Obsługa wyjątku typu ExceptionType2
}
finally
{
    // Kod, który zostanie wykonany zawsze, niezależnie od tego, czy wyjątek
    // wystąpił czy nie
}
```

**Wyjaśnienie:**

- **`try`** — w tym bloku umieszczamy kod, który może spowodować wyjątek. Jeśli wystąpi wyjątek, kontrola programu przechodzi do odpowiedniego bloku `catch`.
- **`catch`** — blok, który przechwytuje wyjątki określonego typu (lub ogólnego typu `Exception`). Można mieć kilka bloków `catch` do obsługi różnych typów wyjątków.
- **`finally`** — blok, który jest zawsze wykonywany, niezależnie od tego, czy wyjątek wystąpił, czy nie. Może być użyty do czyszczenia zasobów, np. zamykania plików, zwalniania pamięci itp.

**Przykład:**

```csharp
try
{
    int[] tablica = new int[5];
    tablica[10] = 100; // Błąd: indeks poza zakresem tablicy
}
catch (IndexOutOfRangeException ex)
{
    Console.WriteLine($"Błąd: {ex.Message}"); // Obsługuje wyjątek związany z przekroczeniem zakresu tablicy
}
catch (Exception ex)
{
    Console.WriteLine($"Nieoczekiwany błąd: {ex.Message}"); // Obsługuje inne wyjątki
}
finally
{
    Console.WriteLine("Zawsze wykonuje się ten kod, nawet jeśli wystąpił wyjątek.");
}
```

### Tworzenie własnych wyjątków

Można również tworzyć własne klasy wyjątków, dziedzicząc po klasie `Exception`:

```csharp
public class MojWyjatek : Exception
{
    public MojWyjatek(string message) : base(message)
    {
    }
}

try
{
    throw new MojWyjatek("To jest mój własny wyjątek!");
}
catch (MojWyjatek ex)
{
    Console.WriteLine($"Wystąpił wyjątek: {ex.Message}");
}
```

### Rzucanie wyjątków

W C# wyjątki można także ręcznie „rzucać” przy użyciu słowa kluczowego `throw`:

```csharp
throw new ArgumentException("Nieprawidłowy argument.");
```

### Obsługa wielu wyjątków

C# pozwala na łapanie różnych typów wyjątków w jednym bloku `catch`, ale tylko dla wyjątków, które dziedziczą po tej samej klasie bazowej.

```csharp
try
{
    int x = 0;
    int y = 10 / x; // Dzielenie przez 0
}
catch (DivideByZeroException ex)
{
    Console.WriteLine("Błąd: Dzielenie przez zero.");
}
catch (Exception ex)
{
    Console.WriteLine($"Ogólny błąd: {ex.Message}");
}
```

---

## Kolekcje

W C# kolekcje to specjalne klasy przechowujące zestawy obiektów. Istnieje kilka typów kolekcji, które różnią się sposobem przechowywania danych, jak i dostępem do nich. Kolekcje w C# są częścią przestrzeni nazw `System.Collections` (starsze kolekcje) oraz `System.Collections.Generic` (kolekcje ogólnego przeznaczenia, z generics).

### Typy kolekcji w C#

#### 1. Tablice (Array)

Podstawowa kolekcja w C#, przechowująca dane tego samego typu w sposób ciągły w pamięci. Właściwości: stała wielkość po utworzeniu.

```csharp
int[] tablica = new int[5];
tablica[0] = 10;
tablica[1] = 20;
Console.WriteLine(tablica[0]); // Wypisze: 10
```

#### 2. Kolekcje ogólnego przeznaczenia (`System.Collections.Generic`)

Kolekcje w tej przestrzeni nazw są silnie typowane, co oznacza, że zawierają tylko jeden typ elementów (np. `List<int>`). Dzięki generics kolekcje są bardziej bezpieczne i wydajne.

- **Lista (`List<T>`)** — kolekcja dynamiczna, przechowująca dane w postaci listy, umożliwiająca dostęp do elementów po indeksie.

  ```csharp
  List<int> lista = new List<int>();
  lista.Add(10);
  lista.Add(20);
  lista.Add(30);
  Console.WriteLine(lista[1]); // Wypisze: 20
  ```

- **Kolejka (`Queue<T>`)** — kolekcja działająca na zasadzie FIFO (*First In, First Out*), czyli pierwsze dodane elementy są pierwsze do pobrania.

  ```csharp
  Queue<string> kolejka = new Queue<string>();
  kolejka.Enqueue("A");
  kolejka.Enqueue("B");
  Console.WriteLine(kolejka.Dequeue()); // Wypisze: A
  ```

- **Stos (`Stack<T>`)** — kolekcja działająca na zasadzie LIFO (*Last In, First Out*), czyli ostatnie dodane elementy są pierwsze do pobrania.

  ```csharp
  Stack<int> stos = new Stack<int>();
  stos.Push(10);
  stos.Push(20);
  Console.WriteLine(stos.Pop()); // Wypisze: 20
  ```

#### 3. Kolekcje nieogólnego przeznaczenia (`System.Collections`)

Są to starsze kolekcje, które przechowują obiekty typu `object`, co oznacza, że można w nich przechowywać różne typy danych. Wspierają one starsze wersje C# i .NET Framework.

- **`ArrayList`** — kolekcja dynamiczna, przechowująca obiekty w tablicy, ale bez typu ogólnego. Może przechowywać różne typy danych.

  ```csharp
  using System.Collections;

  ArrayList lista = new ArrayList();
  lista.Add(10);
  lista.Add("Witaj");
  Console.WriteLine(lista[1]); // Wypisze: Witaj
  ```

- **`Hashtable`** — kolekcja przechowująca pary klucz-wartość, ale bez typu ogólnego. Jest bardziej elastyczna, ale mniej wydajna niż `Dictionary<TKey, TValue>`.

  ```csharp
  using System.Collections;

  Hashtable slownik = new Hashtable();
  slownik.Add(1, "Jeden");
  slownik.Add(2, "Dwa");
  Console.WriteLine(slownik[1]); // Wypisze: Jeden
  ```

#### 4. Inne kolekcje

- **`SortedList`** — kolekcja przechowująca pary klucz-wartość, z gwarancją posortowania według klucza.
- **`SortedDictionary`** — podobna do `Dictionary`, ale uporządkowana według kluczy.
- **`LinkedList`** — kolekcja, która przechowuje elementy w formie powiązanej listy, ułatwiająca operacje wstawiania i usuwania elementów z dowolnego miejsca w kolekcji.

### Kolekcje z LINQ

Kolekcje w C# można również wykorzystywać w połączeniu z LINQ (*Language Integrated Query*) do wykonywania zapytań, sortowania, filtrowania i manipulacji danymi. Przykład użycia LINQ do sortowania listy:

```csharp
List<int> liczby = new List<int> { 5, 2, 8, 1, 9 };
var posortowane = from liczba in liczby
                  orderby liczba
                  select liczba;

foreach (var liczba in posortowane)
{
    Console.WriteLine(liczba); // Wypisze: 1, 2, 5, 8, 9
}
```

Można także korzystać z metod rozszerzających LINQ, takich jak `Where`, `OrderBy`, `Select` itd.

C# oferuje szeroki wachlarz kolekcji, które można wybrać w zależności od potrzeb programu. Kolekcje ogólnego przeznaczenia (`List<T>`, `Dictionary<TKey, TValue>`, `Queue<T>`, `Stack<T>`) są najczęściej używane, gdyż są typowane i oferują lepszą wydajność i bezpieczeństwo typów. Starsze kolekcje (`ArrayList`, `Hashtable`) są rzadziej stosowane, ale wciąż mogą być przydatne w starszych aplikacjach. Kolekcje w C# pozwalają na łatwą manipulację danymi i wspierają operacje takie jak dodawanie, usuwanie czy wyszukiwanie elementów.

---

## Operacje na plikach

Operacje na plikach w C# obejmują podstawowe zadania, takie jak tworzenie, odczyt, zapis, usuwanie i modyfikowanie plików. W C# można korzystać z przestrzeni nazw `System.IO`, która zawiera klasy i metody do pracy z plikami i katalogami.

### Kluczowe klasy do operacji na plikach

- **`File`** — oferuje metody statyczne do operacji na plikach.
- **`FileInfo`** — dostarcza metody instancyjne dla bardziej złożonych operacji.
- **`StreamReader`** i **`StreamWriter`** — do odczytu i zapisu danych tekstowych.
- **`FileStream`** — umożliwia pracę z plikami na poziomie bajtów.
- **`Path`** — do manipulacji ścieżkami plików.

### Przykład 1. Tworzenie pliku i zapis danych

```csharp
string path = "example.txt";
string content = "Hello, C# File Operations!";

// Tworzenie pliku i zapisanie danych
File.WriteAllText(path, content);
System.Console.WriteLine("Plik został utworzony.");
```

### Przykład 2. Odczyt danych z pliku

```csharp
string path = "example.txt";

if (File.Exists(path))
{
    string content = File.ReadAllText(path);
    System.Console.WriteLine("Zawartość pliku: " + content);
}
else
    System.Console.WriteLine("Plik nie istnieje.");
```

### Przykład 3. Dopisywanie danych do istniejącego pliku

```csharp
string path = "example.txt";
string newContent = "\nThis is additional content.";

File.AppendAllText(path, newContent);
System.Console.WriteLine("Dane zostały dopisane do pliku.");
```

### Przykład 4. Usuwanie pliku

```csharp
string path = "example.txt";

if (File.Exists(path))
{
    File.Delete(path);
    System.Console.WriteLine("Plik został usunięty.");
}
else
{
    System.Console.WriteLine("Plik nie istnieje.");
}
```

### Przykład 5. Użycie klasy FileStream do zapisu i odczytu

```csharp
string path = "example.bin";

// Zapis do pliku binarnego
using (FileStream fs = new FileStream(path, FileMode.Create))
{
    byte[] data = { 1, 2, 3, 4, 5 };
    fs.Write(data, 0, data.Length);
}

// Odczyt z pliku binarnego
using (FileStream fs = new FileStream(path, FileMode.Open))
{
    byte[] buffer = new byte[fs.Length];
    fs.Read(buffer, 0, buffer.Length);
    System.Console.WriteLine("Odczytano dane:");
    foreach (byte b in buffer)
    {
        System.Console.Write(b + " ");
    }
}
```

### Przykład 6. Manipulacja ścieżkami

```csharp
string filePath = @"C:\Folder\example.txt";

Console.WriteLine("Nazwa pliku: " + Path.GetFileName(filePath));
Console.WriteLine("Rozszerzenie: " + Path.GetExtension(filePath));
Console.WriteLine("Folder: " + Path.GetDirectoryName(filePath));
Console.WriteLine("Nazwa pliku bez rozszerzenia: " +
    Path.GetFileNameWithoutExtension(filePath));
```

> **UWAGA!** Warto obsługiwać wyjątki, takie jak `IOException` czy `UnauthorizedAccessException`, aby zapewnić niezawodność aplikacji.

### Serializacja i deserializacja danych

Serializacja i deserializacja JSON w C# pozwala na konwersję obiektów do formatu JSON oraz na odczyt danych z JSON w celu ich wykorzystania jako obiekty w aplikacji. Najczęściej używaną biblioteką do pracy z JSON w C# jest `System.Text.Json`, która jest szybka i wbudowana od .NET Core 3.0. Alternatywą jest `Newtonsoft.Json` (znany jako Json.NET).

### Przykład 7. Serializacja i deserializacja za pomocą System.Text.Json

#### Serializacja obiektu do JSON

```csharp
using System.Text.Json;

class Program
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    static void Main()
    {
        var person = new Person
        {
            Name = "John Doe",
            Age = 30,
            Email = "john.doe@example.com"
        };

        // Serializacja do JSON
        string jsonString = JsonSerializer.Serialize(person);
        Console.WriteLine("Serialized JSON:");
        Console.WriteLine(jsonString);
    }
}
```

#### Deserializacja JSON do obiektu

```csharp
using System.Text.Json;

class Program
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    static void Main()
    {
        string jsonString = "{\"Name\":\"John Doe\",\"Age\":30,\"Email\":\"john.doe@example.com\"}";

        // Deserializacja JSON do obiektu
        var person = JsonSerializer.Deserialize<Person>(jsonString);
        Console.WriteLine("Deserialized Object:");
        Console.WriteLine($"Name: {person.Name}, Age: {person.Age}, Email: {person.Email}");
    }
}
```

### Serializacja i deserializacja za pomocą Newtonsoft.Json

Należy zainstalować pakiet:

```powershell
Install-Package Newtonsoft.Json
```

#### Serializacja obiektu do JSON

```csharp
using System;
using Newtonsoft.Json;

class Program
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    static void Main()
    {
        var person = new Person
        {
            Name = "Jane Smith",
            Age = 25,
            Email = "jane.smith@example.com"
        };

        // Serializacja do JSON
        string jsonString = JsonConvert.SerializeObject(person, Formatting.Indented);
        Console.WriteLine("Serialized JSON:");
        Console.WriteLine(jsonString);
    }
}
```

#### Deserializacja JSON do obiektu

```csharp
using System;
using Newtonsoft.Json;

class Program
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    static void Main()
    {
        string jsonString = "{\"Name\":\"Jane Smith\",\"Age\":25,\"Email\":\"jane.smith@example.com\"}";

        // Deserializacja JSON do obiektu
        var person = JsonConvert.DeserializeObject<Person>(jsonString);
        Console.WriteLine("Deserialized Object:");
        Console.WriteLine($"Name: {person.Name}, Age: {person.Age}, Email: {person.Email}");
    }
}
```

### Serializacja i deserializacja list obiektów

#### Serializacja listy

```csharp
using System;
using System.Collections.Generic;
using System.Text.Json;

class Program
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    static void Main()
    {
        var people = new List<Person>
        {
            new Person { Name = "Alice", Age = 28, Email = "alice@example.com" },
            new Person { Name = "Bob", Age = 35, Email = "bob@example.com" }
        };

        // Serializacja listy
        string jsonString = JsonSerializer.Serialize(people, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine("Serialized List:");
        Console.WriteLine(jsonString);
    }
}
```

#### Deserializacja listy

```csharp
using System;
using System.Collections.Generic;
using System.Text.Json;

class Program
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    static void Main()
    {
        string jsonString =
            "[{\"Name\":\"Alice\",\"Age\":28,\"Email\":\"alice@example.com\"},{\"Name\":\"Bob\",\"Age\":35,\"Email\":\"bob@example.com\"}]";

        // Deserializacja listy
        var people = JsonSerializer.Deserialize<List<Person>>(jsonString);
        Console.WriteLine("Deserialized List:");
        foreach (var person in people)
        {
            Console.WriteLine($"Name: {person.Name}, Age: {person.Age}, Email: {person.Email}");
        }
    }
}
```

### Praca na plikach JSON

Praca na plikach JSON w C# obejmuje odczyt, zapis, serializację i deserializację danych z/do plików JSON. W tym celu możemy użyć wbudowanej przestrzeni nazw `System.Text.Json` (lub `Newtonsoft.Json`, jeśli preferujemy tę bibliotekę).

#### Tworzenie pliku JSON i zapis obiektu (serializacja)

```csharp
using System;
using System.IO;
using System.Text.Json;

class Program
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    static void Main()
    {
        var person = new Person
        {
            Name = "John Doe",
            Age = 30,
            Email = "john.doe@example.com"
        };

        string filePath = "person.json";

        // Serializacja obiektu do JSON i zapis do pliku
        string jsonString = JsonSerializer.Serialize(person, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, jsonString);

        Console.WriteLine("Dane zapisane do pliku JSON.");
    }
}
```

#### Wczytanie pliku JSON i deserializacja danych

```csharp
using System;
using System.IO;
using System.Text.Json;

class Program
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    static void Main()
    {
        string filePath = "person.json";

        if (File.Exists(filePath))
        {
            // Wczytanie pliku JSON
            string jsonString = File.ReadAllText(filePath);

            // Deserializacja danych
            var person = JsonSerializer.Deserialize<Person>(jsonString);

            Console.WriteLine("Wczytano dane z pliku:");
            Console.WriteLine($"Name: {person.Name}, Age: {person.Age}, Email: {person.Email}");
        }
        else
        {
            Console.WriteLine("Plik nie istnieje.");
        }
    }
}
```

### Zapis i odczyt listy obiektów do/z pliku JSON

#### Serializacja i zapis listy obiektów

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    static void Main()
    {
        var people = new List<Person>
        {
            new Person { Name = "Alice", Age = 28, Email = "alice@example.com" },
            new Person { Name = "Bob", Age = 35, Email = "bob@example.com" }
        };

        string filePath = "people.json";

        // Serializacja listy i zapis do pliku
        string jsonString = JsonSerializer.Serialize(people, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, jsonString);

        Console.WriteLine("Lista obiektów zapisana do pliku JSON.");
    }
}
```

#### Deserializacja i odczyt listy obiektów

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    static void Main()
    {
        string filePath = "people.json";

        if (File.Exists(filePath))
        {
            // Odczyt zawartości pliku JSON
            string jsonString = File.ReadAllText(filePath);

            // Deserializacja listy obiektów
            var people = JsonSerializer.Deserialize<List<Person>>(jsonString);

            Console.WriteLine("Wczytano dane z pliku JSON:");
            foreach (var person in people)
            {
                Console.WriteLine($"Name: {person.Name}, Age: {person.Age}, Email: {person.Email}");
            }
        }
        else
        {
            Console.WriteLine("Plik nie istnieje.");
        }
    }
}
```

### Różnica między System.Text.Json a Newtonsoft.Json

- **`System.Text.Json`** — jest szybszy, wbudowany w .NET Core 3.0+ i .NET 5+. Brakuje niektórych funkcji (np. obsługa JSON typu camelCase wymaga dodatkowych ustawień).
- **`Newtonsoft.Json`** — bardziej rozbudowany, obsługuje zaawansowane funkcje, takie jak konwertery, ale jest wolniejszy w porównaniu do `System.Text.Json`.

---

## Ćwiczenie

Utwórz krótki program, który zapisze dwa pomiary, a następnie odczyta je i wyświetli. Klasę `Pomiar` umieść w pliku `Pomiar.cs`.

```csharp
public class Pomiar
{
    public int Numer { get; set; }
    public double Temperatura { get; set; }
}
```

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

string sciezka = "pomiary.json";

List<Pomiar> pomiary = new List<Pomiar>
{
    new Pomiar { Numer = 1, Temperatura = 21.5 },
    new Pomiar { Numer = 2, Temperatura = 22.0 }
};

JsonSerializerOptions opcje = new JsonSerializerOptions
{
    WriteIndented = true
};

// Zamiana listy obiektów na tekst JSON i zapis tekstu do pliku.
string jsonDoZapisu = JsonSerializer.Serialize(pomiary, opcje);
File.WriteAllText(sciezka, jsonDoZapisu);
Console.WriteLine($"Zapisano plik {Path.GetFullPath(sciezka)}");

try
{
    // Odczyt tekstu z pliku i odtworzenie listy obiektów.
    string jsonZPliku = File.ReadAllText(sciezka);
    List<Pomiar> odczytanePomiary =
        JsonSerializer.Deserialize<List<Pomiar>>(jsonZPliku)
        ?? throw new JsonException("Oczekiwano listy pomiarów.");

    foreach (Pomiar pomiar in odczytanePomiary)
    {
        Console.WriteLine($"Pomiar {pomiar.Numer}: {pomiar.Temperatura} °C");
    }
}
catch (JsonException)
{
    Console.WriteLine("Nie udało się odczytać pomiarów. Sprawdź zawartość pliku JSON.");
}
```

Uruchom program i otwórz plik pod ścieżką wyświetloną w konsoli. Następnie zakomentuj instrukcję `File.WriteAllText(...)`, usuń z pliku końcowy znak `]` i uruchom program ponownie. Zobacz, do którego bloku przejdzie wykonanie. Zakomentowanie zapisu pozwala przetestować uszkodzony plik. W przeciwnym razie pierwsza część programu odtworzyłaby poprawną zawartość przed odczytem.

---

## Zadania do samodzielnego rozwiązania

### Centrum sterowania robotami ratowniczymi

Pracuj na projekcie z laboratorium 4. Każdy nowy typ umieść w osobnym pliku. Zapis dotyczy raportów z rund. Przy kolejnym uruchomieniu aplikacja tworzy roboty z danymi początkowymi z `Program.cs`, a z pliku odtwarza historię raportów.

### Etap A. Utwórz klasę RaportRundy

W pliku `RaportRundy.cs` zdefiniuj klasę z czterema publicznymi właściwościami typu `int`, które można odczytać i ustawić.

| Właściwość | Znaczenie |
|---|---|
| `NumerRundy` | Numer kolejnej zapisanej rundy |
| `UdaneAkcje` | Liczba robotów, które wykonały akcję |
| `NieudaneProby` | Liczba robotów, które podjęły próbę bez powodzenia |
| `ZuzytaEnergia` | Suma jednostek energii zużytych przez roboty w danej rundzie |

Po pierwszej rundzie standardowego zespołu raport powinien mieć następującą postać:

```json
{
  "NumerRundy": 1,
  "UdaneAkcje": 3,
  "NieudaneProby": 0,
  "ZuzytaEnergia": 45
}
```

### Etap B. Wydziel klasę CentrumSterowania

Przenieś pętlę wykonującą rundę z `Program.cs` do klasy `CentrumSterowania`. Przekaż zespołowi centrum istniejącą `List<Robot>` przez konstruktor. Dodaj metodę `RaportRundy WykonajRunde(int numerRundy)`.

W metodzie wykonaj następujące czynności:

1. Przed wywołaniem `WykonajAkcje()` zapamiętaj wartości `Energia` i `LiczbaAkcji` danego robota.
2. Wywołaj `WykonajAkcje()` raz dla tego robota. Jeśli `LiczbaAkcji` wzrosła, zalicz udaną akcję. W przeciwnym razie zalicz nieudaną próbę.
3. Do zużycia energii w rundzie dodaj różnicę między energią przed akcją i po niej. Przyjmij, że podczas rundy roboty korzystają z reguł z Lab 4, a doładowanie odbywa się poza rundą.
4. Po zakończeniu pętli utwórz i zwróć `RaportRundy`.

### Etap C. Zdefiniuj interfejs magazynu raportów

W pliku `IMagazynRaportow.cs` zdefiniuj operacje potrzebne do przechowywania historii.

```csharp
using System.Collections.Generic;

public interface IMagazynRaportow
{
    void Zapisz(RaportRundy raport);
    List<RaportRundy> WczytajWszystkie();
}
```

Rozszerz konstruktor `CentrumSterowania` o parametr typu `IMagazynRaportow`. Zachowaj przekazany obiekt w prywatnym polu. W metodzie `WykonajRunde(...)` zapisz utworzony raport przez magazyn przed jego zwróceniem.

W `Program.cs` utwórz magazyn plikowy i przekaż go do centrum. Centrum będzie korzystało z interfejsu. W kolejnym laboratorium ten sam interfejs zaimplementuje magazyn bazodanowy.

### Etap D. Zaimplementuj MagazynRaportowJson

Klasa `MagazynRaportowJson` ma implementować `IMagazynRaportow` i przyjmować ścieżkę do pliku w konstruktorze. Do sprawdzeń użyj pliku `raporty.json`.

- `WczytajWszystkie()` odczytuje plik i deserializuje go do `List<RaportRundy>`. Jeśli plik jeszcze nie istnieje, zwraca pustą listę. Jeśli JSON jest niepoprawny albo plik zawiera `null` zamiast listy, zgłasza `JsonException`.
- `Zapisz(RaportRundy raport)` wczytuje dotychczasową historię, dodaje nowy raport za pomocą `Add()`, serializuje całą listę i zapisuje ją do pliku. Użyj `WriteIndented = true`, aby łatwo sprawdzić zawartość.
- `Program.cs` przy uruchomieniu wczytuje i wyświetla historię. Jeśli lista jest pusta, rozpoczyna od rundy 1. W przeciwnym razie zaczyna od największego numeru zapisanego raportu powiększonego o 1.

### Etap E. Obsłuż błędy w Program.cs

Umieść wczytanie historii i wykonywanie rund w bloku `try`. Zastosuj osobne bloki `catch` dla błędów, na które program ma reagować:

| Sytuacja | Oczekiwana reakcja |
|---|---|
| Pliku z raportami jeszcze nie ma | Program rozpoczyna od pustej historii. Pierwszy zapis tworzy plik. |
| Plik zawiera niepoprawny JSON | Program przechwytuje `JsonException`, wyświetla komunikat i kończy działanie przed wykonaniem kolejnej rundy. Plik zachowuje dotychczasową zawartość. |
| Wystąpił błąd wejścia lub wyjścia albo system odmówił dostępu do pliku | Program obsługuje odpowiednio `IOException` lub `UnauthorizedAccessException` i wyświetla komunikat zawierający ścieżkę do pliku. |

> **Ważne przy zapisie historii.** Jeżeli odczyt istniejącego pliku kończy się błędem, operacja `Zapisz(...)` ma zakończyć się przed zapisem. Dzięki temu uszkodzonej historii nie zastąpi nowa lista zawierająca jeden raport.

### Sprawdzenie rozwiązania

Do sprawdzenia użyj trzech robotów z laboratorium 4. Zacznij od świeżego zespołu z wartościami początkowymi i osobnego pliku testowego bez wcześniejszych raportów. Wykonaj trzy rundy bez dodatkowego robota rezerwowego i bez uzupełniania zasobów między rundami.

| Runda | Udane akcje | Nieudane próby | Zużyta energia |
|---|---|---|---|
| 1 | 3 | 0 | 45 |
| 2 | 3 | 0 | 45 |
| 3 | 1 | 2 | 10 |

Następnie sprawdź trzy scenariusze:

1. **Pierwszy zapis.** Po trzech rundach plik zawiera trzy raporty zgodne z tabelą.
2. **Ponowne uruchomienie.** Program odczytuje trzy zapisane raporty. Po wykonaniu jednej rundy świeżym zespołem w pliku pojawia się czwarty raport z numerem 4, trzema udanymi akcjami i zużyciem 45 jednostek energii.
3. **Uszkodzona historia.** Zrób kopię pliku testowego, usuń z niego końcowy znak `]` i uruchom aplikację. Sprawdź, czy zgłosiła problem i pozostawiła plik w stanie sprzed uruchomienia.

### Pytania

1. Która instrukcja zamienia listę raportów na JSON, a która zapisuje tekst do pliku?
2. Jak centrum rozpoznaje udaną akcję, skoro `WykonajAkcje()` ma typ zwracany `void`?
3. Dlaczego brak pliku przy pierwszym uruchomieniu i uszkodzony JSON wymagają różnych reakcji?
4. Dlaczego po ponownym uruchomieniu numeracja rund jest kontynuowana, choć energia robotów wraca do wartości początkowych?
5. Co trzeba będzie zmienić w `Program.cs`, żeby centrum zapisywało raporty w bazie danych?
