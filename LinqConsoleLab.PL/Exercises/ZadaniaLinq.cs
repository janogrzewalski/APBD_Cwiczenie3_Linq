using LinqConsoleLab.PL.Data;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{
    public IEnumerable<string> Zadanie01_StudenciZWarszawy()
    {
        return DaneUczelni.Studenci
            .Where(s => s.Miasto == "Warsaw")
            .Select(s => $"{s.NumerIndeksu} | {s.Imie} {s.Nazwisko} | {s.Miasto}");
    }

    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {
        return DaneUczelni.Studenci
            .Select(s => s.Email);
    }

    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        return DaneUczelni.Studenci
            .OrderBy(s => s.Nazwisko)
            .ThenBy(s => s.Imie)
            .Select(s => $"{s.NumerIndeksu} | {s.Imie} {s.Nazwisko}");
    }

    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        var przedmiot = DaneUczelni.Przedmioty
            .FirstOrDefault(p => p.Kategoria == "Analytics");

        if (przedmiot is null)
        {
            return ["Nie znaleziono przedmiotu z kategorii Analytics."];
        }

        return [$"{przedmiot.Nazwa} | start: {przedmiot.DataStartu:yyyy-MM-dd}"];
    }

    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        var istnieje = DaneUczelni.Zapisy.Any(z => !z.CzyAktywny);
        return [$"Czy istnieje nieaktywny zapis: {(istnieje ? "Tak" : "Nie")}"];
    }

    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        var wszyscyMajaKatedre = DaneUczelni.Prowadzacy
            .All(p => !string.IsNullOrWhiteSpace(p.Katedra));

        return [$"Czy wszyscy prowadzący mają katedrę: {(wszyscyMajaKatedre ? "Tak" : "Nie")}"];
    }

    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        var liczba = DaneUczelni.Zapisy.Count(z => z.CzyAktywny);
        return [$"Liczba aktywnych zapisów: {liczba}"];
    }

    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        return DaneUczelni.Studenci
            .Select(s => s.Miasto)
            .Distinct()
            .OrderBy(miasto => miasto);
    }

    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        return DaneUczelni.Zapisy
            .OrderByDescending(z => z.DataZapisu)
            .Take(3)
            .Select(z => $"{z.DataZapisu:yyyy-MM-dd} | studentId: {z.StudentId} | przedmiotId: {z.PrzedmiotId}");
    }

    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        const int rozmiarStrony = 2;
        const int numerStrony = 2;

        return DaneUczelni.Przedmioty
            .OrderBy(p => p.Nazwa)
            .Skip((numerStrony - 1) * rozmiarStrony)
            .Take(rozmiarStrony)
            .Select(p => $"{p.Nazwa} | {p.Kategoria}");
    }

    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy,
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => $"{student.Imie} {student.Nazwisko} | data zapisu: {zapis.DataZapisu:yyyy-MM-dd}");
    }

    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        return DaneUczelni.Studenci
            .SelectMany(
                student => DaneUczelni.Zapisy.Where(z => z.StudentId == student.Id),
                (student, zapis) => new { student, zapis })
            .Join(
                DaneUczelni.Przedmioty,
                x => x.zapis.PrzedmiotId,
                przedmiot => przedmiot.Id,
                (x, przedmiot) => $"{x.student.Imie} {x.student.Nazwisko} | {przedmiot.Nazwa}");
    }

    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        return DaneUczelni.Zapisy
            .Join(
                DaneUczelni.Przedmioty,
                zapis => zapis.PrzedmiotId,
                przedmiot => przedmiot.Id,
                (zapis, przedmiot) => new { zapis, przedmiot })
            .GroupBy(x => x.przedmiot.Nazwa)
            .OrderBy(g => g.Key)
            .Select(g => $"{g.Key} | liczba zapisów: {g.Count()}");
    }

    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Where(z => z.OcenaKoncowa.HasValue)
            .Join(
                DaneUczelni.Przedmioty,
                zapis => zapis.PrzedmiotId,
                przedmiot => przedmiot.Id,
                (zapis, przedmiot) => new { zapis, przedmiot })
            .GroupBy(x => x.przedmiot.Nazwa)
            .OrderBy(g => g.Key)
            .Select(g => $"{g.Key} | średnia: {g.Average(x => x.zapis.OcenaKoncowa!.Value):0.00}");
    }

    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(
                DaneUczelni.Przedmioty,
                prowadzacy => prowadzacy.Id,
                przedmiot => przedmiot.ProwadzacyId,
                (prowadzacy, przedmioty) => new { prowadzacy, liczba = przedmioty.Count() })
            .OrderBy(x => x.prowadzacy.Nazwisko)
            .ThenBy(x => x.prowadzacy.Imie)
            .Select(x => $"{x.prowadzacy.Imie} {x.prowadzacy.Nazwisko} | liczba przedmiotów: {x.liczba}");
    }

    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy.Where(z => z.OcenaKoncowa.HasValue),
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => new { student, zapis })
            .GroupBy(x => new { x.student.Imie, x.student.Nazwisko })
            .OrderBy(g => g.Key.Nazwisko)
            .ThenBy(g => g.Key.Imie)
            .Select(g => $"{g.Key.Imie} {g.Key.Nazwisko} | najwyższa ocena: {g.Max(x => x.zapis.OcenaKoncowa!.Value):0.00}");
    }

    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy.Where(z => z.CzyAktywny),
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => new { student, zapis })
            .GroupBy(x => new { x.student.Imie, x.student.Nazwisko })
            .Where(g => g.Count() > 1)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key.Nazwisko)
            .Select(g => $"{g.Key.Imie} {g.Key.Nazwisko} | aktywne przedmioty: {g.Count()}");
    }

    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
        return DaneUczelni.Przedmioty
            .Where(p => p.DataStartu.Year == 2026 && p.DataStartu.Month == 4)
            .GroupJoin(
                DaneUczelni.Zapisy,
                przedmiot => przedmiot.Id,
                zapis => zapis.PrzedmiotId,
                (przedmiot, zapisy) => new { przedmiot, zapisy })
            .Where(x => x.zapisy.Any() && x.zapisy.All(z => !z.OcenaKoncowa.HasValue))
            .Select(x => $"{x.przedmiot.Nazwa} | start: {x.przedmiot.DataStartu:yyyy-MM-dd}");
    }

    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
    {
        return DaneUczelni.Prowadzacy
            .Select(prowadzacy => new
            {
                prowadzacy,
                oceny = DaneUczelni.Przedmioty
                    .Where(p => p.ProwadzacyId == prowadzacy.Id)
                    .SelectMany(p => DaneUczelni.Zapisy.Where(z => z.PrzedmiotId == p.Id))
                    .Where(z => z.OcenaKoncowa.HasValue)
                    .Select(z => z.OcenaKoncowa!.Value)
                    .ToList()
            })
            .OrderBy(x => x.prowadzacy.Nazwisko)
            .ThenBy(x => x.prowadzacy.Imie)
            .Select(x => x.oceny.Count == 0
                ? $"{x.prowadzacy.Imie} {x.prowadzacy.Nazwisko} | średnia: brak ocen"
                : $"{x.prowadzacy.Imie} {x.prowadzacy.Nazwisko} | średnia: {x.oceny.Average():0.00}");
    }

    public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy.Where(z => z.CzyAktywny),
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => new { student.Miasto, zapis })
            .GroupBy(x => x.Miasto)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .Select(g => $"{g.Key} | aktywne zapisy: {g.Count()}");
    }

    private static NotImplementedException Niezaimplementowano(string nazwaMetody)
    {
        return new NotImplementedException(
            $"Uzupełnij metodę {nazwaMetody} w pliku Exercises/ZadaniaLinq.cs i uruchom polecenie ponownie.");
    }
}
