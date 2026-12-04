namespace Puzzles.Core;

public class Day0_Model //: IPuzzle       //
{
    public string Nom => GetType().Name;
    public string inputFile => Nom + ".txt";

    public async Task ResoudreAsync(IPuzzleIO io)
    {
        //string inputPath = Path.Combine(AppContext.BaseDirectory, "Puzzles", "Inputs", inputFile);
        //string inputText = File.ReadAllText(inputPath);

        //foreach (string line in File.ReadLines(inputPath))
        //{
        //}

        int result = 0;
        Console.WriteLine("Le résultat de la première étoile est " + result);
    }
}
