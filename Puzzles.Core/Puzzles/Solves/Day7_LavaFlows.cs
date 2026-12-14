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
    public required Dictionary<string, (int, int)> locationsMap;
    public HashSet<(string, string)> mirrorValues;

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

        //   X is between JSVPTW and SSWTFD
        // RQV is between JSVPTW and SSWTFD
        // RQV is -21,-4 from WS
        //  BT is -21,-4 from WS
        // (etc.)

        // Liste des valeurs dupliquées

        mirrorValues = new HashSet<(string, string)>();

        HashSet<string> selectHashSet;
        foreach ((string, string) dicoValue in instructions.Values)
        {
            selectHashSet = new HashSet<string>();
            selectHashSet.UnionWith(instructions.Where(dico => dico.Value.Equals(dicoValue)).Select(dico => dico.Key));
            selectHashSet.UnionWith(doublons.Where(dico => dico.Value.Contains(dicoValue)).Select(dico => dico.Key));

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

        // Calcul des coordonnées de toutes les références accessibles

        locationsMap = new Dictionary<string, (int, int)>();

        // Références directes (Exemple : HJRJ is at 15197,14126)
        foreach (string location in instructions.Keys)      // instructions = new Dictionary<string, (string, string)>();
        {
            if (instructions[location].Item1.Equals("at"))
            {
                (int, int) coordonnees = (int.Parse(instructions[location].Item2.Split(",")[0]), int.Parse(instructions[location].Item2.Split(",")[1]));
                locationsMap.Add(location, coordonnees);
            }
        }
        foreach (string location in doublons.Keys)      // doublons = new Dictionary<string, List<(string, string)>>();
        {
            foreach ((string, string) locationValues in doublons[location])
            {
                if (locationValues.Equals(instructions[location]))
                    continue;
                else
                {
                    if (locationValues.Item1.Equals("at"))
                    {
                        (int, int) coordonnees = (int.Parse(locationValues.Item2.Split(",")[0]), int.Parse(locationValues.Item2.Split(",")[1]));
                        locationsMap.Add(location, coordonnees);
                    }
                }
            }
        }

        int sommeAdditions = 0;
        // Références par rapport à un autre point (Exemple : TQGKJ is +160,-5 from SK)
        sommeAdditions += AddReferencesDistant();
        sommeAdditions += AddDoublonsDistant();

        // Références par rapport à deux autres points (Exemple : BK is between JFMRPT and VRQD)
        sommeAdditions += AddReferencesBetween();
        sommeAdditions += AddDoublonsBetween();

        while (sommeAdditions > 0)
        {
            sommeAdditions = 0;
            sommeAdditions += AddReferencesDistant();
            sommeAdditions += AddDoublonsDistant();
            sommeAdditions += AddReferencesBetween();
            sommeAdditions += AddDoublonsBetween();
        }

        // Locations identifiables grâce aux valeurs miroirs

        foreach ((string, string) mirrorValue in mirrorValues)
        {
            HashSet<string> mirrorKeys = instructions.Where(dico => dico.Value.Equals(mirrorValue)).Select(dico => dico.Key).ToHashSet();
            if (allDoublonsValues.Contains(mirrorValue))
                mirrorKeys.UnionWith(doublons.Where(dico => dico.Value.Contains(mirrorValue)).Select(dico => dico.Key));

            string referencekey = mirrorKeys.Where(k => locationsMap.ContainsKey(k)).FirstOrDefault();
            if (referencekey != null)
            {
                foreach (string mirrorkey in mirrorKeys)
                {
                    locationsMap[mirrorkey] = locationsMap[referencekey];
                }
            }
        }

        sommeAdditions = 0;
        sommeAdditions += AddReferencesDistant();
        sommeAdditions += AddDoublonsDistant();
        sommeAdditions += AddReferencesBetween();
        sommeAdditions += AddDoublonsBetween();

        // Recherche des coordonnées de X

        (int, int) locationX = (0, 0);
        locationX = locationsMap["X"];

        Console.WriteLine($"Le résultat de la seconde étoile est {locationX.Item1},{locationX.Item2}");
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

    public int AddReferencesDistant()
    {
        int additions = 0;
        foreach (string location in instructions.Keys)
        {
            if (instructions[location].Item1.Equals("distant"))
            {
                string reference = instructions[location].Item2.Split(" ")[0];

                if (locationsMap.ContainsKey(reference))
                {
                    int referenceX = locationsMap[reference].Item1;
                    int relationX = int.Parse(instructions[location].Item2.Split(" ")[1].Split(",")[0]);
                    int coordonneeX = referenceX + relationX;

                    int referenceY = locationsMap[reference].Item2;
                    int relationY = int.Parse(instructions[location].Item2.Split(" ")[1].Split(",")[1]);
                    int coordonneeY = referenceY + relationY;

                    (int, int) coordonnees = (coordonneeX, coordonneeY);
                    if (locationsMap.ContainsKey(location))
                    {
                        if (!locationsMap[location].Equals(coordonnees))
                            throw new Exception($"Les coordonnées existantes {locationsMap[location]} et nouvellement calculées {coordonnees} de {location} ne correspondent pas");
                    }
                    else
                    {
                        locationsMap.Add(location, coordonnees);
                        additions++;
                    }
                }                
            }
        }
        return additions;
    }

    public int AddDoublonsDistant()
    {
        int additions = 0;
        foreach (string location in doublons.Keys)
        {
            foreach ((string, string) locationValues in doublons[location])
            {
                if (locationValues.Equals(instructions[location]))
                    continue;

                else if (locationValues.Item1.Equals("distant"))
                {
                    string reference = locationValues.Item2.Split(" ")[0];

                    if (locationsMap.ContainsKey(reference))
                    {
                        int referenceX = locationsMap[reference].Item1;
                        int relationX = int.Parse(locationValues.Item2.Split(" ")[1].Split(",")[0]);
                        int coordonneeX = referenceX + relationX;

                        int referenceY = locationsMap[reference].Item2;
                        int relationY = int.Parse(locationValues.Item2.Split(" ")[1].Split(",")[1]);
                        int coordonneeY = referenceY + relationY;

                        (int, int) coordonnees = (coordonneeX, coordonneeY);
                        if (locationsMap.ContainsKey(location))
                        {
                            if (!locationsMap[location].Equals(coordonnees))
                                throw new Exception($"Les coordonnées existantes {locationsMap[location]} et nouvellement calculées {coordonnees} de {location} ne correspondent pas");
                        }
                        else
                        {
                            locationsMap.Add(location, coordonnees);
                            additions++;
                        }
                    }
                }
            }
        }
        return additions;
    }

    public int AddReferencesBetween()
    {
        int additions = 0;
        foreach (string location in instructions.Keys)
        {
            if (instructions[location].Item1.Equals("between"))
            {
                string referenceOne = instructions[location].Item2.Split(" ")[0];
                string referenceTwo = instructions[location].Item2.Split(" ")[1];

                if (locationsMap.ContainsKey(referenceOne) && locationsMap.ContainsKey(referenceTwo))
                {
                    int referenceXOne = locationsMap[referenceOne].Item1;
                    int referenceXTwo = locationsMap[referenceTwo].Item1;
                    int coordonneeX = (referenceXOne + referenceXTwo)/ 2;

                    int referenceYOne = locationsMap[referenceOne].Item2;
                    int referenceYTwo = locationsMap[referenceTwo].Item2;
                    int coordonneeY = (referenceYOne + referenceYTwo) / 2;

                    (int, int) coordonnees = (coordonneeX, coordonneeY);
                    if (locationsMap.ContainsKey(location))
                    {
                        if (!locationsMap[location].Equals(coordonnees))
                            throw new Exception($"Les coordonnées existantes {locationsMap[location]} et nouvellement calculées {coordonnees} de {location} ne correspondent pas");
                    }
                    else
                    {
                        locationsMap.Add(location, coordonnees);
                        additions++;
                    }
                }
            }
        }
        return additions;
    }

    public int AddDoublonsBetween()
    {
        int additions = 0;
        foreach (string location in doublons.Keys)
        {
            foreach ((string, string) locationValues in doublons[location])
            {
                if (locationValues.Equals(instructions[location]))
                    continue;

                else if (locationValues.Item1.Equals("between"))
                {
                    string referenceOne = locationValues.Item2.Split(" ")[0];
                    string referenceTwo = locationValues.Item2.Split(" ")[1];

                    if (locationsMap.ContainsKey(referenceOne) && locationsMap.ContainsKey(referenceTwo))
                    {
                        int referenceXOne = locationsMap[referenceOne].Item1;
                        int referenceXTwo = locationsMap[referenceTwo].Item1;
                        int coordonneeX = (referenceXOne + referenceXTwo) / 2;

                        int referenceYOne = locationsMap[referenceOne].Item2;
                        int referenceYTwo = locationsMap[referenceTwo].Item2;
                        int coordonneeY = (referenceYOne + referenceYTwo) / 2;

                        (int, int) coordonnees = (coordonneeX, coordonneeY);
                        if (locationsMap.ContainsKey(location))
                        {
                            if (!locationsMap[location].Equals(coordonnees))
                                throw new Exception($"Les coordonnées existantes {locationsMap[location]} et nouvellement calculées {coordonnees} de {location} ne correspondent pas");
                        }
                        else
                        {
                            locationsMap.Add(location, coordonnees);
                            additions++;
                        }
                    }
                }
            }
        }
        return additions;
    }
}
