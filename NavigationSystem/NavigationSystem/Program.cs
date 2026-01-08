using NavigationSystem;

// Vytvoření struktury menu pomocí Composite patternu

// Hlavní menu (kořen)
var hlavniMenu = new Podmenu("Hlavní menu");

// Podmenu Soubor
var menuSoubor = new Podmenu("Soubor");
menuSoubor.Pridej(new PolozkaAkce("Nový", () => Console.WriteLine("Vytvářím nový soubor...")));
menuSoubor.Pridej(new PolozkaAkce("Otevřít", () => Console.WriteLine("Otevírám soubor...")));
menuSoubor.Pridej(new PolozkaAkce("Uložit", () => Console.WriteLine("Ukládám soubor...")));

// Vnořené podmenu Export (v Soubor)
var menuExport = new Podmenu("Export");
menuExport.Pridej(new PolozkaAkce("Export jako PDF", () => Console.WriteLine("Exportuji do PDF...")));
menuExport.Pridej(new PolozkaAkce("Export jako HTML", () => Console.WriteLine("Exportuji do HTML...")));
menuExport.Pridej(new PolozkaAkce("Export jako TXT", () => Console.WriteLine("Exportuji do TXT...")));
menuSoubor.Pridej(menuExport);

// Podmenu Úpravy
var menuUpravy = new Podmenu("Úpravy");
menuUpravy.Pridej(new PolozkaAkce("Zpět", () => Console.WriteLine("Vracím změny...")));
menuUpravy.Pridej(new PolozkaAkce("Kopírovat", () => Console.WriteLine("Kopíruji do schránky...")));
menuUpravy.Pridej(new PolozkaAkce("Vložit", () => Console.WriteLine("Vkládám ze schránky...")));

// Podmenu Nastavení s dalším vnořením
var menuNastaveni = new Podmenu("Nastavení");

var menuVzhled = new Podmenu("Vzhled");
menuVzhled.Pridej(new PolozkaAkce("Tmavý režim", () => Console.WriteLine("Přepínám na tmavý režim...")));
menuVzhled.Pridej(new PolozkaAkce("Světlý režim", () => Console.WriteLine("Přepínám na světlý režim...")));

var menuJazyk = new Podmenu("Jazyk");
menuJazyk.Pridej(new PolozkaAkce("Čeština", () => Console.WriteLine("Nastavuji češtinu...")));
menuJazyk.Pridej(new PolozkaAkce("Angličtina", () => Console.WriteLine("Nastavuji angličtinu...")));

menuNastaveni.Pridej(menuVzhled);
menuNastaveni.Pridej(menuJazyk);
menuNastaveni.Pridej(new PolozkaAkce("Obnovit výchozí", () => Console.WriteLine("Obnovuji výchozí nastavení...")));

// Přidání podmenu do hlavního menu
hlavniMenu.Pridej(menuSoubor);
hlavniMenu.Pridej(menuUpravy);
hlavniMenu.Pridej(menuNastaveni);
hlavniMenu.Pridej(new PolozkaAkce("Nápověda", () => Console.WriteLine("Zobrazuji nápovědu...")));
hlavniMenu.Pridej(new PolozkaAkce("Konec", () => Console.WriteLine("Ukončuji aplikaci...")));

// Zobrazení celého menu jedním voláním Zobraz()
Console.WriteLine("=== STRUKTURA MENU (Composite Pattern) ===\n");
hlavniMenu.Zobraz();

Console.WriteLine("\n=== INTERAKTIVNÍ NAVIGACE ===");
hlavniMenu.Vyber();
