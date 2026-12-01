using System;
using System.Collections.Generic;
using System.Text;

// Puzzles.Core est une Bibliothèque de classes (classlib) qui contient uniquement les interfaces et les puzzles. Elle est compilée en.dll pour être utilisée par les autres projets.
// IPuzzle établit un contrat simple que tous les puzzles devront respecter.

// Utilisation préventive de méthode asynchrone (Task) : la console pourrait être synchrone, mais le web (Blazor) est obligatoirement asynchrone lorsqu'il attend une saisie utilisateur.

namespace Puzzles.Core;
public interface IPuzzle        // Interface du puzzle
{
    string Nom { get; }
    Task ResoudreAsync(IPuzzleIO io);
}
