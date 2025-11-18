using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public class nominativi
{
    private readonly List<string> _studenti;
    private readonly Random _rnd = new Random();

    public Nominativi(IEnumerable<string> studenti)
    {
        _studenti = studenti.ToList();
    }

    /// <summary>
    /// Restituisce fino a 3 studenti filtrati secondo la regex ottenuta dalla stringa di input.
    /// </summary>
    public List<string> EstraiStudenti(string input)
    {
        string regex;
        List<string> filtrati = FiltraStudenti(input, out regex);

        Console.WriteLine($"Regex usata: {regex}");

        return filtrati
            .OrderBy(s => _rnd.Next())
            .Take(3)
            .ToList();
    }

    /// <summary>
    /// Applica le 3 priorità di selezione della regex.
    /// </summary>
    private List<string> FiltraStudenti(string input, out string regexUsata)
    {
        List<string> result;

        // 1️⃣ PRIORITÀ 1: Atomo (sottostringa esatta)
        string atom = Regex.Escape(input);
        result = _studenti
            .Where(s => Regex.IsMatch(s, atom, RegexOptions.IgnoreCase))
            .ToList();

        if (result.Count > 0)
        {
            regexUsata = $"[1 - atomo] {atom}";
            return result;
        }

        // 2️⃣ PRIORITÀ 2: Gruppo (OR di tutti i caratteri)
        string group = "(" + string.Join("|", input.ToCharArray()) + ")";
        result = _studenti
            .Where(s => Regex.IsMatch(s, group, RegexOptions.IgnoreCase))
            .ToList();

        if (result.Count > 0)
        {
            regexUsata = $"[2 - gruppo] {group}";
            return result;
        }

        // 3️⃣ PRIORITÀ 3: Range min-max (A-Z, a-z e spazio)
        char min = input.ToLower().Min();
        char max = input.ToLower().Max();

        string range = $"[{min}-{max}{char.ToUpper(min)}-{char.ToUpper(max)} ]";

        result = _studenti
            .Where(s => Regex.IsMatch(s, range))
            .ToList();

        regexUsata = $"[3 - range] {range}";
        return result;
    }
}
