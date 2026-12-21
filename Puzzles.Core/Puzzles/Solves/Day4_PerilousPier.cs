// Puzzles.Core, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// Puzzles.Core.Day4_PerilousPier
namespace Puzzles.Core;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

public class Day4_PerilousPier : IPuzzle    // Jetée périlleuse
{
    public string Nom => GetType().Name;

    //public string inputFile => Nom + ".txt";
    public string inputFile => Nom + "_Test.txt";

    public async Task ResoudreAsync(IPuzzleIO io)
    {
        string inputPath = Path.Combine(AppContext.BaseDirectory, "Puzzles", "Inputs", inputFile);
        char[] colors = new char[6] { 'r', 'o', 'y', 'g', 'b', 'v' };
        int minimalcost = 0;

        foreach (string item in File.ReadLines(inputPath))
        {
            string line = item;
            string instruction = string.Empty;
            char[] linechars = line.ToCharArray();

            HashSet<char> singlecolors = new HashSet<char>(linechars.Where(c => c != '?').ToArray());
            int singlecount = singlecolors.Count;

            switch (singlecount)
            {
                case 0:
                    char onechar = Random.Shared.GetItems(colors, 1)[0];
                    instruction = onechar.ToString();
                    Console.WriteLine("Line = " + line + ", instruction = " + instruction);
                    minimalcost++;
                    break;

                case 1:
                    instruction = singlecolors.First().ToString();
                    Console.WriteLine("Line = " + line + ", instruction =  " + instruction);
                    minimalcost++;
                    break;

                case >= 2:
                    List<(char, int)> colorsmapping = new List<(char, int)>();
                    for (int i = 0; i < line.Length; i++)
                    {
                        if (singlecolors.Contains(line[i]))
                            colorsmapping.Add((line[i], i));
                    }
                    bool onlysingleoccurrences = singlecount == colorsmapping.Count;

                    bool allconsecutive = true;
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
                    Console.WriteLine("Le nombre de lettres n'est pas valide.");
                    break;
            }

            int ProcessConsecutiveElements()
            {
                Console.WriteLine("Line = " + line + ", instruction en cours ");
                return 0;
            }

            int ProcessDistantElements()
            {
                Console.WriteLine("Line = " + line + ", instruction en cours ");
                return 0;
            }
        }

        Console.WriteLine("Le résultat de la première étoile est " + minimalcost);
    }

    public (bool, int) Validity(List<(char, int)> colorsmap, string instruction)
    {
        for (int i = 0; i < colorsmap.Count; i++)
        {
        }
        return (false, 0);
    }
}
