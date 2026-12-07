using static System.Net.Mime.MediaTypeNames;

namespace Puzzles.Core;

public class Day6_ObscuredAirfield : IPuzzle     // Aérodrome obscurci
{
    public string Nom => GetType().Name;
    public string inputFile => Nom + ".txt";
    //public string inputFile => Nom + "_Test.txt";

    public async Task ResoudreAsync(IPuzzleIO io)
    {
        string middleLight = string.Empty;
        string inputPath = Path.Combine(AppContext.BaseDirectory, "Puzzles", "Inputs", inputFile);

        // On établit un dictionnaire des relations fournies en input
        Dictionary<string, HashSet<string>> inputDictionary = new Dictionary<string, HashSet<string>>();
        Dictionary<string, HashSet<string>> completeDictionary = new Dictionary<string, HashSet<string>>();
        foreach (string line in File.ReadLines(inputPath))
        {
            string[] keyandvalues = line.Split('-', ',');
            HashSet<string> linevalues = new HashSet<string>();
            for (int i = 1; i < keyandvalues.Length; i++)
            {
                linevalues.Add(keyandvalues[i]);
            }
            inputDictionary.Add(keyandvalues[0], linevalues);
        }

        // On attribue à chaque clé toutes les valeurs qui lui sont liées
        completeDictionary = inputDictionary.ToDictionary(
            paire => paire.Key,
            paire => new HashSet<string>(paire.Value)
            );

        foreach (var (keylight, relatedlights) in inputDictionary)
        {
            foreach (string relatedlight in relatedlights)
            {
                if (completeDictionary.ContainsKey(relatedlight))
                    completeDictionary[relatedlight].Add(keylight);
                else
                {
                    HashSet<string> newConnection = new HashSet<string>() { keylight };
                    completeDictionary.Add(relatedlight, newConnection);
                }
            }
        }

        List<string> mostConnectedLights = completeDictionary.Where(paire => paire.Value.Count == 4)
            .Select(paire => paire.Key).ToList();
        List<string> lessConnectedLights = completeDictionary.Where(paire => paire.Value.Count < 4)
            .Select(paire => paire.Key).ToList();

        int allTheLights = completeDictionary.Count;                // 1681 pour mon puzzle
        int internalLights = mostConnectedLights.Count;             // 1521 pour mon puzzle
        int oneLineLights = (int)Math.Sqrt(internalLights) + 2;     // 41 pour mon puzzle
        int halfLineLights = (oneLineLights - 1) / 2;               // 20 pour mon puzzle

        // Le noeud central de mon puzzle est distant de 20 noeuds du bord

        HashSet<string> closeBorderLignts = lessConnectedLights.ToHashSet();
        HashSet<string> addedLights = new HashSet<string>();
        HashSet<string> toAddLights = new HashSet<string>();

        foreach (string borderLight in closeBorderLignts)
        {
            List<string> connections = completeDictionary[borderLight].ToList();
            foreach (string connection in connections)
            {
                if (!closeBorderLignts.Contains(connection))
                    addedLights.Add(connection);
            }
        }
        toAddLights = new HashSet<string>(addedLights);
        closeBorderLignts.UnionWith(addedLights);

        int round = 1;
        while (round < halfLineLights - 1)
        {
            round++;
            addedLights = AddBorderLights(toAddLights, round);
            toAddLights = addedLights;
        }

        HashSet<string> AddBorderLights(HashSet<string> transfertSet, int round)
        {
            addedLights = new HashSet<string>();
            foreach (string borderLight in transfertSet)
            {
                List<string> connections = completeDictionary[borderLight].ToList();
                foreach (string connection in connections)
                {
                    if (!closeBorderLignts.Contains(connection))
                        addedLights.Add(connection);
                }
            }
            closeBorderLignts.UnionWith(addedLights);
            return addedLights;
        }

        List<string> middleLights = completeDictionary.Where(paire => !closeBorderLignts.Contains(paire.Key))
            .Select(paire => paire.Key).ToList();
        if (middleLights.Count == 1)
            middleLight = middleLights[0];  // 680

        // Seconde étoile

        int id2026coordinate = 0;
        string lightID1 = "47,30";
        string lightID2 = "29,59";
        string lightID3 = "56,35";

        // Les angles
        List<(string, HashSet<string>)> angles = completeDictionary.Where(paire => paire.Value.Count == 2)
            .Select(paire => (paire.Key, paire.Value)).ToList();

        /* Les angles :
        315 - 1150, 59
        1388 - 1126, 1154
        1543 - 1332, 1371
        1346 - 1357, 611 */

        /* Les ids identifiés :
        ID 1 - 289, 56, 310, 1198
        ID 2 - 498, 154, 1598, 121
        ID 3 - 536, 1223, 88, 1500
        ID 2026 - 382, 908, 1624, 1636 */

        HashSet<string> borderLignts = lessConnectedLights.ToHashSet();
        Dictionary<string, (int, int)> allCoordinates = new Dictionary<string, (int, int)>();

        string initial0 = angles[0].Item1;                  // "315"
        List<string> temporaryList = new List<string>();
        temporaryList = completeDictionary[initial0].ToList();
        string firstX = temporaryList[0];           // "1150"
        string firstY = temporaryList[1];           // "59"
        string x40y0 = string.Empty;        // "1346"
        string x0y40 = string.Empty;        // "1388"
        string newnext = string.Empty;

        allCoordinates.Add(initial0, (0, 0));
        allCoordinates.Add(firstX, (1, 0));
        allCoordinates.Add(firstY, (0, 1));

        // Rangées supérieures horizontales

        string previous = initial0;
        string actual = firstX;
        for (int i = 2; i < oneLineLights; i++)
        {
            temporaryList = completeDictionary[actual].ToList();
            foreach (string next in temporaryList)
            {
                if (next.Equals(previous))
                    continue;
                if (!borderLignts.Contains(next))
                {
                    allCoordinates.Add(next, (i - 1, 1));
                }
                if (next != previous && borderLignts.Contains(next))
                {
                    allCoordinates.Add(next, (i, 0));
                    newnext = next;
                }
            }
            previous = actual;
            actual = newnext;
        }
        x40y0 = actual;

        // Premières rangées gauches verticales

        previous = initial0;
        actual = firstY;
        for (int j = 2; j < oneLineLights; j++)
        {
            temporaryList = completeDictionary[actual].ToList();
            foreach (string next in temporaryList)
            {
                if (next.Equals(previous))
                    continue;
                if (!borderLignts.Contains(next))
                {
                    if (j == 2)
                        continue;
                    allCoordinates.Add(next, (1, j - 1));
                }
                if (next != previous && borderLignts.Contains(next))
                {
                    allCoordinates.Add(next, (0, j));
                    newnext = next;
                }
            }
            previous = actual;
            actual = newnext;
        }
        x0y40 = actual;

        // Rangées inférieures horizontales

        previous = x0y40;
        temporaryList = completeDictionary[x0y40].ToList();
        if (!allCoordinates.Keys.Contains(temporaryList[0]))
            actual = temporaryList[0];
        else
            actual = temporaryList[1];
        allCoordinates.Add(actual, (1, 40));

        for (int i = 2; i < oneLineLights; i++)
        {
            temporaryList = completeDictionary[actual].ToList();
            foreach (string next in temporaryList)
            {
                if (next.Equals(previous))
                    continue;
                if (!borderLignts.Contains(next))
                {
                    if (i == 2)
                        continue;
                    allCoordinates.Add(next, (i - 1, 39));
                }
                if (next != previous && borderLignts.Contains(next))
                {
                    allCoordinates.Add(next, (i, 40));
                    newnext = next;
                }
            }
            previous = actual;
            actual = newnext;
        }

        // Dernières rangées droites verticales

        previous = x40y0;
        temporaryList = completeDictionary[x40y0].ToList();
        if (!allCoordinates.Keys.Contains(temporaryList[0]))
            actual = temporaryList[0];
        else
            actual = temporaryList[1];
        allCoordinates.Add(actual, (40, 1));

        for (int j = 2; j < oneLineLights - 1; j++)
        {
            temporaryList = completeDictionary[actual].ToList();
            foreach (string next in temporaryList)
            {
                if (next.Equals(previous))
                    continue;
                if (!borderLignts.Contains(next))
                {
                    if (j == 2)
                        continue;
                    allCoordinates.Add(next, (39, j - 1));
                }
                if (next != previous && borderLignts.Contains(next))
                {
                    allCoordinates.Add(next, (40, j));
                    newnext = next;
                }
            }
            previous = actual;
            actual = newnext;
        }

        Dictionary<string, (int, int)> allCoordinatesTriees = allCoordinates
            .OrderBy(paire => paire.Value.Item1)
            .ThenBy(paire => paire.Value.Item2)
            .ToDictionary(paire => paire.Key, paire => paire.Value);

        foreach (var paire in allCoordinatesTriees.OrderBy(p => p.Value.Item1).ThenBy(p => p.Value.Item2))
            Console.WriteLine($"{paire.Key} -> ({paire.Value.Item1}, {paire.Value.Item2})");
        Console.WriteLine();
        foreach (var paire in allCoordinatesTriees.OrderBy(p => p.Value.Item2).ThenBy(p => p.Value.Item1))
            Console.WriteLine($"{paire.Key} -> ({paire.Value.Item1}, {paire.Value.Item2})");
        Console.WriteLine($"AllCoordinatesTriees.Count = {allCoordinatesTriees.Count}");


        Console.WriteLine("Le résultat de la seconde étoile est " + id2026coordinate);
        Console.WriteLine("Le résultat de la première étoile est " + middleLight);
    }
}
