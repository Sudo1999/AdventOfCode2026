//Console.WriteLine("Hello, World!");

using Puzzles.ConsoleApp;
using Puzzles.Core;
using System.Globalization;

// Récupération automatique de toutes les classes qui implémentent IPuzzle par le menu Console

// Pour préparer les puzzles à une future migration vers Blazor sans réécrire leur logique, la clé est d'abstraire les entrées et sorties (Console.WriteLine / Console.ReadLine) derrière une interface.
// Si les puzzles appellent directement la classe Console, ils seront impossibles à exécuter sur le web. En injectant un service de communication dans chaque puzzle, le même code C# fonctionnera aussi bien dans le terminal que dans un navigateur.
// Attention ! Dans un projet Console on peut faire Console.ReadLine() pour bloquer le programme et attendre une saisie de l'utilisateur. Mais dans un projet ASP.NET / Blazor, Console.ReadLine() ne fonctionne pas, il n'y a pas de terminal interactif pour l'utilisateur final. Il faut gérer des boutons, des champs de texte web et des événements asynchrones.

// Scan de l'assembly de Puzzles.Core

var numericOrdering = StringComparer.Create(CultureInfo.CurrentCulture, CompareOptions.NumericOrdering);
var puzzles = typeof(IPuzzle).Assembly
    .GetTypes()
    .Where(t => typeof(IPuzzle).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
    .Select(t => (IPuzzle)Activator.CreateInstance(t)!) // Ici ! = opérateur de pardon de nullité (null-forgiving operator) qui affirme que la valeur ne sera pas nulle (comme en TypeScript)
    .OrderBy(p => p.Nom, numericOrdering)
    .ToList();

// Implémentation qui utilise la vraie console (Sans Blazor)
var io = new ConsolePuzzleIO();

while (true)
{
    if (puzzles.Count == 0)
    {
        await io.EcrireLigneAsync(" Aucun puzzle trouvé.");
        break;
    }

    await io.EcrireLigneAsync("\n === ADVENT OF CODE 2026 ===");
    string saisie = await io.LireLigneAsync("\n Saisissez le numéro du puzzle si vous le connaissez,\n" +
        " ou Entrée pour afficher la liste : \n");

    if (saisie == string.Empty)
    {
        await io.EcrireLigneAsync(" 0. Quitter");
        for (int i = 0; i < puzzles.Count; i++)
        {
            await io.EcrireLigneAsync($" {i + 1}. {puzzles[i].Nom}");
        }
        saisie = await io.LireLigneAsync("\n Votre choix : ");
    }

    if (saisie == "0") break;

    if (int.TryParse(saisie, out int choix) && choix >= 1 && choix <= puzzles.Count)
    {
        var puzzleSelectionne = puzzles[choix - 1];

        await io.EcrireLigneAsync($"\n --- {puzzleSelectionne.Nom} ---\n");
        await puzzleSelectionne.ResoudreAsync(io);
        break;
    }
    else
    {
        await io.EcrireLigneAsync(" Choix invalide.");
    }
}
