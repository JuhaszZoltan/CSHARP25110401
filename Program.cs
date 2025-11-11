using System.Text;

List<Versenyzo> versenyzok = [];
const int IndulokSzama = 691;

using StreamReader sr = new("..\\..\\..\\resources\\bukkm2019.txt", Encoding.UTF8);
_ = sr.ReadLine();
while (!sr.EndOfStream) versenyzok.Add(new(sr.ReadLine()));

Console.WriteLine($"4f.: a versenytávot nem teljesítők: " +
    $"{100 - (versenyzok.Count / (float)IndulokSzama * 100):0.000}%");

int f5 = versenyzok
    .Count(v => v.Versenytav == "Rövid" && v.Kategoria[^1] == 'n');
Console.WriteLine($"5f.: a rövid távon versenyző női versenyzők száma: {f5} fő");

bool f6 = versenyzok.Any(v => v.Ido.TotalHours > 6);
Console.WriteLine($"6f.: {(f6 ? "volt" : "nem volt")} " +
    $"olyan versenyző, aki 6 óránál többet töltött a pályán");

var f7 = versenyzok
    .Where(v => v.Rajtszam[0] == 'R' && v.Kategoria == "ff")
    .MinBy(v => v.Ido);

Console.WriteLine($"7f.: a felnőtt férfiak között a rövid távú verseny győztese:\n{f7}");

var f8 = versenyzok
    .Where(v => v.Kategoria[^1] == 'f')
    .GroupBy(v => v.Kategoria)
    .OrderBy(g => g.Key);

Console.WriteLine("8f.: férfi indulók száma kategóriámkét:");
foreach (var g in f8) Console.WriteLine($"\t{g.Key, -4} - {g.Count(), 3} fő");