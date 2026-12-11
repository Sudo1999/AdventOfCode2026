// Puzzles.Core, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// Puzzles.Core.Day8_WordPass
namespace Puzzles.Core;

using System.Diagnostics;
using System.Text;

public class Day8_WordPass : IPuzzle    // Mot de passe
{
    public string Nom => GetType().Name;

    public async Task ResoudreAsync(IPuzzleIO io)
    {
        string seed = "qkbfmvhp";
        int passwordStart = 1453;
        int passwordLength = 16;

        int round = 0;
        string passwordString = seed;
        while (passwordString.Length < (passwordStart + passwordLength))
        {
            round++;
            string append = passwordString.Substring(round - 1, round);
            char[] chararray = append.ToCharArray();
            Array.Reverse(chararray);
            append = string.Concat(chararray);

            StringBuilder builder = new StringBuilder();
            builder.Append(passwordString);
            builder.Append(append);
            passwordString = builder.ToString();
        }

        // Deuxième étoile
        // Solution élaborée par Gemini, insoluble sans fonction mathématique

        round = 0;
        string longPassString = seed;
        long longPassStart = 100000000000000L + passwordStart;

        char GetCharAt(long index, string seedString)
        {
            long seedLength = seedString.Length;

            // Tant que l'index demandé n'est pas contenu dans la chaîne de départ (seed),
            // on remonte mathématiquement au caractère source qui l'a généré.
            while (index >= seedLength)
            {
                long pos = index - seedLength;

                // Recherche du numéro du tour (round r) qui a produit cette position
                long r = (long)((Math.Sqrt(1.0 + 8.0 * pos) - 1.0) / 2.0) + 1;

                // Sécurité contre les imprécisions de virgule flottante sur les très grands nombres
                while ((r - 1) * r / 2 > pos) r--;
                while (r * (r + 1) / 2 <= pos) r++;

                // Calcul de la position relative dans le bloc ajouté lors de ce tour
                long offset = pos - (r - 1) * r / 2;

                // Le caractère à la position offset du bloc provient de l'index (r - 1) + (r - 1 - offset)
                index = (2 * r) - 2 - offset;
            }

            return seedString[(int)index];
        }

        Stopwatch chrono = Stopwatch.StartNew();
        char[] result = new char[passwordLength];

        for (int i = 0; i < passwordLength; i++)
        {
            result[i] = GetCharAt(longPassStart - 1 + i, longPassString);
        }
        chrono.Stop();
        Console.WriteLine($"Temps écoulé : {chrono.Elapsed.TotalMilliseconds:0.000} ms");

        string password = passwordString.Substring(passwordStart - 1, passwordLength);
        Console.WriteLine("Le résultat de la première étoile est " + password);

        string correctPassword = new string(result);
        Console.WriteLine("Le résultat de la seconde étoile est " + correctPassword);
    }
}
