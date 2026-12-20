using System.Text.Json;

public class MagazynRaportowJson : IMagazynRaportow
{
    private string sciezka;

    public MagazynRaportowJson(string sciezka)
    {
        this.sciezka = sciezka;
    }

    public List<RaportRundy> WczytajWszystkie()
    {
        if (!File.Exists(sciezka))
        {
            return new List<RaportRundy>();
        }

        string json = File.ReadAllText(sciezka);
        List<RaportRundy>? raporty = JsonSerializer.Deserialize<List<RaportRundy>>(json);

        if (raporty == null)
        {
            throw new JsonException("Plik nie zawiera listy raportów.");
        }

        return raporty;
    }

    public void Zapisz(RaportRundy raport)
    {
        // Jeśli odczyt się nie uda, wyjątek przerwie metodę przed zapisem
        List<RaportRundy> raporty = WczytajWszystkie();
        raporty.Add(raport);

        JsonSerializerOptions opcje = new JsonSerializerOptions();
        opcje.WriteIndented = true;

        string json = JsonSerializer.Serialize(raporty, opcje);
        File.WriteAllText(sciezka, json);
    }
}
