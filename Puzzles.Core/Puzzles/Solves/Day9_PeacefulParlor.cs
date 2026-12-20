using System.Security.Cryptography.X509Certificates;

namespace Puzzles.Core;

public class Day9_PeacefulParlor : IPuzzle      // Glacier paisible
{
    public string Nom => GetType().Name;
    //public string inputFile => Nom + ".txt";
    public string inputFile => Nom + "_Test.txt";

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

        // Deuxième étoile

        List<List<char>> completeMainboard = mainboard.Select(ligne => new List<char>(ligne)).ToList();



        // Calcul du coût de l'impression de la carte-mère

        long mainboardSum = GetMainboardSum(mainboard);
        long completeMainboardSum = GetMainboardSum(completeMainboard);

        Console.WriteLine($"Le temps d'impression de la carte-mère est égal à {mainboardSum} microsecondes");
        Console.WriteLine($"Le temps d'impression de la carte-mère complète est égal à {completeMainboardSum} microsecondes");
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
}
