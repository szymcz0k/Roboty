public class RobotPatrolowy : Robot
{
    public RobotPatrolowy(string nazwa, int energiaPoczatkowa)
        : base(nazwa, energiaPoczatkowa)
    {
    }

    public override void WykonajAkcje()
    {
        if (SprobujWykonacAkcje(10))
        {
            Console.WriteLine($"{Nazwa}: patroluję teren.");
        }
        else
        {
            Console.WriteLine($"{Nazwa}: brak energii na patrol.");
        }
    }
}
