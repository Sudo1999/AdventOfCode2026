using System.Linq.Expressions;

namespace Puzzles.Core;

public class Day3_FoggyForest : IPuzzle       // (Forêt brumeuse)
{
    public string Nom => GetType().Name;
    public string inputFile => Nom + ".txt";
    //public string inputFile => Nom + "_Test.txt";

    public async Task ResoudreAsync(IPuzzleIO io)
    {
        string inputPath = Path.Combine(AppContext.BaseDirectory, "Puzzles", "Inputs", inputFile);

        char c;
        int x = 0, y = 0;   // x = index horizontal, y = index vertical
        Dictionary<(int, int), char> mapgrid = new Dictionary<(int, int), char>();
        List<(int, int)> treesgrid = new List<(int, int)>();
        foreach (string line in File.ReadLines(inputPath))
        {
            for (x = 0; x < line.Length; x++) {
                mapgrid.Add((x, y), line[x]);

                if (line[x] == '#')
                    treesgrid.Add((x, y));
            }
            y++;
        }
        // A la fin du foreach x a la valeur de width et y a la valeur de height

        // Première étoile

        int carrestrouves = 0;
        for (int j = 0; j < y - 1; j++)
        {
            // Pour chaque ligne on récupère les arbres de la ligne
            List<(int, int)> treesinline = new List<(int, int)>();
            for (int i = 0; i < x; i++)
            {
                if (mapgrid[(i, j)] == '#')
                {
                    treesinline.Add((i, j));
                }
            }

            if (treesinline.Count < 2)
                continue;

            // Si deux arbres ont une correspondance verticale en carré, on l'ajoute au compteur
            for (int treeindex = 0; treeindex < treesinline.Count - 1; treeindex++)
            {
                int leftindex = treesinline[treeindex].Item1;
                int upindex = treesinline[treeindex].Item2;

                int pairindex = treeindex + 1;
                while (pairindex < treesinline.Count)
                {
                    int righttindex = treesinline[pairindex].Item1;
                    int ecart = righttindex - leftindex;
                    int downindex = upindex + ecart;

                    if (downindex < y)
                    {
                        if (mapgrid[(leftindex, downindex)] == '#')
                        {
                            if (mapgrid[(righttindex, downindex)] == '#')
                                carrestrouves++;
                        }
                    }
                    pairindex++;                    
                }
            }
        }

        // Seconde étoile

        int carresrotatifs = 0;

        // Pour chaque arbre on récupère toutes les relations possibles avec les autres arbres
        HashSet<((int, int), (int, int))> relativepairs = new HashSet<((int, int), (int, int))>();

        foreach (var (gridindex, tuple) in treesgrid.Index())     // La liste treesgrid contient tous les arbres de mapgrid
        {
            int treex = tuple.Item1;
            int treey = tuple.Item2;

            for (int i = gridindex + 1; i < treesgrid.Count; i ++)
            {
                int w = treesgrid[i].Item1 - treex;
                int h = treesgrid[i].Item2 - treey;

                relativepairs.Add((tuple, (w, h)));
            }
        }

        int nextx = 0, nexty = 0;
        (int x, int y) nexttree;
        foreach (var (gridindex, tuple) in relativepairs.Index())   // Toutes les relations de tous les arbres entre eux
        {
            // Premier arbre
            (int x, int y) tree = tuple.Item1;
            (int w, int h) move = tuple.Item2;

            // Deuxième arbre
            nextx = tree.x + move.w;
            nexty = tree.y + move.h;
            nexttree = (nextx, nexty);

            if (!relativepairs.Contains((nexttree, (-move.h, move.w))))
                continue;

            // Troisième arbre (on remonte dans la carte)
            nextx = nexttree.x - move.h;
            nexty = nexttree.y + move.w;
            nexttree = (nextx, nexty);
            (int, int) uptree = (nextx - move.w, nexty - move.h);

            if (!relativepairs.Contains((uptree, (move.w, move.h))))    // L'arbre du dessus contient la liaison
                continue;

            // Quatrième arbre (on remonte dans la carte)
            nextx = uptree.Item1;
            nexty = uptree.Item2;
            nexttree = uptree;
            uptree = (nextx + move.h, nexty - move.w);

            if (!relativepairs.Contains((uptree, (-move.h, move.w))))   // L'arbre du dessus (le premier) contient la liaison
                continue;

            // Enregistremenent du carré
            carresrotatifs++;
        }

        Console.WriteLine("Le résultat de la première étoile est " + carrestrouves);
        Console.WriteLine("Le résultat de la seconde étoile est " + carresrotatifs);
    }
}
