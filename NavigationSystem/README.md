# Navigační systém menu - Composite Pattern

## Popis
Konzolová aplikace demonstrující návrhový vzor **Composite** pro vytvoření hierarchického menu systému s libovolnou hloubkou vnořen.

## Použitý návrhový vzor

**Composite** - strukturální vzor, který umožňuje skládat objekty do stromových struktur a pracovat s nimi jednotným způsobem.

### Struktura

```
IPolozkaMenu (Component)
├── PolozkaAkce (Leaf) - položka provádějící akci
└── Podmenu (Composite) - obsahuje další položky
```

## Jak to funguje

1. **Společné rozhraní** `IPolozkaMenu` definuje metody `Zobraz()` a `Vyber()`
2. **PolozkaAkce** (list) - při zavolání `Zobraz()` vypíše svůj název, při `Vyber()` provede akci
3. **Podmenu** (composite) - při `Zobraz()` vypíše sebe a rekurzivně zavolá `Zobraz()` na všechny potomky

Klíčová výhoda: Jediné volání `Zobraz()` na kořenový prvek vykreslí celou stromovou strukturu bez podmínek `if`/`switch` pro zjišťování typů.

## Spuštění

```bash
cd NavigationSystem/NavigationSystem
dotnet run
```

## Ukázka výstupu

```
+ Hlavní menu
  + Soubor
    - Nový
    - Otevřít
    + Export
      - Export jako PDF
      - Export jako HTML
  + Nastavení
    + Vzhled
      - Tmavý režim
      - Světlý režim
  - Konec
```

## Technologie

- C# / .NET
- Návrhový vzor Composite
