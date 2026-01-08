namespace NavigationSystem;

/// <summary>
/// Composite v Composite patternu - obsahuje seznam dalších položek
/// </summary>
public class Podmenu : IPolozkaMenu
{
    public string Nazev { get; }
    private readonly List<IPolozkaMenu> _polozky = new();

    public Podmenu(string nazev)
    {
        Nazev = nazev;
    }

    public void Pridej(IPolozkaMenu polozka)
    {
        _polozky.Add(polozka);
    }

    public void Odeber(IPolozkaMenu polozka)
    {
        _polozky.Remove(polozka);
    }

    public void Zobraz(int uroven = 0)
    {
        string odsazeni = new string(' ', uroven * 2);
        Console.WriteLine($"{odsazeni}+ {Nazev}");
        
        // Rekurzivně zobrazí všechny podřízené položky
        // Díky polymorfismu nepotřebujeme if/switch - každá položka ví, jak se zobrazit
        foreach (var polozka in _polozky)
        {
            polozka.Zobraz(uroven + 1);
        }
    }

    public void Vyber()
    {
        Console.WriteLine($"\n=== {Nazev} ===");
        for (int i = 0; i < _polozky.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_polozky[i].Nazev}");
        }
        
        Console.Write("Vyberte možnost: ");
        if (int.TryParse(Console.ReadLine(), out int volba) && volba > 0 && volba <= _polozky.Count)
        {
            _polozky[volba - 1].Vyber();
        }
        else
        {
            Console.WriteLine("Neplatná volba!");
        }
    }
}
