// Puzzles.Core, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// Puzzles.Core.Day4_PerilousPier
namespace Puzzles.Core;

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Day4_PerilousPier : IPuzzle    // Jetée périlleuse
{
    public string Nom => GetType().Name;
    public string inputFile => Nom + ".txt";
    //public string inputFile => Nom + "_Test.txt";

    public async Task ResoudreAsync(IPuzzleIO io)
    {
        string inputPath = Path.Combine(AppContext.BaseDirectory, "Puzzles", "Inputs", inputFile);
        char[] colorsArray = new char[6] { 'r', 'o', 'y', 'g', 'b', 'v' };
        int minimalcost = 0;

        StringBuilder builder = new StringBuilder();
        int maxLineLength = 0, maxAllcolorsCount = 0, maxSinglecolorsCount = 0, maxDuplicatesCount = 0;
        foreach (string line in File.ReadLines(inputPath))
        {
            int lineLength = line.Length;
            string instruction = string.Empty;
            builder.Append(line);

            List<char> allcolors = line.Where(c => c != '?').ToList();
            HashSet<char> singlecolors = line.Where(c => c != '?').ToHashSet();
            int duplicatesCount = allcolors.Count - singlecolors.Count;
            maxLineLength = line.Length > maxLineLength ? line.Length : maxLineLength;  // Taille maximale = 8
            maxAllcolorsCount = allcolors.Count > maxAllcolorsCount ? allcolors.Count : maxAllcolorsCount;  // Caractères de couleur = 7
            maxSinglecolorsCount = singlecolors.Count > maxSinglecolorsCount ? singlecolors.Count : maxSinglecolorsCount;   // Couleurs différentes = 5
            maxDuplicatesCount = duplicatesCount > maxDuplicatesCount ? duplicatesCount : maxDuplicatesCount;   // Couleurs dupliquées = 3

            List<(char, int)> colorsmapping;
            bool notwice;
            bool allconsecutive;

            int singlecount = singlecolors.Count;
            switch (singlecount)
            {
                case 0:
                    instruction = Random.Shared.GetItems(colorsArray, 1)[0].ToString();
                    //Console.WriteLine("Line = " + line + ", instruction = " + instruction);
                    minimalcost++;
                    break;

                case 1:
                    instruction = singlecolors.First().ToString();
                    //Console.WriteLine("Line = " + line + ", instruction = " + instruction);
                    minimalcost++;
                    break;

                case >= 2:
                    colorsmapping = new List<(char, int)>();
                    for (int i = 0; i < line.Length; i++)
                    {
                        if (singlecolors.Contains(line[i]))
                            colorsmapping.Add((line[i], i));
                    }
                    notwice = (singlecount == colorsmapping.Count);

                    allconsecutive = true;
                    for (int i = 0; i < colorsmapping.Count - 1; i++)
                    {
                        int dist = colorsmapping[i + 1].Item2 - colorsmapping[i].Item2;
                        if (dist > 1)
                        {
                            allconsecutive = false;
                        }
                    }

                    int costtoadd = ProcessAllCombinaisons(allconsecutive);
                    minimalcost += costtoadd;
                    break;

                default:
                    break;
            }

            int ProcessAllCombinaisons(bool allconsecutive)
            {
                bool validity = false;
                string valid = string.Empty;
                instruction = string.Concat(singlecolors);

                (validity, valid) = TestAllStart(colorsmapping, lineLength, instruction);

                if (!validity)
                    (validity, valid) = TestAllSortOrder(colorsmapping, lineLength, instruction);

                if (!validity)
                    (validity, valid) = TestOptionalStrings(colorsmapping, lineLength, instruction, allconsecutive);

                //Console.WriteLine($"Line = {line}, instruction {validity}{(valid == string.Empty ? "" : " = " + valid)}");
                return valid.Length;
            }

            (bool, string) TestOptionalStrings(List<(char, int)> colorsmapping, int lineLength, string instruction, bool allconsecutive)
            {
                bool validity = false;
                string valid = string.Empty;
                string currentstring = string.Empty;
                List<string> optionalStrings = new List<string>();
                optionalStrings.Add(instruction);

                int addition = 0;
                int limite = allconsecutive ? duplicatesCount : lineLength;
                while (addition <= limite)
                {
                    List<string> transitList = new List<string>();
                    foreach (char color in singlecolors)
                    {
                        foreach (string optionalString in optionalStrings)
                        {
                            currentstring = string.Concat(optionalString, color);
                            (validity, valid) = TestAllStart(colorsmapping, lineLength, currentstring);

                            if (!validity)
                                (validity, valid) = TestAllSortOrder(colorsmapping, lineLength, currentstring);

                            if (validity)
                                return (validity, valid);

                            transitList.Add(currentstring);
                        }
                    }
                    optionalStrings = new List<string>(transitList);
                    addition++;
                }

                return (validity, string.Empty);
            }
        }


        //// Seconde étoile
        //// Recherche de la plus petite période d'une chaîne par concordance de modulo, fournie par Gemini

        string barcode = builder.ToString();
        int barcodeLength = barcode.Length;
        int barcodecost = barcodeLength;

        string barcodepattern = string.Empty;
        HashSet<char> barcodecolors = barcode.Where(c => c != '?').ToHashSet();
        for (int L = barcodecolors.Count; L <= barcodeLength; L++)
        {
            bool isValid = true;
            char?[] pattern = new char?[L];

            for (int i = 0; i < barcodeLength; i++)
            {
                char c = barcode[i];
                if (c == '?')
                    continue;

                int modulo = i % L;
                if (pattern[modulo] == null)
                    pattern[modulo] = c;

                else if (pattern[modulo] != c)
                {
                    isValid = false;
                    break;
                }
            }

            if (isValid)
            {
                barcodepattern = new string(pattern.Select(c => c ?? Random.Shared.GetItems(barcodecolors.ToArray(), 1)[0]).ToArray());
                barcodecost = L;
                break;
            }
        }


        //// Résultats

        Console.WriteLine();
        Console.WriteLine("La taille maximale d'une ligne est de " + maxLineLength);
        Console.WriteLine("Le nombre maximal de caractères de couleur dans une ligne est de " + maxAllcolorsCount);
        Console.WriteLine("Le nombre maximal de couleurs différentes dans une ligne est de " + maxSinglecolorsCount);
        Console.WriteLine("Le nombre maximal de couleurs dupliquées dans une ligne est de " + maxDuplicatesCount);
        Console.WriteLine("Le résultat de la première étoile est " + minimalcost);
        Console.WriteLine("Le résultat de la seconde étoile est " + barcodecost);
    }

    private static (bool, string) TestAllSortOrder(List<(char, int)> colorsmapping, int lineLength, string currentstring)
    {
        bool validity = false;
        string valid = string.Empty;

        //// Backtracking fourni par Gemini

        char[] chars = currentstring.ToCharArray();

        // Tri des caractères pour regrouper les doublons côte à côte
        Array.Sort(chars);

        bool[] isUsedTab = new bool[chars.Length];
        char[] combinaison = new char[chars.Length];

        //Initialisation avec le maximum possible
        (bool found, string answer, int length) bestAnswer = (validity, valid, lineLength + 1);

        GenererEtTester(chars, isUsedTab, combinaison, 0);
        return (bestAnswer.found, bestAnswer.answer);

        void GenererEtTester(char[] chars, bool[] isUsedTab, char[] combinaison, int profondeur)
        {
            // Arrêt quand tous les caractères sont placés et forment une permutation complète
            if (profondeur == chars.Length)
            {
                string permutation = new string(combinaison);
                (bool isValid, string result) = TestAllStart(colorsmapping, lineLength, permutation);

                if (isValid && result.Length < bestAnswer.length)
                    bestAnswer = (true, result, result.Length);

                return;
            }

            for (int i = 0; i < chars.Length; i++)
            {
                // Si le caractère est déjà utilisé dans la branche actuelle il est ignoré
                if (isUsedTab[i])
                    continue;

                // Si le caractère est un doublon et que le précédent n'a pas été utilisé à ce niveau il est ignoré
                if (i > 0 && chars[i] == chars[i - 1] && !isUsedTab[i - 1])
                    continue;

                isUsedTab[i] = true;
                combinaison[profondeur] = chars[i];

                GenererEtTester(chars, isUsedTab, combinaison, profondeur + 1);

                // Libèration du caractère pour les essais suivants
                isUsedTab[i] = false;
            }
        }
    }

    private static (bool, string) TestAllStart(List<(char, int)> colorsmapping, int lineLength, string instruction)
    {
        int i = 0;
        bool validity = false;
        string currentstring = string.Empty;
        while (!validity && i < instruction.Length)
        {
            currentstring = instruction.Substring(i, instruction.Length - i) + instruction.Substring(0, i);
            (validity, currentstring) = Validity(colorsmapping, lineLength, currentstring);

            if (validity)
                return (validity, currentstring);
            i++;
        }
        return (validity, string.Empty);
    }

    private static (bool, string) Validity(List<(char, int)> colorsmapping, int lineLength, string instruction)
    {
        string currentstring = instruction;
        while (currentstring.Length < lineLength)
        {
            currentstring += instruction;
        }
        char[] instructionChars = currentstring.ToArray();

        foreach ((char, int) mapping in colorsmapping)
        {
            if (mapping.Item1 != instructionChars[mapping.Item2])
                return (false, string.Empty);
        }
        return (true, instruction);
    }
}
