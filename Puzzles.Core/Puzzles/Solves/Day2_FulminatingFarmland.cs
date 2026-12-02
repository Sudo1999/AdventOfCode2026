namespace Puzzles.Core;

public class Day2_FulminatingFarmland : IPuzzle     // (Terres agricoles fulgurantes)
{
    public string Nom => GetType().Name;
    public string inputFile => Nom + ".txt";

    // Première partie :
    //public string inputText => "obbvb";     // 16
    //public string inputText => "roygbv";     // 11
    //public string inputText => "vbgyor";     // 30
    //public string inputText => "vvvvvv";     // 35
    // Seconde partie :
    //public string inputText => "rybryb";                // 32
    //public string inputText => "vrvbvg";                // 33
    //public string inputText => "groovyyoyo";            // 55
    //public string inputText => "roygbvroygbvroygbv";    // 103

    public async Task ResoudreAsync(IPuzzleIO io)
    {
        string inputPath = Path.Combine(AppContext.BaseDirectory, "Puzzles", "Inputs", inputFile);
        string inputText = File.ReadAllText(inputPath);

        int c1int, c2int;
        char c1char, c2char;
        char[] letters = new char[] { 'r', 'o', 'y', 'g', 'b', 'v' };
        Dictionary<(char, char), int> pairValue = new Dictionary<(char, char), int>();

        for (int i = 0; i < letters.Length; i++)
        {
            c1int = i + 1;
            c1char = letters[i];

            for (int j = 0; j < letters.Length; j++)
            {
                c2int = j + 1;
                c2char = letters[j];

                switch (c2int - c1int) {
                    case 0:
                        pairValue.Add((c1char, c2char), 6);
                        break;
                    case > 0:
                        pairValue.Add((c1char, c2char), c2int - c1int);
                        break;
                    case < 0:
                        pairValue.Add((c1char, c2char), (6 - c1int + c2int));
                        break;
                }
            }
        }

        // Première étoile

        int result1 = 0;
        string fromStartInput = "r" + inputText;
        for (int i = 0; i < fromStartInput.Length - 1; i++)
        {
            char c1 = fromStartInput[i];
            char c2 = fromStartInput[i + 1];
            int value = pairValue[(c1, c2)];
            result1 += value;
        }

        // Seconde étoile

        int result2 = 0;
        string order = "rvbgyo";         // "roygbv";
        string orderedInput = string.Concat(fromStartInput.OrderBy(c => order.IndexOf(c)));
        for (int i = 0; i < orderedInput.Length - 1; i++)
        {
            char c1 = orderedInput[i];
            char c2 = orderedInput[i + 1];
            int value = pairValue[(c1, c2)];
            result2 += value;
        }

        Console.WriteLine("Le résultat de la première étoile est " + result1);
        Console.WriteLine("Le résultat de la seconde étoile est " + result2);
    }
}
