namespace Puzzles.Core;

public class Day9_PeacefulParlor : IPuzzle      // Glacier paisible
{
    public string Nom => GetType().Name;
    public string inputFile => Nom + ".txt";
    //public string inputFile => Nom + "_Test.txt";
    private readonly char[] tilesChars = ['|', '-', 'F', '7', 'L', 'J'];

    public async Task ResoudreAsync(IPuzzleIO io)
    {
        string inputPath = Path.Combine(AppContext.BaseDirectory, "Puzzles", "Inputs", inputFile);
        List<string> lines = File.ReadLines(inputPath).ToList();
        int lineWidth = lines[0].Length, linesCount = lines.Count;

        // Cartographie des directions possibles pour chaque case

        char tileNature = default;
        List<List<int[]>> tilePossibilitiesMap = new List<List<int[]>>();
        for (int j = 0; j < linesCount; j++)
        {
            List<int[]> currentj = new List<int[]>();
            for (int i = 0; i < lineWidth; i++)
            {
                tileNature = lines[j][i];
                currentj.Add(GetTilePossibilities(tileNature));
            }
            tilePossibilitiesMap.Add(currentj);
        }

        // Peuplement de la carte-mère

        bool hasChanged = true;
        List<List<char>> mainboard = lines.Select(s => s.ToList()).ToList();
        while (hasChanged)
        {
            hasChanged = false;
            for (int j = 0; j < linesCount; j++)
            {
                List<char> currentj = new List<char>();
                for (int i = 0; i < lineWidth; i++)
                {
                    tileNature = mainboard[j][i];
                    if (tileNature == '.')      // Sa valeur est encore inconnue
                    {
                        int[] tilePossibilities = new int[4];       // up, down, left, right
                        tilePossibilities[0] = (j == 0 ? 0 : (tilePossibilitiesMap[j - 1][i])[1]);
                        tilePossibilities[1] = (j == linesCount - 1 ? 0 : (tilePossibilitiesMap[j + 1][i])[0]);
                        tilePossibilities[2] = (i == 0 ? 0 : (tilePossibilitiesMap[j][i - 1])[3]);
                        tilePossibilities[3] = (i == lineWidth - 1 ? 0 : (tilePossibilitiesMap[j][i + 1])[2]);

                        int[] damagedSurroundings = new int[4];       // up, down, left, right
                        damagedSurroundings[0] = (j == 0 ? 0 : (mainboard[j - 1][i] == '.' ? 1 : 0));
                        damagedSurroundings[1] = (j == linesCount - 1 ? 0 : (mainboard[j + 1][i] == '.' ? 1 : 0));
                        damagedSurroundings[2] = (i == 0 ? 0 : (mainboard[j][i - 1] == '.' ? 1 : 0));
                        damagedSurroundings[3] = (i == lineWidth - 1 ? 0 : (mainboard[j][i + 1] == '.' ? 1 : 0));

                        int damaged = damagedSurroundings.Sum();

                        if ((tilePossibilities.Sum() == 2) || (tilePossibilities.Sum() - damaged == 2))
                        {
                            // Elimination des points endommagés pour ne garder que deux directions connues

                            int[] uniqueOption = new int[4];
                            if (tilePossibilities.Sum() == 2)
                            {
                                uniqueOption[0] = tilePossibilities[0];
                                uniqueOption[1] = tilePossibilities[1];
                                uniqueOption[2] = tilePossibilities[2];
                                uniqueOption[3] = tilePossibilities[3];
                            }
                            else
                            {
                                uniqueOption[0] = tilePossibilities[0] - damagedSurroundings[0];
                                uniqueOption[1] = tilePossibilities[1] - damagedSurroundings[1];
                                uniqueOption[2] = tilePossibilities[2] - damagedSurroundings[2];
                                uniqueOption[3] = tilePossibilities[3] - damagedSurroundings[3];
                            }

                            tileNature = GetTileNature(uniqueOption);
                            tilePossibilitiesMap[j][i] = GetTilePossibilities(tileNature);
                            hasChanged = true;
                        }
                    }
                    currentj.Add(tileNature);
                }
                mainboard[j] = currentj;
            }
        }
        //PrintMainboard(mainboard);

        //// Deuxième étoile
        //// Mise en oeuvre de la méthode Union-Find élaborée par Gemini

        // Initialisation du Union-Find pour les tuiles déjà résolues

        int activeTilesCount = 0;
        int tilesCount = linesCount * lineWidth;
        int[] racines = new int[tilesCount];

        for (int j = 0; j < linesCount; j++)
        {
            for (int i = 0; i < lineWidth; i++)
            {
                int id = j * lineWidth + i;
                racines[id] = id;
                if (mainboard[j][i] != '#')
                {
                    activeTilesCount++;
                }
            }
        }

        // Fusion de toutes les tuiles déjà résolues qui peuvent être associées

        int networksCount = activeTilesCount;
        List<(int j, int i)> damagedTiles = new List<(int j, int i)>();

        for (int j = 0; j < linesCount; j++)
        {
            for (int i = 0; i < lineWidth; i++)
            {
                char tile = mainboard[j][i];

                if (tile == '#')
                    continue;

                if (tile == '.')
                    damagedTiles.Add((j, i));
                else
                {
                    int id = j * lineWidth + i;
                    int[] possibilities = GetTilePossibilities(tile);

                    // Vérification vers le bas et vers la droite pour éviter les doublons
                    if (possibilities[1] == 1 && j + 1 < linesCount && mainboard[j + 1][i] != '.')  // Vers le bas
                    {
                        if (Union(racines, id, (j + 1) * lineWidth + i))
                            networksCount--;
                    }
                    if (possibilities[3] == 1 && i + 1 < lineWidth && mainboard[j][i + 1] != '.')   // Vers la droite
                    {
                        if (Union(racines, id, j * lineWidth + (i + 1)))
                            networksCount--;
                    }
                }
            }
        }

        // Lancement de la recherche récursive sur les cases '.' restantes

        List<List<char>> completeMainboard = mainboard.Select(ligne => new List<char>(ligne)).ToList();
        FillUpMainboard(completeMainboard, damagedTiles, 0, racines, networksCount, linesCount, lineWidth);

        // Calcul du coût de l'impression de la carte-mère

        long mainboardSum = GetMainboardSum(mainboard);
        long completeMainboardSum = GetMainboardSum(completeMainboard);

        Console.WriteLine($"Le temps o'impression de la carte-mère est égal à {mainboardSum} microsecondes");
        Console.WriteLine($"Le temps o'impression de la carte-mère complète est égal à {completeMainboardSum} microsecondes");
    }

