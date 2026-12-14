using KaracsonyApp;

List<Ajandek> ajandekok = [];

foreach (string line in File.ReadAllLines("ajandekok.txt").Skip(1))
{
    string[] adatok = line.Split('|');

    ajandekok.Add(new Ajandek(
        adatok[0],
        adatok[1],
        adatok[2],
        adatok[3],
        int.Parse(adatok[4]),
        int.Parse(adatok[5]),
        bool.Parse(adatok[6])
    ));
}

Console.WriteLine($"Beolvasott ajándékok száma: {ajandekok.Count} db");

Console.WriteLine("\n1. Szűrés és egyedi értékek:");
Console.WriteLine($"Becsomagolt, legfeljebb 1000 grammos ajándékok: {ajandekok.Count(a => a.Becsomagolva && a.SulyGramm <= 1000)} db");
string kategoriak = string.Join(", ", ajandekok.Select(a => a.Kategoria).Distinct());
Console.WriteLine($"Előforduló kategóriák: {kategoriak}");

Console.WriteLine("\n2. Top 3 legértékesebb karácsonyi ajándék:");
foreach (Ajandek ajandek in ajandekok.OrderByDescending(a => a.GyartasiKoltsegEur).Take(3))
{
    Console.WriteLine(ajandek);
}

Console.WriteLine("\n3. Aggregációs statisztikák:");
Console.WriteLine($"Ajándékok összsúlya: {ajandekok.Sum(a => a.SulyGramm)} g");
Console.WriteLine($"Átlagos gyártási költség: {Math.Round(ajandekok.Average(a => a.GyartasiKoltsegEur), 1)} EUR");
Console.WriteLine($"Legnagyobb súly: {ajandekok.Max(a => a.SulyGramm)} g");
Console.WriteLine($"Legkisebb súly: {ajandekok.Min(a => a.SulyGramm)} g");

Console.WriteLine("\n4. Elemkeresés és szélsőértékek:");
Ajandek? legdragabb = ajandekok.MaxBy(a => a.GyartasiKoltsegEur);
if (legdragabb != null)
{
    Console.WriteLine($"Legdrágább ajándék: {legdragabb.Kod} - {legdragabb.AjandekNev} ({legdragabb.GyartasiKoltsegEur} EUR)");
}

Ajandek? legkonnyebb = ajandekok.MinBy(a => a.SulyGramm);
if (legkonnyebb != null)
{
    Console.WriteLine($"Legkönnyebb ajándék: {legkonnyebb.Kod} - {legkonnyebb.AjandekNev} ({legkonnyebb.SulyGramm} g)");
}

Ajandek? ajandek105 = ajandekok.FirstOrDefault(a => a.Kod == "AJ-105");
if (ajandek105 != null)
{
    Console.WriteLine($"AJ-105 kódú ajándék: {ajandek105.AjandekNev} ({ajandek105.Kategoria} - {ajandek105.Muhely})");
}

Ajandek? becsomagolatlanElektronika = ajandekok.FirstOrDefault(a => a.Kategoria == "Elektronika" && !a.Becsomagolva);
if (becsomagolatlanElektronika != null)
{
    Console.WriteLine($"Első becsomagolatlan elektronikai ajándék: {becsomagolatlanElektronika.Kod} - {becsomagolatlanElektronika.AjandekNev}");
}

Console.WriteLine("\n5. Logikai vizsgálatok:");
Console.WriteLine($"Van 2000 gramm feletti ajándék: {(ajandekok.Any(a => a.SulyGramm > 2000) ? "Igen" : "Nem")}");
Console.WriteLine($"Minden ajándék költsége legalább 10 EUR: {(ajandekok.All(a => a.GyartasiKoltsegEur >= 10) ? "Igen" : "Nem")}");
List<string> muhelyek = ajandekok.Select(a => a.Muhely).Distinct().ToList();
Console.WriteLine($"Szerepel a Jegpalota-muhely: {(muhelyek.Contains("Jegpalota-muhely") ? "Szerepel" : "Nem szerepel")}");

Console.WriteLine("\n6. Műhelyenkénti összesítés:");
foreach (var csoport in ajandekok.GroupBy(a => a.Muhely))
{
    Console.WriteLine($"- {csoport.Key}: {csoport.Count()} db ajándék | Összköltség: {csoport.Sum(a => a.GyartasiKoltsegEur)} EUR");
}

IEnumerable<string> becsomagoltAjandekok = ajandekok
    .Where(a => a.Becsomagolva)
    .OrderBy(a => a.AjandekNev)
    .Select(a => $"{a.Kod};{a.AjandekNev};{a.Kategoria};{a.SulyGramm};{a.GyartasiKoltsegEur}");

File.WriteAllLines("szanra_kesz_ajandekok.txt", becsomagoltAjandekok);
Console.WriteLine("\nA szanra_kesz_ajandekok.txt fájl sikeresen elkészült.");
