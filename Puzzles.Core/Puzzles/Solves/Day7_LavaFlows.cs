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
            foreach ((string, string) locationValue in doublons[location])
            {
                if (locationValue.Equals(instructions[location]))
                    continue;
                else
                {
                    if (locationValue.Item1.Equals("at"))
                    {
                        (int, int) coordonnees = (int.Parse(locationValue.Item2.Split(",")[0]), int.Parse(locationValue.Item2.Split(",")[1]));
                        locationsMap.Add(location, coordonnees);
                    }
                }
            }
        }

        // Duplication inversée de toutes les relations de type distant entre deux points
        // (Annulée plus tard à cause des boucles infinies qui sont créées, mais en conservant les ajouts à locationsMap)

        Dictionary<string, (string, string)> originalinstructions = new Dictionary<string, (string, string)>(instructions);
        Dictionary<string, List<(string, string)>> originaldoublons = doublons.ToDictionary(
            db => db.Key,
            db => new List<(string, string)>(db.Value)
            );

        Dictionary<string, (string, string)> extendsinstructions = new Dictionary<string, (string, string)>();
        Dictionary<string, List<(string, string)>> extendsdoublons = doublons.ToDictionary(
            db => db.Key,
            db => new List<(string, string)>(db.Value)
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
            foreach ((string, string) existantvalue in doublons[existantkey])
            {
                if (existantvalue.Item1.Equals("distant"))
                {
                    string invertedkey = existantvalue.Item2.Split(" ")[0];
                    int invertedX = -int.Parse(existantvalue.Item2.Split(" ")[1].Split(",")[0]);
                    int invertedY = -int.Parse(existantvalue.Item2.Split(" ")[1].Split(",")[1]);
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
        foreach (var keyvaluepair in extendsinstructions)
        {
            instructions[keyvaluepair.Key] = keyvaluepair.Value;
        }

        // Recensement des valeurs miroir (attribuées à plusieurs clés)

        mirrorValuesHashSet = new HashSet<(string, string)>();

        // Valeurs présentes en double dans instructions ou dans instructions et dans doublons
        HashSet<string> selectHashSet;
        foreach ((string, string) locationValue in instructions.Values)
        {
            selectHashSet = new HashSet<string>();
            selectHashSet.UnionWith(instructions.Where(dico => dico.Value.Equals(locationValue)).Select(dico => dico.Key));
            selectHashSet.UnionWith(doublons.Where(db => db.Value.Contains(locationValue)).Select(db => db.Key));

            if (selectHashSet.Count > 1)
                mirrorValuesHashSet.Add(locationValue);
        }

        allDoublonsValues = new List<(string, string)>();
        foreach (List<(string, string)> valuesList in doublons.Values)
        {
            foreach ((string, string) locationValue in valuesList)
            {
                allDoublonsValues.Add(locationValue);
            }
        }
        // Valeurs présentes en double seulement dans doublons
        foreach ((string, string) locationValue in allDoublonsValues)
        {
            if (allDoublonsValues.Where(tuple => tuple.Equals(locationValue)).ToList().Count > 1)
                mirrorValuesHashSet.Add(locationValue);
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

        // Récupération des dictionnaires instructions et doublons originaux pour éviter les boucles infinies
        instructions = new Dictionary<string, (string, string)>(originalinstructions);
        doublons = originaldoublons.ToDictionary(
            db => db.Key,
            db => new List<(string, string)>(db.Value)
            );

        // Mappage des références Between

        betweenTriosHashSet = new HashSet<(string, string, string)>();
        foreach (var keyvaluepair in instructions)
        {
            if (keyvaluepair.Value.Item1.Equals("between"))
            {
                (string, string, string) betweentrio;
                betweentrio.Item1 = keyvaluepair.Key;
                betweentrio.Item2 = keyvaluepair.Value.Item2.Split(" ")[0];
                betweentrio.Item3 = keyvaluepair.Value.Item2.Split(" ")[1];
                betweenTriosHashSet.Add(betweentrio);
            }
        }
        foreach (var keyvaluelist in doublons)
        {
            foreach ((string, string) locationValue in keyvaluelist.Value)
            {
                if (locationValue.Item1.Equals("between"))
                {
                    (string, string, string) betweentrio;
                    betweentrio.Item1 = keyvaluelist.Key;
                    betweentrio.Item2 = locationValue.Item2.Split(" ")[0];
                    betweentrio.Item3 = locationValue.Item2.Split(" ")[1];
                    betweenTriosHashSet.Add(betweentrio);
                }
            }
        }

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

        // Un seul ajout qui locationNumber'en génère plus aucun autre (locationsMap = 250, instructions = 613, doublons = 181
        // (doublons et triplets), allDoublonsValues = 367 = (181 x 2) + 5 triplets)

        // Après ajout des références inversées, locationsMap = 288, instructions = 784, doublons = 309
        // (doublons et triplets), allDoublonsValues = 665 = (309 x 2) + 41 triplets + 3 quadruplets ; mirrorValuesHashSet = 92

        // Après ajout des trios Between, locationsMap = 296

        // A ce stade X locationNumber'a toujours pas de coordonnées :
        //(int, int) locationX = locationsMap["X"];      // => KeyNotFoundException: The given mapped1 'X' was not present in the dictionary


        //// Cette dernière partie du code a été élaborée par Gemini (Modèle du Pivot de Gauss), le puzzle étant insoluble autrement

        List<string> locationNames = new List<string>();
        Dictionary<string, int> locationIndexes = new Dictionary<string, int>();

        int GetId(string locationName)
        {
            if (!locationIndexes.TryGetValue(locationName, out int id))
            {
                id = locationNames.Count;
                locationNames.Add(locationName);
                locationIndexes[locationName] = id;
            }
            return id;
        }

        List<string> rawLines = File.ReadLines(inputPath).ToList();
        foreach (string line in rawLines)
        {
            string[] segments = line.Split(' ');
            GetId(segments[0]);

            if (segments[2] == "between")
            { 
                GetId(segments[3]);
                GetId(segments[5]);
            }
            else if (segments[2] != "at")
                GetId(segments[4]);
        }

        int locationNumber = locationNames.Count;
        List<double[]> matrice = new List<double[]>();

        foreach (string line in rawLines)
        {
            string[] segments = line.Split(' ');
            double[] matriceLine = new double[locationNumber + 2];
            /* 
             * Soit trois positions A, B, C au total :
             * A is at 10,20 => matriceLine = [ 1, 0, 0, 10, 20 ]
             * A is between B and C => matriceLine = [ 2, -1, -1, 0, 0 ]
             * A is +5,-15 from B => matriceLine = [ 1, -1, 0, 5, -15 ]
             * */

            if (segments[2] == "at")
            {
                string[] xy = segments[3].Split(',');
                matriceLine[GetId(segments[0])] = 1;
                matriceLine[locationNumber] = double.Parse(xy[0]);
                matriceLine[locationNumber + 1] = double.Parse(xy[1]);
            }
            else if (segments[2] == "between")
            {
                matriceLine[GetId(segments[0])] = 2;
                matriceLine[GetId(segments[3])] = -1;
                matriceLine[GetId(segments[5])] = -1;
            }
            else
            {
                string[] xy = segments[2].Split(',');
                matriceLine[GetId(segments[0])] = 1;
                matriceLine[GetId(segments[4])] = -1;
                matriceLine[locationNumber] = double.Parse(xy[0]);
                matriceLine[locationNumber + 1] = double.Parse(xy[1]);
            }
            matrice.Add(matriceLine);
        }

        // Élimination de Gauss-Jordan
        int pivotLine = 0;
        int[] pivotColumn = new int[locationNumber];
        Array.Fill(pivotColumn, -1);

        for (int col = 0; col < locationNumber && pivotLine < matrice.Count; col++)
        {
            int sel = -1;
            for (int i = pivotLine; i < matrice.Count; i++)
            {
                if (Math.Abs(matrice[i][col]) > 1e-9)   // 1e-9 = 1 * 10 exposant -9 = 0,000000001
                {               // (Valeur utilisée à la place de 0 pour palier l'imprécision des nombres à virgule)
                    sel = i;
                    break;
                }
            }

            if (sel == -1)
                continue;

            (matrice[pivotLine], matrice[sel]) = (matrice[sel], matrice[pivotLine]);
            double divisor = matrice[pivotLine][col];

            for (int j = col; j <= locationNumber + 1; j++)
                matrice[pivotLine][j] /= divisor;

            for (int i = 0; i < matrice.Count; i++)
            {
                if (i != pivotLine && Math.Abs(matrice[i][col]) > 1e-9)
                {
                    double facteur = matrice[i][col];
                    for (int j = col; j <= locationNumber + 1; j++)
                        matrice[i][j] -= facteur * matrice[pivotLine][j];
                }
            }
            pivotColumn[col] = pivotLine++;
        }

        int idX = GetId("X");
        int rowX = pivotColumn[idX];
        int locationXx = (int)Math.Round(matrice[rowX][locationNumber]);
        int locationXy = (int)Math.Round(matrice[rowX][locationNumber + 1]);


        Console.WriteLine($"Le résultat de la seconde étoile est {locationXx},{locationXy}");
        //return;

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
                    throw new Exception($"La clé {instructionkey} a appelée la clé {locationOne} mais celle-ci locationNumber'existe pas dans le dictionnaire.");
                }
                else if (!instructions.ContainsKey(locationTwo))
                {
                    throw new Exception($"La clé {instructionkey} a appelée la clé {locationTwo} mais celle-ci locationNumber'existe pas dans le dictionnaire.");
                }
                (int, int) coordinatesOne = GetCoordinates(locationOne);
                (int, int) coordinatesTwo = GetCoordinates(locationTwo);
                return ((coordinatesOne.Item1 + coordinatesTwo.Item1) / 2, (coordinatesOne.Item2 + coordinatesTwo.Item2) / 2);

            case "distant":
                string location = content.Split(" ")[0].ToString();
                if (!instructions.ContainsKey(location))
                {
                    throw new Exception($"La clé {instructionkey} a appelée la clé {location} mais celle-ci locationNumber'existe pas dans le dictionnaire.");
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
            foreach ((string, string) locationValue in doublons[location])
            {
                if (locationValue.Equals(instructions[location]))
                    continue;

                else if (locationValue.Item1.Equals("distant"))
                {
                    string reference = locationValue.Item2.Split(" ")[0];

                    if (locationsMap.ContainsKey(reference))
                    {
                        int referenceX = locationsMap[reference].Item1;
                        int relationX = int.Parse(locationValue.Item2.Split(" ")[1].Split(",")[0]);
                        int coordonneeX = referenceX + relationX;

                        int referenceY = locationsMap[reference].Item2;
                        int relationY = int.Parse(locationValue.Item2.Split(" ")[1].Split(",")[1]);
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
            foreach ((string, string) locationValue in doublons[location])
            {
                if (locationValue.Equals(instructions[location]))
                    continue;

                else if (locationValue.Item1.Equals("between"))
                {
                    string referenceOne = locationValue.Item2.Split(" ")[0];
                    string referenceTwo = locationValue.Item2.Split(" ")[1];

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
            // Récupération de la ou des clés associées à la valeur miroir dans instructions
            HashSet<string> mirrorKeys = instructions.Where(dico => dico.Value.Equals(mirrorValue)).Select(dico => dico.Key).ToHashSet();
            // Récupération de la ou des clés associées à la valeur miroir dans doublons
            if (allDoublonsValues.Contains(mirrorValue))
                mirrorKeys.UnionWith(doublons.Where(db => db.Value.Contains(mirrorValue)).Select(db => db.Key));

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

        // Recherche de la clé ayant la même valeur erronée, et ensuite de son doublon pour continuer avec la nouvelle valeur

        string mirror = instructionkey;
        string newkey = string.Empty;
        (string, string) mirrorValue = instructions[instructionkey];
        (string, string) newvalue = default;

        // Recherche de la clé ayant la même valeur erronée
        if (mirrorValuesHashSet.Contains(mirrorValue))
        {
            newkey = instructions.Where(dico => dico.Value.Equals(mirrorValue) && !dico.Key.Equals(mirror)).Select(dico => dico.Key).FirstOrDefault();

            if (newkey == null)
                newkey = doublons.Where(db => db.Value.Contains(mirrorValue) && !db.Key.Equals(mirror)).Select(db => db.Key).FirstOrDefault();

            if (newkey != null && locationsMap.ContainsKey(newkey))
                return locationsMap[newkey];
        }

        // Recherche de son autre valeur dans doublons pour lui trouver une nouvelle clé miroir
        if (doublons.ContainsKey(newkey) && doublons[newkey].Count == 2)
        {
            newvalue = doublons
                 .Where(db => db.Key.Equals(newkey))
                 .SelectMany(db => db.Value)
                 .FirstOrDefault(tuple => !tuple.Equals(mirrorValue));
        }
        else if (doublons.ContainsKey(newkey))
        {
            // Gestion si nécessaire des cas de triplets
            throw new Exception("Présence de triplet dans les références");
        }
        else
        {
            // Si la nouvelle clé locationNumber'a pas de doublon en tant que clé, recherche de sa référence dans les valeurs du dictionnaire
            List<string> referencesOfNewkey = instructions.Where(dico => !dico.Value.Item1.Equals("at") && (dico.Value.Item2.Split(" ")[0].Equals(newkey) || dico.Value.Item2.Split(" ")[1].Equals(newkey))).Select(dico => dico.Key).ToList();

            foreach (string originkey in referencesOfNewkey)
            {
                if (instructions[originkey].Item1.Equals("distant"))
                {
                    // Cas de référence directe (RQV is -21,-4 from WS) dans instructions

                    newvalue.Item1 = "distant";
                    int newX = -int.Parse(instructions[originkey].Item2.Split(" ")[1].Split(",")[0]);
                    int newY = -int.Parse(instructions[originkey].Item2.Split(" ")[1].Split(",")[1]);
                    newvalue.Item2 = $"{originkey} {newX},{newY}";
                    break;      // Arrêt à la première occurrence valide trouvée
                }
                else
                {
                    // Gestion si nécessaire des références between
                    throw new Exception("Présence de référence Between");
                }
            }

            if (referencesOfNewkey.Count == 0)
            {
                // Recherche des références dans doublons si aucune locationNumber'a été trouvée dans instructions
                List<string> referencesDistantInDoublons = doublons.Where(db => db.Value.Any(tuple => tuple.Item1.Equals("distant") && tuple.Item2.Split(" ")[0].Equals(newkey))).Select(db => db.Key).ToList();

                if (referencesDistantInDoublons.Count > 0)
                {
                    foreach (string originkey in referencesDistantInDoublons)
                    {
                        // Cas de référence directe (RQV is -21,-4 from WS) dans doublons

                        newvalue.Item1 = "distant";
                        int newX = -int.Parse(instructions[originkey].Item2.Split(" ")[1].Split(",")[0]);
                        int newY = -int.Parse(instructions[originkey].Item2.Split(" ")[1].Split(",")[1]);
                        newvalue.Item2 = $"{originkey} {newX},{newY}";
                        break;      // Arrêt à la première occurrence valide trouvée                    
                    }

                    referencesOfNewkey.AddRange(referencesDistantInDoublons);
                }
                else
                {
                    List<string> referencesBetweentInDoublons = doublons.Where(db => db.Value.Any(tuple => tuple.Item1.Equals("between") && (tuple.Item2.Split(" ")[0].Equals(newkey) || tuple.Item2.Split(" ")[1].Equals(newkey)))).Select(db => db.Key).ToList();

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

        throw new Exception($"Aucune valeur miroir valide locationNumber'a été trouvée pour la clé {instructionkey}");
    }
}
