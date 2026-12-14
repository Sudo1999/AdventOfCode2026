// Puzzles.Core, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// Puzzles.Core.Day7
namespace Puzzles.Core;

using System;
using System.Threading.Tasks;

public class Day7_LavaFlows : IPuzzle     // Coulées de lave
{
    public string Nom => GetType().Name;
    public string inputFile => Nom + ".txt";
    //public string inputFile => Nom + "_Test.txt";

    public required Dictionary<string, (string, string)> instructions;
    public required Dictionary<string, List<(string, string)>> doublons;
    public Dictionary<string, List<(string, string)>> failedAttempts;
    public List<(string, string)> mirrorValues;

    public async Task ResoudreAsync(IPuzzleIO io)
    {
        string inputPath = Path.Combine(AppContext.BaseDirectory, "Puzzles", "Inputs", inputFile);

        // Récupération de toutes les données, en stockant les doublons dans un second dictionnaire
        instructions = new Dictionary<string, (string, string)>();
        doublons = new Dictionary<string, List<(string, string)>>();    // (Triplets => KD, QCK, QMRH, HFKGF, NC)

        foreach (string line in File.ReadLines(inputPath))
        {
            string[] keyvalues = line.Split(" ");
            string instructionkey = keyvalues[0];
            string relationtype = string.Empty, relationcontent = string.Empty;

            switch (keyvalues[2].ElementAt(0))
            {
                case 'a':
                    relationtype = "at";
                    relationcontent = keyvalues[3];
                    break;
                case 'b':
                    relationtype = "between";
                    relationcontent = keyvalues[3] + " " + keyvalues[5];
                    break;
                case '+' or '-':
                    relationtype = "distant";
                    relationcontent = keyvalues[4] + " " + keyvalues[2];
                    break;
                default:
                    throw new Exception($"Erreur dans la lecture des données de la ligne {line}");
            }

            if (instructions.ContainsKey(instructionkey))
            {
                if (!doublons.ContainsKey(instructionkey))
                {
                    doublons[instructionkey] = new List<(string, string)>();
                    doublons[instructionkey].Add(instructions[instructionkey]);
                }

                doublons[instructionkey].Add((relationtype, relationcontent));
            }
            else
            {
                instructions.Add(instructionkey, (relationtype, relationcontent));
            }
        }

        // Recherche des coordonnées de SHOVEL
        (int, int) shovel = GetCoordinates("SHOVEL");
        Console.WriteLine($"Le résultat de la première étoile est {shovel.Item1},{shovel.Item2}");
        Console.WriteLine();


        //// SECONDE ETOILE

        // Constitution d'une liste des valeurs dupliquées

        mirrorValues = new List<(string, string)>();

        HashSet<string> selectHashSet;
        foreach ((string, string) dicoValue in instructions.Values)
        {
            selectHashSet = new HashSet<string>();
            selectHashSet.UnionWith(instructions.Where(dico => dico.Value.Equals(dicoValue)).Select(dico => dico.Key));
            selectHashSet.UnionWith(doublons.Where(dico => dico.Value.Equals(dicoValue)).Select(dico => dico.Key));

            if (selectHashSet.Count > 1)
                mirrorValues.Add(dicoValue);
        }

        List<(string, string)> allDoublonsValues = new List<(string, string)>();
        foreach (List<(string, string)> listValues in doublons.Values)
        {
            foreach ((string, string) dicoValue in listValues)
            {
                allDoublonsValues.Add(dicoValue);
            }
        }

        foreach ((string, string) dicoValue in allDoublonsValues)
        {
            if (allDoublonsValues.Where(tuple => tuple.Equals(dicoValue)).ToList().Count > 1)
                mirrorValues.Add(dicoValue);
        }

        // Recherche de la coordonnée de X

        (int, int) X = (0, 0);
        string mirror = "X";
        failedAttempts = new Dictionary<string, List<(string, string)>>();

        try
        {
            X = GetCoordinates(mirror);
        }
        catch (Exception e)
        {
            Console.WriteLine($"ERREUR : {e.Message}");

            //   X is between JSVPTW and SSWTFD
            // RQV is between JSVPTW and SSWTFD
            // RQV is -21,-4 from WS
            //  BT is -21,-4 from WS
            // (etc.)

            X = ExploreMirrorAlternatives(mirror);
        }

        Console.WriteLine($"Le résultat de la seconde étoile est {X.Item1},{X.Item2}");
    }