    public int[] GetTilePossibilities(char tileNature)
    {
        int[] tilePossibilities = new int[4];
        switch (tileNature)
        {
            case '|':
                tilePossibilities = [1, 1, 0, 0];
                break;

            case '-':
                tilePossibilities = [0, 0, 1, 1];
                break;

            case 'F':
                tilePossibilities = [0, 1, 0, 1];
                break;

            case '7':
                tilePossibilities = [0, 1, 1, 0];
                break;

            case 'L':
                tilePossibilities = [1, 0, 0, 1];
                break;

            case 'J':
                tilePossibilities = [1, 0, 1, 0];
                break;

            case '#':
                tilePossibilities = [0, 0, 0, 0];
                break;

            case '.':
                tilePossibilities = [1, 1, 1, 1];
                break;

            default:
                break;
        }
        return tilePossibilities;
    }

    public char GetTileNature(int[] tilePossibilities)
    {
        char tileNature = default;
        switch (tilePossibilities)
        {
            case [1, 1, 0, 0]:
                tileNature = '|';
                break;

            case [0, 0, 1, 1]:
                tileNature = '-';
                break;

            case [0, 1, 0, 1]:
                tileNature = 'F';
                break;

            case [0, 1, 1, 0]:
                tileNature = '7';
                break;

            case [1, 0, 0, 1]:
                tileNature = 'L';
                break;

            case [1, 0, 1, 0]:
                tileNature = 'J';
                break;

            default:
                break;
        }
        return tileNature;
    }

    public long GetMainboardSum(List<List<char>> mainboard)
    {
        long mainboardSum = 0;
        for (int j = 0; j < mainboard.Count; j++)
        {
            for (int i = 0; i < mainboard[j].Count; i++)
            {
                int tileFactor = 0;
                char tileNature = mainboard[j][i];
                switch (tileNature)
                {
                    case '|':
                        tileFactor = 2;
                        break;

                    case '-':
                        tileFactor = 3;
                        break;

                    case 'F':
                        tileFactor = 5;
                        break;

                    case '7':
                        tileFactor = 7;
                        break;

                    case 'L':
                        tileFactor = 11;
                        break;

                    case 'J':
                        tileFactor = 13;
                        break;

                    default:
                        break;
                }
                long positionFactor = tileFactor * (1 + j + i * 1000);
                mainboardSum += positionFactor;
            }
        }
        return mainboardSum;
    }

    public void PrintMainboard(List<List<char>> mainboard)
    {
        Console.WriteLine();
        for (int j = 0; j < mainboard.Count; j++)
        {
            Console.Write(' ');
            for (int i = 0; i < mainboard[j].Count; i++)
            {
                Console.Write(mainboard[j][i]);
            }
            Console.Write("\n");
        }
        Console.WriteLine();
    }

