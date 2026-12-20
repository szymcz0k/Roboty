public class CentrumSterowania
{
    private List<Robot> zespol;
    private IMagazynRaportow magazyn;

    public CentrumSterowania(List<Robot> zespol, IMagazynRaportow magazyn)
    {
        this.zespol = zespol;
        this.magazyn = magazyn;
    }

    public RaportRundy WykonajRunde(int numerRundy)
    {
        int udaneAkcje = 0;
        int nieudaneProby = 0;
        int zuzytaEnergia = 0;

        foreach (Robot robot in zespol)
        {
            int energiaPrzed = robot.Energia;
            int akcjePrzed = robot.LiczbaAkcji;

            robot.WykonajAkcje();

            if (robot.LiczbaAkcji > akcjePrzed)
            {
                udaneAkcje++;
            }
            else
            {
                nieudaneProby++;
            }

            zuzytaEnergia = zuzytaEnergia + (energiaPrzed - robot.Energia);
        }

        RaportRundy raport = new RaportRundy();
        raport.NumerRundy = numerRundy;
        raport.UdaneAkcje = udaneAkcje;
        raport.NieudaneProby = nieudaneProby;
        raport.ZuzytaEnergia = zuzytaEnergia;

        magazyn.Zapisz(raport);

        return raport;
    }
}
