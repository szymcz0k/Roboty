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

for (int numer = 1; numer <= 3; numer++)
{
    Console.WriteLine($"Runda {numer}:");
    centrum.WykonajRunde(numer);
}