    // Méthodes Union-Find

    private bool Union(int[] racine, int a, int b)
    {
        int rootA = Find(racine, a);
        int rootB = Find(racine, b);

        if (rootA == rootB)     // Déjà dans le même groupe
            return false;

        racine[rootA] = rootB;
        return true;
    }

    private int Find(int[] racine, int x)
    {
        if (racine[x] != x)
        {
            racine[x] = Find(racine, racine[x]);    // Compression de chemin
        }
        return racine[x];
    }

    private bool FillUpMainboard(
        List<List<char>> mainboardInProgress,
        List<(int j, int i)> damagedTiles,
        int index,
        int[] racines,
        int networksCount,
        int linesCount,
        int lineWidth
        )
    {

        // Situation finale quand toutes les cases '.' ont été remplies
        if (index == damagedTiles.Count)
        {
            // Valide uniquement si tout forme 1 seul réseau fermé
            return networksCount == 1;
        }

        (int j, int i) = damagedTiles[index];
        int currentId = j * lineWidth + i;
        bool isLastTile = (index == damagedTiles.Count - 1);

        foreach (char candidate in tilesChars)
        {
            int[] possibilities = GetTilePossibilities(candidate);

            // Vérification que les deux connexions de la tuile candidate sont compatibles avec ses quatre voisines
            if (!IsValidPlacement(mainboardInProgress, j, i, possibilities, linesCount, lineWidth))
                continue;

            // Simulation des unions sur une copie du tableau racines pour pouvoir annuler facilement
            int[] newRacines = racines.ToArray();
            int newCount = networksCount;
            bool isPrematureLoop = false;

            // Décalages = up, down, left, right
            (int dj, int di)[] offsets = [(-1, 0), (+1, 0), (0, -1), (0, +1)];

            for (int o = 0; o < offsets.Count(); o++)
            {
                if (possibilities[o] == 0)
                    continue;

                int nj = j + offsets[o].dj;
                int ni = i + offsets[o].di;

                // Si le voisin est déjà identifié, mise en oeuvre d'une Union
                if (mainboardInProgress[nj][ni] != '.')
                {
                    int voisin = nj * lineWidth + ni;
                    if (!Union(newRacines, currentId, voisin))
                    {
                        // Si Union renvoie false, les deux cases étaient déjà reliées
                        // Dans ce cas il est interdit de fermer la boucle, sauf si c'est la toute dernière
                        if (!isLastTile || newCount > 1)
                        {
                            isPrematureLoop = true;
                            break;
                        }
                    }
                    else
                        newCount--;
                }
            }

            if (isPrematureLoop)
                continue;

            // Qualification de la tuile avant de passer à la case '.' suivante
            mainboardInProgress[j][i] = candidate;

            if (FillUpMainboard(mainboardInProgress, damagedTiles, index + 1, newRacines, newCount, linesCount, lineWidth))
            {
                return true;    // Solution trouvée
            }
            // Sinon backtrack : annulation et essai avec le symbole suivant
            mainboardInProgress[j][i] = '.';
        }

        return false;
    }

    private bool IsValidPlacement(List<List<char>> mainboardInProgress, int j, int i, int[] possibilities, int linesCount, int lineWidth)
    {
        // Vérification du Haut (0)
        if (j == 0)
        {
            if (possibilities[0] == 1)
                return false;
        }
        else if (mainboardInProgress[j - 1][i] != '.')
        {
            int neighborDown = GetTilePossibilities(mainboardInProgress[j - 1][i])[1];
            if (possibilities[0] != neighborDown)
                return false;
        }

        // Vérification du Bas (1)
        if (j == linesCount - 1)
        {
            if (possibilities[1] == 1)
                return false;
        }
        else if (mainboardInProgress[j + 1][i] != '.')
        {
            int neighborUp = GetTilePossibilities(mainboardInProgress[j + 1][i])[0];
            if (possibilities[1] != neighborUp)
                return false;
        }

        // Vérification de Gauche (2)
        if (i == 0)
        {
            if (possibilities[2] == 1)
                return false;
        }
        else if (mainboardInProgress[j][i - 1] != '.')
        {
            int neighborRight = GetTilePossibilities(mainboardInProgress[j][i - 1])[3];
            if (possibilities[2] != neighborRight)
                return false;
        }

        // Vérification de Droite (3)
        if (i == lineWidth - 1)
        {
            if (possibilities[3] == 1)
                return false;
        }
        else if (mainboardInProgress[j][i + 1] != '.')
        {
            int neighborLeft = GetTilePossibilities(mainboardInProgress[j][i + 1])[2];
            if (possibilities[3] != neighborLeft)
                return false;
        }

        return true;
    }
}
