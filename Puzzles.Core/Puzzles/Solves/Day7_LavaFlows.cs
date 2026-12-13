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

    public async Task ResoudreAsync(IPuzzleIO io)
    {
        string inputPath = Path.Combine(AppContext.BaseDirectory, "Puzzles", "Inputs", inputFile);

        // Récupération de toutes les données, en stockant les doublons dans un second dictionnaire
        instructions = new Dictionary<string, (string, string)>();
        doublons = new Dictionary<string, List<(string, string)>>();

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


        //// DEUXIEME ETOILE

        // Classification et traitement des entrées du puzzle

        bool doublonsRemain = false;
        bool moreThanDoublonsRemain = false;    // (Triplets dico'origine => KD, QCK, QMRH, HFKGF, NC)
        Dictionary<string, List<(string, string)>> doublonsTransit = new Dictionary<string, List<(string, string)>>();
        foreach (string key in doublons.Keys)
        {
            foreach ((string, string) doublonValue in doublons[key])
            {
                switch (doublonValue.Item1)
                {
                    case "at":
                        doublonsTransit.TryAdd(key, new List<(string, string)>());
                        doublonsTransit[key].Add(doublonValue);
                        break;

                    case "between":
                        bool valide = instructions.ContainsKey(doublonValue.Item2.Split(" ")[0]) && instructions.ContainsKey(doublonValue.Item2.Split(" ")[1]);

                        HashSet<string> selectHashSet = new HashSet<string>();
                        selectHashSet.UnionWith(instructions.Where(dico => dico.Value.Equals(doublonValue)).Select(dico => dico.Key));
                        selectHashSet.UnionWith(doublons.Where(dico => dico.Value.Equals(doublonValue)).Select(dico => dico.Key));
                        bool mirrorexists = selectHashSet.Count > 1;

                        if (valide || mirrorexists)
                        {
                            doublonsTransit.TryAdd(key, new List<(string, string)>());
                            doublonsTransit[key].Add(doublonValue);
                        }
                        break;

                    case "distant":
                        valide = instructions.ContainsKey(doublonValue.Item2.Split(" ")[0]);

                        selectHashSet = new HashSet<string>();
                        selectHashSet.UnionWith(instructions.Where(dico => dico.Value.Equals(doublonValue)).Select(dico => dico.Key));
                        selectHashSet.UnionWith(doublons.Where(dico => dico.Value.Equals(doublonValue)).Select(dico => dico.Key));
                        mirrorexists = selectHashSet.Count > 1;

                        if (valide || mirrorexists)
                        {
                            doublonsTransit.TryAdd(key, new List<(string, string)>());
                            doublonsTransit[key].Add(doublonValue);
                        }
                        break;

                    default:
                        throw new Exception($"Erreur dans la lecture des doublons de {key}");
                }
            }

            // Conservation ou suppression du doublon dans le dictionnaire de transit

            if (doublonsTransit.ContainsKey(key) && (doublonsTransit[key] == null || doublonsTransit[key].Count == 0))
                doublonsTransit.Remove(key);

            else if (doublonsTransit.ContainsKey(key) && doublonsTransit[key].Count == 1)
            {
                (string, string) oldvalue = instructions[key];
                instructions[key] = doublonsTransit[key][0];
                doublonsTransit.Remove(key);
            }
            else if (doublonsTransit.ContainsKey(key) && doublonsTransit[key].Count >= 2)
            {
                doublonsRemain = true;
                moreThanDoublonsRemain = doublonsTransit[key].Count > 2 ? true : moreThanDoublonsRemain;
            }
        }

        doublons.Clear();
        doublons = doublonsTransit;

        if (moreThanDoublonsRemain)
            Console.WriteLine($"Attention certaines clés ont gardé plus de deux entrées");
        else if (doublonsRemain)
            Console.WriteLine($"Les {doublons.Keys.Count} doublons restant sont {string.Join(", ", doublons.Keys)}");
        else
            Console.WriteLine("Il ne reste plus aucun doublon");
        Console.WriteLine();

        // Recherche de la coordonnée de X

        (int, int) X = (0, 0);
        string mirror = "X";

        int turn = 0;
        while (X.Equals((0, 0)) && (turn < 10))
        {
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

                // Si on arrive ici on cherche une localisation miroir qui propose la même instruction

                (string, string) mirrorValue = (instructions[mirror].Item1, instructions[mirror].Item2);

                HashSet<string> selectHashSet = new HashSet<string>();
                selectHashSet.UnionWith(instructions.Where(dico => dico.Value.Equals(mirrorValue)).Select(dico => dico.Key));
                selectHashSet.UnionWith(doublons.Where(dico => dico.Value.Equals(mirrorValue)).Select(dico => dico.Key));
                bool mirrorexists = selectHashSet.Count > 1;

                string newkey = string.Empty;
                if (mirrorexists)
                {
                    newkey = instructions.Where(dico => dico.Value.Equals(mirrorValue) && dico.Key != mirror).Select(dico => dico.Key).FirstOrDefault();
                    mirror = newkey;
                }
            }
            turn++;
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
}
