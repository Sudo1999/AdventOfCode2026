// Puzzles.Core, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// Puzzles.Core.Day4_PerilousPier
namespace Puzzles.Core;

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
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

        int maxLineLength = 0, maxAllcolorsCount = 0, maxSinglecolorsCount = 0, maxDuplicatesCount = 0;
        foreach (string line in File.ReadLines(inputPath))
        {
            int lineLength = line.Length;
            string instruction = string.Empty;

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
                    Console.WriteLine("Line = " + line + ", instruction = " + instruction);
                    minimalcost++;
                    break;

                case 1:
                    instruction = singlecolors.First().ToString();
                    Console.WriteLine("Line = " + line + ", instruction = " + instruction);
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
                    int costtoadd = (allconsecutive ? ProcessConsecutiveElements() : ProcessDistantElements());
                    minimalcost += costtoadd;
                    break;

                default:
                    break;
            }

            int ProcessConsecutiveElements()
            {
                bool validity = false;
                string valid = string.Empty;
                instruction = string.Concat(singlecolors);

                if (notwice)
                {
                    (validity, valid) = TestAllStart(colorsmapping, lineLength, instruction);
                    if (validity)
                    {
                        Console.WriteLine($"Line = {line}, instruction = {valid}, validité = {validity}");
                        return valid.Length;
                    }
                }
                else
                {
                    string currentstring = string.Empty;
                    List<string> optionalStrings = new List<string>();
                    optionalStrings.Add(instruction);

                    int addition = 0;
                    while (addition <= duplicatesCount)
                    {
                        List<string> transitList = new List<string>();
                        foreach (char color in singlecolors)
                        {
                            foreach (string optionalString in optionalStrings)
                            {
                                currentstring = string.Concat(optionalString, color);
                                (validity, valid) = TestAllStart(colorsmapping, lineLength, currentstring);

                                if (validity)
                                    return valid.Length;

                                transitList.Add(currentstring);
                            }
                        }
                        optionalStrings = new List<string>(transitList);
                        addition++;
                    }
                }

                Console.WriteLine($"Line = {line}, {instruction} + {duplicatesCount} caractères sans solution");
                return 0;
            }

            int ProcessDistantElements()
            {
                Console.WriteLine("Line = " + line + ", instruction en cours ");
                return 0;
            }
        }

        Console.WriteLine("La taille maximale d'une ligne est de " + maxLineLength);
        Console.WriteLine("Le nombre maximal de caractères de couleur dans une ligne est de " + maxAllcolorsCount);
        Console.WriteLine("Le nombre maximal de couleurs différentes dans une ligne est de " + maxSinglecolorsCount);
        Console.WriteLine("Le nombre maximal de couleurs dupliquées dans une ligne est de " + maxDuplicatesCount);
        Console.WriteLine("Le résultat de la première étoile est " + minimalcost);
    }

    private (bool, string) Validity(List<(char, int)> colorsmapping, int lineLength, string instruction)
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

    private (bool, string) TestAllStart(List<(char, int)> colorsmapping, int lineLength, string instruction)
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
}
