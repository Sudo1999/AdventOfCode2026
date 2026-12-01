using System.Collections;

namespace Puzzles.Core;

public class Day1_DustyShed : IPuzzle       // (Hangar poussiéreux)
{
    public string Nom => GetType().Name;
    //public string inputFile => Nom + "_Test.txt";
    public string inputFile => Nom + ".txt";

    public async Task ResoudreAsync(IPuzzleIO io)
    {
        string inputPath = Path.Combine(AppContext.BaseDirectory, "Puzzles", "Inputs", inputFile);
       
        Dictionary<int, int> singleids = new Dictionary<int, int>();    // key = id, value = nombre d'occurrences
        foreach (string line in File.ReadLines(inputPath))
        {
            int item = int.Parse(line);
            if (singleids.GetValueOrDefault(item) == 0)
            {
                singleids.Add(item, 1);
            }
            else
            {
                singleids[item]++;
            }
        }

        List<KeyValuePair<int, int>> orderedids = singleids.OrderBy(key => key.Value).ToList();
        List<KeyValuePair<int, int>> reversedids = singleids.OrderBy(key => key.Value).Reverse().ToList();

        int a = reversedids[0].Key;
        int b = reversedids[1].Key;
        int c = reversedids[2].Key;
        int result_1 = a * b * c;

        int x = orderedids[0].Key;
        int y = orderedids[1].Key;
        int z = orderedids[2].Key;
        int result_2 = x * y * z;

        Console.WriteLine("Le résultat de la première étoile est égal à " + result_1);
        Console.WriteLine("Le résultat de la seconde étoile est égal à " + result_2);
    }
}
