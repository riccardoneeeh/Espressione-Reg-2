using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        // Lista dei nominativi
        List<string> studenti = new List<string>()
        {
            "Riccardo Santoni",
            "Matteo Salvini",
            "Claudio Nucilli",
            "luca Cavazzi",
            "Emma Malpassi",
            "Eric Perughini",
            "Christian Lunadei",
            "Alex Cellia",
            "Stella Viola"
        };

        Console.Write("Inserisci la stringa di filtro: ");
        string input = Console.ReadLine() ?? "";

        List<string> filtrati = FiltraStudenti(studenti, input);

        Console.WriteLine("\nNominativi filtrati:");
        filtrati.ForEach(Console.WriteLine);

        // Estrazione randomica di massimo 3 nominativi
        List<string> estratti = EstraiRandom(filtrati, 3);

        Console.WriteLine("\nNominativi estratti:");
        estratti.ForEach(Console.WriteLine);
    }

    /// <summary>
    /// Genera la regex secondo le 3 priorità richieste e filtra i nominativi.
    /// </summary>
    static List<string> FiltraStudenti(List<string> studenti, string input)
    {
        List<string> result;

        // PRIORITÀ 1: match come sottostringa esatta
        string regex1 = Regex.Escape(input);
        result = studenti.Where(s => Regex.IsMatch(s, regex1, RegexOptions.IgnoreCase)).ToList();
        if (result.Count > 0) return result;

        // PRIORITÀ 2: match come gruppo di caratteri (es.: "ciao" → c|i|a|o)
        string group = string.Join("|", input.ToCharArray());
        string regex2 = $"({group})";
        result = studenti.Where(s => Regex.IsMatch(s, regex2, RegexOptions.IgnoreCase)).ToList();
        if (result.Count > 0) return result;

        // PRIORITÀ 3: range dal min al max + spazio
        char min = input.ToLower().Min();
        char max = input.ToLower().Max();

        string regex3 = $"[{min}-{max}A-{char.ToUpper(max)} ]";

        result = studenti.Where(s => Regex.IsMatch(s, regex3)).ToList();

        return result;
    }

    /// <summary>
    /// Estrae n elementi random da una lista.
    /// </summary>
    static List<string> EstraiRandom(List<string> lista, int n)
    {
        Random rnd = new Random();
        return lista.OrderBy(x => rnd.Next()).Take(n).ToList();
    }
}
