namespace NavigationSystem;

/// <summary>
/// Společné rozhraní pro všechny položky menu (Component v Composite patternu)
/// </summary>
public interface IPolozkaMenu
{
    string Nazev { get; }
    
    /// <summary>
    /// Zobrazí položku s danou úrovní odsazení
    /// </summary>
    void Zobraz(int uroven = 0);
    
    /// <summary>
    /// Provede akci nebo zobrazí podmenu
    /// </summary>
    void Vyber();
}
