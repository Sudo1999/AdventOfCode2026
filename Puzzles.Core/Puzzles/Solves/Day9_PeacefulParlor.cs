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
                    if (tileNature == '.')
                    {
                        int[] tilePossibilities = new int[4];       // up, down, left, right
                        tilePossibilities[0] = (j == 0 ? 0 : (tilePossibilitiesMap[j - 1][i])[1]);
                        tilePossibilities[1] = (j == linesCount - 1 ? 0 : (tilePossibilitiesMap[j + 1][i])[0]);
                        tilePossibilities[2] = (i == 0 ? 0 : (tilePossibilitiesMap[j][i - 1])[3]);
                        tilePossibilities[3] = (i == lineWidth - 1 ? 0 : (tilePossibilitiesMap[j][i + 1])[2]);

                        if (tilePossibilities.Sum() == 2)
                        {
                            tileNature = GetTileNature(tilePossibilities);
                            hasChanged = true;
                        }                        
                    }
                    currentj.Add(tileNature);
                }
                mainboard[j] = currentj;
            }
        }
        PrintMainboard(mainboard);

        // Calcul du coût de l'impression de la carte-mère
        // (il faudra remplacer la référence à lines[j][i] par une référence au tableau complété)

        int mainboardSum = 0;
        for (int j = 0; j < linesCount; j++)
        {
            for (int i = 0; i < lineWidth; i++)
            {
                int tileFactor = 0;
                tileNature = lines[j][i];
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
                int positionFactor = tileFactor * (1 + j + i * 1000);
                mainboardSum += positionFactor;
            }
        }

        Console.WriteLine($"Le temps d'impression de la carte-mère est égal à {mainboardSum} microsecondes");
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

            case [0, 0, 0, 0]:
                tileNature = '#';
                break;

            case [1, 1, 1, 1]:
                tileNature = '.';
                break;

            default:
                break;
        }
        return tileNature;
    }

    public void PrintMainboard(List<List<char>> mainboard)
    {
        Console.WriteLine();
        for (int j = 0; j < mainboard.Count; j++)
        {
            for (int i = 0; i < mainboard[j].Count; i++)
            {
                Console.Write(mainboard[j][i]);
            }
            Console.Write("\n");
        }
    }
}