    public (int, int) GetCoordinates(string instructionkey)
    {
        string type = instructions[instructionkey].Item1;
        string content = instructions[instructionkey].Item2;

        switch (type)
        {
            case "at":
                return (int.Parse(content.Split(",")[0]), int.Parse(content.Split(",")[1]));

            case "between":
                string locationOne = content.Split(" ")[0].ToString();
                string locationTwo = content.Split(" ")[1].ToString();
                if (!instructions.ContainsKey(locationOne))
                {
                    throw new Exception($"La clé {instructionkey} a appelée la clé {locationOne} mais celle-ci n'existe pas dans le dictionnaire.");
                }
                else if (!instructions.ContainsKey(locationTwo))
                {
                    throw new Exception($"La clé {instructionkey} a appelée la clé {locationTwo} mais celle-ci n'existe pas dans le dictionnaire.");
                }
                (int, int) coordinatesOne = GetCoordinates(locationOne);
                (int, int) coordinatesTwo = GetCoordinates(locationTwo);
                return ((coordinatesOne.Item1 + coordinatesTwo.Item1) / 2, (coordinatesOne.Item2 + coordinatesTwo.Item2) / 2);

            case "distant":
                string location = content.Split(" ")[0].ToString();
                if (!instructions.ContainsKey(location))
                {
                    throw new Exception($"La clé {instructionkey} a appelée la clé {location} mais celle-ci n'existe pas dans le dictionnaire.");
                }
                (int, int) coordinates = GetCoordinates(location);
                int distanceItem1 = int.Parse((content.Split(" ")[1]).Split(",")[0]);
                int distanceItem2 = int.Parse((content.Split(" ")[1]).Split(",")[1]);
                return (coordinates.Item1 + distanceItem1, coordinates.Item2 + distanceItem2);

            default:
                throw new Exception($"Erreur dans la recherche des coordonnées de {instructionkey}");
        }
    }

    public (int, int) ExploreMirrorAlternatives(string instructionkey)
    {
        // On cherche soit un doublon de la même clé, soit une localisation miroir de la même instruction

        string mirror = instructionkey;
        (string, string) mirrorValue = instructions[instructionkey];
        if (!failedAttempts.ContainsKey(mirror))
        {
            failedAttempts[mirror] = new List<(string, string)>();
        }
        failedAttempts[mirror].Add(mirrorValue);

        if (doublons.ContainsKey(mirror))
        {
            (string, string) newValue = doublons
                 .Where(dico => dico.Key.Equals(mirror))
                 .SelectMany(dico => dico.Value)
                 .FirstOrDefault(paire => !paire.Equals(mirrorValue));
            try
            {
                if (!failedAttempts.ContainsKey(mirror) || !failedAttempts[mirror].Contains(newValue))
                {
                    instructions[mirror] = newValue;
                    return GetCoordinates(mirror);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"ERREUR : {e.Message}");
                return ExploreMirrorAlternatives(mirror);
            }
        }

        else if (mirrorValues.Contains(mirrorValue))
        {
            string newKey = instructions.Where(dico => dico.Value.Item1.Equals(mirrorValue.Item1) && dico.Value.Item2.Equals(mirrorValue.Item2) && !dico.Key.Equals(mirror)).Select(dico => dico.Key).FirstOrDefault();
            
            if (newKey == null)
                newKey = doublons.Where(dico => dico.Value.Contains(mirrorValue) && !dico.Key.Equals(mirror)).Select(dico => dico.Key).FirstOrDefault();

            try
            {
                if (!failedAttempts.ContainsKey(newKey) || !failedAttempts[newKey].Contains(mirrorValue))
                    return GetCoordinates(newKey);
            }
            catch (Exception e)
            {
                Console.WriteLine($"ERREUR : {e.Message}");
                return ExploreMirrorAlternatives(newKey);
            }
        }

        throw new Exception($"Aucune valeur miroir valide n'a été trouvée pour la clé {instructionkey}");
    }
}
