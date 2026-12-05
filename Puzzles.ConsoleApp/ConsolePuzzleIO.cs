using System;
using System.Collections.Generic;
using System.Text;
using Puzzles.Core;

// Pour préparer les puzzles à une future migration vers Blazor sans réécrire leur logique, la clé est d'abstraire les entrées et sorties (Console.WriteLine / Console.ReadLine) derrière une interface.
// Si les puzzles appellent directement la classe Console, ils seront impossibles à exécuter sur le web. En injectant un service de communication dans chaque puzzle, le même code C# fonctionnera aussi bien dans le terminal que dans un navigateur.

namespace Puzzles.ConsoleApp;
public class ConsolePuzzleIO : IPuzzleIO        // Implémentation pour le terminal
{
    public Task EcrireLigneAsync(string message = "")
    {
        Console.WriteLine(message);
        return Task.CompletedTask;
    }

    public Task<string> LireLigneAsync(string invite = "")
    {
        if (!string.IsNullOrEmpty(invite))
            Console.Write($"{invite} ");

        return Task.FromResult(Console.ReadLine() ?? string.Empty);     // ?? = ReadLine() si non null et sinon ""
    }
}
