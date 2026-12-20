public class ZbiornikWody : IUzupelnialnyWoda
{
    public int ZapasWody { get; private set; }

    public ZbiornikWody(int zapasWody)
    {
        if (zapasWody < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(zapasWody),
                "Zapas wody nie może być ujemny.");
        }

        ZapasWody = zapasWody;
    }

    public void UzupelnijWode(int litry)
    {
        if (litry < 1 || litry > 20)
        {
            throw new ArgumentOutOfRangeException(
                nameof(litry),
                "Można uzupełnić od 1 do 20 litrów.");
        }

        ZapasWody = ZapasWody + litry;
    }
}
