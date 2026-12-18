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

    private Dictionary<string, (string, string)> instructions;
    private Dictionary<string, List<(string, string)>> doublons;
    private Dictionary<string, (int, int)> locationsMap;
    private List<(string, string)> allDoublonsValues;
    private HashSet<(string, string)> mirrorValuesHashSet;
    private HashSet<(string, string, string)> betweenTriosHashSet;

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

        // Duplication inversée de toutes les relations de type distant entre deux points
        // (Annulée plus tard à cause des boucles infinies qui sont créées, mais en conservant les ajouts à locationsMap)

        Dictionary<string, (string, string)> originalInstructions = new Dictionary<string, (string, string)>(instructions);
        Dictionary<string, List<(string, string)>> originalDoublons = doublons.ToDictionary(
            paire => paire.Key,
            paire => new List<(string, string)>(paire.Value)
            );

        Dictionary<string, (string, string)> extendsinstructions = new Dictionary<string, (string, string)>();
        Dictionary<string, List<(string, string)>> extendsdoublons = doublons.ToDictionary(
            paire => paire.Key,
            paire => new List<(string, string)>(paire.Value)
            );

        foreach (string existantkey in instructions.Keys)
        {
            if (instructions[existantkey].Item1.Equals("distant"))
            {
                string invertedkey = instructions[existantkey].Item2.Split(" ")[0];
                int invertedX = -int.Parse(instructions[existantkey].Item2.Split(" ")[1].Split(",")[0]);
                int invertedY = -int.Parse(instructions[existantkey].Item2.Split(" ")[1].Split(",")[1]);
                string item1 = $"distant";
                string item2 = $"{existantkey} {invertedX},{invertedY}";

                if (instructions.ContainsKey(invertedkey)) {
                    if (extendsdoublons.ContainsKey(invertedkey))
                    {
                        extendsdoublons[invertedkey].Add((item1, item2));
                    }
                    else
                    {
                        extendsdoublons[invertedkey] = new List<(string, string)>();
                        extendsdoublons[invertedkey].Add(instructions[invertedkey]);
                        extendsdoublons[invertedkey].Add((item1, item2));
                    }
                }
                else
                {
                    extendsinstructions[invertedkey] = ((item1, item2));
                }
            }
        }
        foreach (string existantkey in doublons.Keys)
        {
            foreach ((string, string) paire in doublons[existantkey])
            {
                if (paire.Item1.Equals("distant"))
                {
                    string invertedkey = paire.Item2.Split(" ")[0];
                    int invertedX = -int.Parse(paire.Item2.Split(" ")[1].Split(",")[0]);
                    int invertedY = -int.Parse(paire.Item2.Split(" ")[1].Split(",")[1]);
                    string item1 = $"distant";
                    string item2 = $"{existantkey} {invertedX},{invertedY}";

                    if (instructions.ContainsKey(invertedkey))
                    {
                        if (extendsdoublons.ContainsKey(invertedkey))
                        {
                            extendsdoublons[invertedkey].Add((item1, item2));
                        }
                        else
                        {
                            extendsdoublons[invertedkey] = new List<(string, string)>();
                            extendsdoublons[invertedkey].Add(instructions[invertedkey]);
                            extendsdoublons[invertedkey].Add((item1, item2));
                        }
                    }
                    else
                    {
                        extendsinstructions[invertedkey] = ((item1, item2));
                    }
                }
            }
        }

        doublons = extendsdoublons;
        foreach (var invertedpair in extendsinstructions)
        {
            instructions[invertedpair.Key] = invertedpair.Value;
        }

        // Recensement des valeurs miroir (attribuées à plusieurs clés)

        mirrorValuesHashSet = new HashSet<(string, string)>();

        // Valeurs présentes dans instructions ou dans instructions et dans doublons
        HashSet<string> selectHashSet;
        foreach ((string, string) dicoValue in instructions.Values)
        {
            selectHashSet = new HashSet<string>();
            selectHashSet.UnionWith(instructions.Where(dico => dico.Value.Equals(dicoValue)).Select(dico => dico.Key));
            selectHashSet.UnionWith(doublons.Where(dico => dico.Value.Contains(dicoValue)).Select(dico => dico.Key));

            if (selectHashSet.Count > 1)
                mirrorValuesHashSet.Add(dicoValue);
        }

        allDoublonsValues = new List<(string, string)>();
        foreach (List<(string, string)> listOfValues in doublons.Values)
        {
            foreach ((string, string) dicoValue in listOfValues)
            {
                allDoublonsValues.Add(dicoValue);
            }
        }
        // Valeurs présentes seulement dans doublons
        foreach ((string, string) dicoValue in allDoublonsValues)
        {
            if (allDoublonsValues.Where(tuple => tuple.Equals(dicoValue)).ToList().Count > 1)
                mirrorValuesHashSet.Add(dicoValue);
        }

        // Coordonnées identifiées grâce au partage d'une valeur miroir avec une clé déjà localisée
        AddLocationsWithMirrorValues();

        // Références par rapport à un autre point (Exemple : TQGKJ is +160,-5 from SK)
        AddReferencesDistant();
        AddDoublonsDistant();

        // Références par rapport à deux autres points (Exemple : BK is between JFMRPT and VRQD)
        AddReferencesBetween();
        AddDoublonsBetween();

        int sommeAdditions = 1;
        while (sommeAdditions > 0)
        {
            sommeAdditions = 0;
            sommeAdditions += AddLocationsWithMirrorValues();
            sommeAdditions += AddReferencesDistant();
            sommeAdditions += AddDoublonsDistant();
            sommeAdditions += AddReferencesBetween();
            sommeAdditions += AddDoublonsBetween();
        }

        // On récupère les dictionnaires instructions et doublons originaux pour éviter les boucles infinies mais on garde locationsMap
        instructions = new Dictionary<string, (string, string)>(originalInstructions);
        doublons = originalDoublons.ToDictionary(
            paire => paire.Key,
            paire => new List<(string, string)>(paire.Value)
            );

        // Mappage des références Between

        betweenTriosHashSet = new HashSet<(string, string, string)>();
        foreach (var keyvalue in instructions)
        {
            if (keyvalue.Value.Item1.Equals("between"))
            {
                (string, string, string) betweentrio;
                betweentrio.Item1 = keyvalue.Key;
                betweentrio.Item2 = keyvalue.Value.Item2.Split(" ")[0];
                betweentrio.Item3 = keyvalue.Value.Item2.Split(" ")[1];
                betweenTriosHashSet.Add(betweentrio);
            }
        }
        foreach (var keylist in doublons)
        {
            foreach ((string, string) value in keylist.Value)
            {
                if (value.Item1.Equals("between"))
                {
                    (string, string, string) betweentrio;
                    betweentrio.Item1 = keylist.Key;
                    betweentrio.Item2 = value.Item2.Split(" ")[0];
                    betweentrio.Item3 = value.Item2.Split(" ")[1];
                    betweenTriosHashSet.Add(betweentrio);
                }
            }
        }

        AddLocationsFromBetween();

        sommeAdditions = 1;
        while (sommeAdditions > 0)
        {
            sommeAdditions = 0;
            sommeAdditions += AddLocationsWithMirrorValues();
            sommeAdditions += AddReferencesDistant();
            sommeAdditions += AddDoublonsDistant();
            sommeAdditions += AddReferencesBetween();
            sommeAdditions += AddDoublonsBetween();
            sommeAdditions += AddLocationsFromBetween();
        }

        // Un seul ajout qui n'en génère plus aucun autre (locationsMap = 250, instructions = 613, doublons = 181
        // (doublons et triplets), allDoublonsValues = 367 = (181 x 2) + 5 triplets)

        // Après ajout des références inversées, locationsMap = 288, instructions = 784, doublons = 309
        // (doublons et triplets), allDoublonsValues = 665 = (309 x 2) + 41 triplets + 3 quadruplets ; mirrorValuesHashSet = 92

        // Après ajout des trios Between, locationsMap = 296

        // A ce stade X n'a toujours pas de coordonnées :
        //(int, int) locationX = locationsMap["X"];      // => KeyNotFoundException: The given mapped1 'X' was not present in the dictionary


        //// Cette dernière partie du code a été élaborée par Gemini (Modèle du Pivot de Gauss)

        var noms = new List<string>();
        var indexParNom = new Dictionary<string, int>();
        int GetId(string nom)
        {
            if (!indexParNom.TryGetValue(nom, out int id))
            {
                id = noms.Count;
                noms.Add(nom);
                indexParNom[nom] = id;
            }
            return id;
        }

        var lignesBrutes = File.ReadLines(inputPath).ToList();
        foreach (var line in lignesBrutes)
        {
            var p = line.Split(' ');
            GetId(p[0]);
            if (p[2] == "between") { GetId(p[3]); GetId(p[5]); }
            else if (p[2] != "at") { GetId(p[4]); }
        }

        int n = noms.Count;
        var matrice = new List<double[]>(); // Colonnes 0..n-1 = variables, n = constante X, n+1 = constante Y

        foreach (var line in lignesBrutes)
        {
            var p = line.Split(' ');
            var eq = new double[n + 2];
            if (p[2] == "at")
            {
                var xy = p[3].Split(',');
                eq[GetId(p[0])] = 1;
                eq[n] = double.Parse(xy[0]);
                eq[n + 1] = double.Parse(xy[1]);
            }
            else if (p[2] == "between")
            {
                eq[GetId(p[0])] = 2;
                eq[GetId(p[3])] = -1;
                eq[GetId(p[5])] = -1;
            }
            else
            {
                var dxy = p[2].Split(',');
                eq[GetId(p[0])] = 1;
                eq[GetId(p[4])] = -1;
                eq[n] = double.Parse(dxy[0]);
                eq[n + 1] = double.Parse(dxy[1]);
            }
            matrice.Add(eq);
        }

        // Élimination de Gauss-Jordan
        int lignePivot = 0;
        var pivotCol = new int[n];
        Array.Fill(pivotCol, -1);

        for (int col = 0; col < n && lignePivot < matrice.Count; col++)
        {
            int sel = -1;
            for (int i = lignePivot; i < matrice.Count; i++)
                if (Math.Abs(matrice[i][col]) > 1e-9) { sel = i; break; }

            if (sel == -1) continue;

            (matrice[lignePivot], matrice[sel]) = (matrice[sel], matrice[lignePivot]);
            double div = matrice[lignePivot][col];
            for (int j = col; j <= n + 1; j++) matrice[lignePivot][j] /= div;

            for (int i = 0; i < matrice.Count; i++)
            {
                if (i != lignePivot && Math.Abs(matrice[i][col]) > 1e-9)
                {
                    double facteur = matrice[i][col];
                    for (int j = col; j <= n + 1; j++)
                        matrice[i][j] -= facteur * matrice[lignePivot][j];
                }
            }
            pivotCol[col] = lignePivot++;
        }

        int idX = GetId("X");
        int rX = pivotCol[idX];
        Console.WriteLine($"X : ({Math.Round(matrice[rX][n])}, {Math.Round(matrice[rX][n + 1])})");

        // => X : (15699,13150)


        // Recherche des coordonnées de X

        (int, int) locationX = (0, 0);
        string mirror = "X";

        try
        {
            if (locationsMap.ContainsKey("X"))
                locationX = locationsMap["X"];
            
            locationX = GetCoordinates(mirror);
        }
        catch (Exception e)
        {
            Console.WriteLine($"ERREUR : {e.Message}");
            locationX = ExploreMirrorAlternatives(mirror);
        }

        Console.WriteLine($"Le résultat de la seconde étoile est {locationX.Item1},{locationX.Item2}");
    }


    //// FONCTIONS

    public (int, int) GetCoordinates(string instructionkey)
    {
        (string, string) instructionvalue = instructions[instructionkey];
        return GetCoordinates(instructionkey, instructionvalue);
    }

    public (int, int) GetCoordinates(string instructionkey, (string, string) currentvalue)
    {
        string type = currentvalue.Item1;
        string content = currentvalue.Item2;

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

    public int AddLocationsWithMirrorValues()
    {
        int additions = 0;
        foreach ((string, string) mirrorValue in mirrorValuesHashSet)
        {
            // On récupère la ou les clés ayant une vleur miroir dans instructions
            HashSet<string> mirrorKeys = instructions.Where(dico => dico.Value.Equals(mirrorValue)).Select(dico => dico.Key).ToHashSet();
            // On fait la même chose dans doublons
            if (allDoublonsValues.Contains(mirrorValue))
                mirrorKeys.UnionWith(doublons.Where(dico => dico.Value.Contains(mirrorValue)).Select(dico => dico.Key));

            string referencekey = mirrorKeys.Where(k => locationsMap.ContainsKey(k)).FirstOrDefault();
            if (referencekey != null)
            {
                additions = mirrorKeys.Count - mirrorKeys.Count(k => locationsMap.ContainsKey(k));
                foreach (string mirrorkey in mirrorKeys)
                {
                    locationsMap[mirrorkey] = locationsMap[referencekey];
                }
            }
        }
        return additions;
    }

    public int AddLocationsFromBetween()
    {
        int additions = 0;

        foreach (var betweentrio in betweenTriosHashSet)
        {
            string mapped1, mapped2, unknown;
            int mapped1X, mapped1Y, mapped2X, mapped2Y;
            if (locationsMap.ContainsKey(betweentrio.Item1))
            {
                mapped1 = betweentrio.Item1;
                if (locationsMap.ContainsKey(betweentrio.Item2) && locationsMap.ContainsKey(betweentrio.Item3))
                    continue;

                else if (locationsMap.ContainsKey(betweentrio.Item2) || locationsMap.ContainsKey(betweentrio.Item3))
                {
                    if (locationsMap.ContainsKey(betweentrio.Item2))
                    {
                        mapped2 = betweentrio.Item2;
                        unknown = betweentrio.Item3;
                    }
                    else
                    {
                        mapped2 = betweentrio.Item3;
                        unknown = betweentrio.Item2;
                    }

                    mapped1X = locationsMap[mapped1].Item1;
                    mapped1Y = locationsMap[mapped1].Item2;
                    mapped2X = locationsMap[mapped2].Item1;
                    mapped2Y = locationsMap[mapped2].Item2;

                    locationsMap.Add(unknown, ((2 * mapped1X) - mapped2X, (2 * mapped1Y) - mapped2Y));
                    additions++;
                }
            }
            else
            {
                if (locationsMap.ContainsKey(betweentrio.Item2) && locationsMap.ContainsKey(betweentrio.Item3))
                {
                    unknown = betweentrio.Item1;
                    mapped1 = betweentrio.Item2;
                    mapped2 = betweentrio.Item3;

                    mapped1X = locationsMap[mapped1].Item1;
                    mapped1Y = locationsMap[mapped1].Item2;
                    mapped2X = locationsMap[mapped2].Item1;
                    mapped2Y = locationsMap[mapped2].Item2;

                    locationsMap.Add(unknown, ((mapped1X + mapped2X)/ 2, (mapped1Y + mapped2Y)/ 2));
                    additions++;
                }
            }
        }

        return additions;
    }

    // Fonction ExploreMirrorAlternatives

    public (int, int) ExploreMirrorAlternatives(string instructionkey)
    {
        if (locationsMap.ContainsKey(instructionkey))
            return locationsMap[instructionkey];

        // On cherche la clé qui possède la même valeur erronée, et ensuite son doublon pour continuer avec la nouvelle valeur

        string mirror = instructionkey;
        string newkey = string.Empty;
        (string, string) mirrorValue = instructions[instructionkey];
        (string, string) newvalue = default;

        // On cherche une autre clé ayant la même valeur erronée
        if (mirrorValuesHashSet.Contains(mirrorValue))
        {
            newkey = instructions.Where(dico => dico.Value.Item1.Equals(mirrorValue.Item1) && dico.Value.Item2.Equals(mirrorValue.Item2) && !dico.Key.Equals(mirror)).Select(dico => dico.Key).FirstOrDefault();

            if (newkey == null)
                newkey = doublons.Where(dico => dico.Value.Contains(mirrorValue) && !dico.Key.Equals(mirror)).Select(dico => dico.Key).FirstOrDefault();

            if (newkey != null && locationsMap.ContainsKey(newkey))
                return locationsMap[newkey];
        }

        // On lui cherche une seconde valeur pour lui trouver une nouvelle clé miroir 
        if (doublons.ContainsKey(newkey) && doublons[newkey].Count == 2)
        {
            newvalue = doublons
                 .Where(dico => dico.Key.Equals(newkey))
                 .SelectMany(dico => dico.Value)
                 .FirstOrDefault(paire => !paire.Equals(mirrorValue));
        }
        else if (doublons.ContainsKey(newkey))
        {
            // Gestion si nécessaire des cas de triplets
            throw new Exception("Présence de triplet dans les références");
        }
        else
        {
            // Si la nouvelle clé n'a pas de doublon en tant que clé on la cherche en tant que référence dans les valeurs du dictionnaire
            List<string> referencesOfNewkey = instructions.Where(dico => !dico.Value.Item1.Equals("at") && (dico.Value.Item2.Split(" ")[0].Equals(newkey) || dico.Value.Item2.Split(" ")[1].Equals(newkey))).Select(dico => dico.Key).ToList();

            foreach (string originkey in referencesOfNewkey)
            {
                if (instructions[originkey].Item1.Equals("distant"))
                {
                    // On traite les cas de référence directe (RQV is -21,-4 from WS) dans instructions

                    newvalue.Item1 = "distant";
                    int newX = -int.Parse(instructions[originkey].Item2.Split(" ")[1].Split(",")[0]);
                    int newY = -int.Parse(instructions[originkey].Item2.Split(" ")[1].Split(",")[1]);
                    newvalue.Item2 = $"{originkey} {newX},{newY}";
                    break;      // On s'arrête à la première occurrence valide trouvée
                }
                else
                {
                    // Gestion si nécessaire des références between
                    throw new Exception("Présence de référence Between");
                }
            }

            if (referencesOfNewkey.Count == 0)
            {
                // Recherche des références dans doublons si aucune n'a été trouvée dans instructions
                List<string> referencesDistantInDoublons = doublons.Where(dico => dico.Value.Any(tuple => tuple.Item1.Equals("distant") && tuple.Item2.Split(" ")[0].Equals(newkey))).Select(dico => dico.Key).ToList();

                if (referencesDistantInDoublons.Count > 0)
                {
                    foreach (string originkey in referencesDistantInDoublons)
                    {
                        // On traite les cas de référence directe (RQV is -21,-4 from WS) dans les doublons

                        newvalue.Item1 = "distant";
                        int newX = -int.Parse(instructions[originkey].Item2.Split(" ")[1].Split(",")[0]);
                        int newY = -int.Parse(instructions[originkey].Item2.Split(" ")[1].Split(",")[1]);
                        newvalue.Item2 = $"{originkey} {newX},{newY}";
                        break;      // On s'arrête à la première occurrence valide trouvée                    
                    }

                    referencesOfNewkey.AddRange(referencesDistantInDoublons);
                }
                else
                {
                    List<string> referencesBetweentInDoublons = doublons.Where(dico => dico.Value.Any(tuple => tuple.Item1.Equals("between") && (tuple.Item2.Split(" ")[0].Equals(newkey) || tuple.Item2.Split(" ")[1].Equals(newkey)))).Select(dico => dico.Key).ToList();

                    // Gestion si nécessaire des références between dans les doublons
                    if (referencesBetweentInDoublons.Count > 0)
                        throw new Exception("Présence de référence Between dans les doublons");
                }
            }

            // Situations non gérées
            if (referencesOfNewkey.Count == 0)
                throw new Exception($"Aucune clé ne se réfère de façon secondaire à {newkey} dans instructions");
            else if (referencesOfNewkey.Count > 1)
                throw new Exception($"Attention plus d'une clé se réfère de façon secondaire à {newkey} dans instructions");
        }

        // On arrive ici avec une nouvelle clé qui prend la place de la précédente dans la recherche
        // On permute les valeurs entre doublons et instructions, pour continuer avec la nouvelle valeur

        if (!doublons.ContainsKey(newkey))
        {
            doublons[newkey] = new List<(string, string)>();
            doublons[newkey].Add(instructions[newkey]);
        }
        doublons[newkey].Add(newvalue);
        instructions[newkey] = newvalue;

        try
        {
            return GetCoordinates(newkey);
        }
        catch (Exception e)
        {
            Console.WriteLine($"Erreur : {e.Message}");
            return ExploreMirrorAlternatives(newkey);
        }

        throw new Exception($"Aucune valeur miroir valide n'a été trouvée pour la clé {instructionkey}");
    }
}
