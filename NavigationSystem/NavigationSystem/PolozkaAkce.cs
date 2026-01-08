namespace NavigationSystem;

/// <summary>
/// List v Composite patternu - položka menu, která provede akci
/// </summary>
public class PolozkaAkce : IPolozkaMenu
{
    public string Nazev { get; }
    private readonly Action _akce;

    public PolozkaAkce(string nazev, Action akce)
    {
        Nazev = nazev;
        _akce = akce;
    }

    public void Zobraz(int uroven = 0)
    {
        string odsazeni = new string(' ', uroven * 2);
        Console.WriteLine($"{odsazeni}- {Nazev}");
    }

    public void Vyber()
    {
        Console.WriteLine($"Spouštím: {Nazev}");
        _akce();
    }
}
