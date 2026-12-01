using System;
using System.Collections.Generic;
using System.Text;

// Puzzles.Core est une Bibliothèque de classes (classlib) qui contient uniquement les interfaces et les puzzles. Elle est compilée en.dll pour être utilisée par les autres projets.

namespace Puzzles.Core;
public interface IPuzzleIO      // Interface d'entrée/ sortie
{
    Task EcrireLigneAsync(string message = "");
    Task<string> LireLigneAsync(string invite = "");
}
