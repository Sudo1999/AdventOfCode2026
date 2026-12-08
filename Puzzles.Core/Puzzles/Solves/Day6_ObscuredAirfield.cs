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

        // Les angles
        List<(string, HashSet<string>)> angles = completeDictionary.Where(paire => paire.Value.Count == 2)
            .Select(paire => (paire.Key, paire.Value)).ToList();

        /* Les angles :
        315 - 1150, 59
        1388 - 1126, 1154
        1543 - 1332, 1371
        1346 - 1357, 611 */

        /* Les ids localisés et celui à trouver :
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

        // Création d'une LinkedList

        // Classement par le x puis par le y => rangées verticales par rangées verticales
        Dictionary<string, (int, int)> allCoordinatesTriees = allCoordinates
            .OrderBy(paire => paire.Value.Item1)
            .ThenBy(paire => paire.Value.Item2)
            .ToDictionary(paire => paire.Key, paire => paire.Value);

        LinkedList<(string, (int, int))> linkedLights = new LinkedList<(string, (int, int))>();
        foreach (var paire in allCoordinatesTriees.OrderBy(p => p.Value.Item1).ThenBy(p => p.Value.Item2))
        {
            linkedLights.AddLast((paire.Key, (paire.Value.Item1, paire.Value.Item2)));
        }

        LinkedListNode<(string, (int, int))> currentnode = null;
        LinkedListNode<(string, (int, int))> nextnode = null;

        // Les rangées verticales 0, 1, 39, 40 sont complètes => on commence à la rangée x = 2

        for (int i = 2; i < oneLineLights - 2; i++)
        {
            for (int j = 0; j < oneLineLights; j++)
            {
                // Recherche du noeud en cours
                for (var node = linkedLights.First; node != null; node = node.Next)
                {
                    if (node.Value.Item2 == (i, j))
                    {
                        currentnode = node;
                        break;
                    }
                }
                string currenttkey = currentnode.Value.Item1;
                nextnode = currentnode.Next;

                if (nextnode.Value.Item2.Item1 > i)
                    break;

                if (nextnode.Value.Item2.Item1 == i && nextnode.Value.Item2.Item2 == j + 1)
                    continue;

                // Ici il y a une rupture dans la continuité de linkedLights => Il faut ajouter les lumières manquantes
                if (nextnode.Value.Item2.Item1 == i && nextnode.Value.Item2.Item2 > j + 1)
                {
                    bool nodefound = false;
                    temporaryList = completeDictionary[currenttkey].ToList();     // Quatre ids liés à currentnode
                    foreach (string nodekey in temporaryList)
                    {
                        if (nodefound)
                            break;
                        
                        if (linkedLights.Any(paire => paire.Item1.Equals(nodekey)))
                            continue;

                        List<string> nodeConnections = completeDictionary[nodekey].ToList();
                        foreach (string nodeConnection in nodeConnections)
                        {
                            if (linkedLights.Any(paire => paire.Item1.Equals(nodeConnection) && paire.Item2.Item1 == i - 1 && paire.Item2.Item2 == j + 1))
                            {
                                (string, (int, int)) newnode = (nodekey, (i, j + 1));
                                linkedLights.AddAfter(currentnode, newnode);
                                nodefound = true;
                                break;
                            }
                        }                        
                    }
                }
            }
        }

        //foreach (var (lignt, (x, y)) in linkedLights)
        //    Console.WriteLine($"Light {lignt} = ({x}, {y})");

        allCoordinates = linkedLights.ToDictionary();

        (int, int) xyinitialid1 = allCoordinates["1"];          // (13, 4) => (47,30)
        (int, int) xyinitialid2 = allCoordinates["2"];          // (31, 33) => (29,59)
        (int, int) xyinitialid3 = allCoordinates["3"];          // (4, 9) => (56,35)
        (int, int) xyinitialid2026 = allCoordinates["2026"];    // (29, 23)

        (int, int) xyfinalid1 = (47, 30);
        (int, int) xyfinalid2 = (29, 59);
        (int, int) xyfinalid3 = (56, 35);

        (int, int) distinitiale1to2 = (xyinitialid2.Item1 - xyinitialid1.Item1, xyinitialid2.Item2 - xyinitialid1.Item2);
        (int, int) distinitiale2to3 = (xyinitialid3.Item1 - xyinitialid2.Item1, xyinitialid3.Item2 - xyinitialid2.Item2);
        (int, int) distinitiale3to1 = (xyinitialid1.Item1 - xyinitialid3.Item1, xyinitialid1.Item2 - xyinitialid3.Item2);

        (int, int) distfinale1to2 = (xyfinalid2.Item1 - xyfinalid1.Item1, xyfinalid2.Item2 - xyfinalid1.Item2);
        (int, int) distfinale2to3 = (xyfinalid3.Item1 - xyfinalid2.Item1, xyfinalid3.Item2 - xyfinalid2.Item2);
        (int, int) distfinale3to1 = (xyfinalid1.Item1 - xyfinalid3.Item1, xyfinalid1.Item2 - xyfinalid3.Item2);

        Console.WriteLine($" Distance id1 - id2 : {distinitiale1to2} => {distfinale1to2}");
        Console.WriteLine($" Distance id2 - id3 : {distinitiale2to3} => {distfinale2to3}");
        Console.WriteLine($" Distance id3 - id1 : {distinitiale3to1} => {distfinale3to1}");

        // => Les x ont basculé, avec un zéro à 20, et les y n'ont pas bougé, avec un zéro à 26.

        (int, int) calculid1 = ((40 - xyinitialid1.Item1 + 20), (xyinitialid1.Item2 + 26));
        (int, int) calculid2 = ((40 - xyinitialid2.Item1 + 20), (xyinitialid2.Item2 + 26));
        (int, int) calculid3 = ((40 - xyinitialid3.Item1 + 20), (xyinitialid3.Item2 + 26));
        (int, int) calculid2026 = ((40 - xyinitialid2026.Item1 + 20), (xyinitialid2026.Item2 + 26));

        Console.WriteLine($" Vérification des coordonnées de id1 : {calculid1}");
        Console.WriteLine($" Vérification des coordonnées de id2 : {calculid2}");
        Console.WriteLine($" Vérification des coordonnées de id3 : {calculid3}");
        Console.WriteLine($" Nouvelles coordonnées de id2026 : {calculid2026}");    // (31, 49)

        Console.WriteLine();
        // Attention à la forme ! Pas de parenthèses ni d'espace pour la seconde étoile
        Console.WriteLine($"Le résultat de la première étoile est {middleLight}");
        Console.WriteLine($"$Le résultat de la seconde étoile est {calculid2026.Item1},{calculid2026.Item2}");  // 31,49
    }
}
