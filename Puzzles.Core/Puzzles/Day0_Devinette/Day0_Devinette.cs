using System;
using System.Collections.Generic;
using System.Text;

// Le puzzle ne connaît ni la console, ni Blazor. Il dialogue uniquement avec io.

namespace Puzzles.Core;
public class Day0_Devinette //: IPuzzle
{
    public string Nom => "Jeu du Plus ou Moins";

    public async Task ResoudreAsync(IPuzzleIO io)
    {
        int secret = Random.Shared.Next(1, 101);
        await io.EcrireLigneAsync("Devinez le nombre entre 1 et 100 !");

        while (true)
        {
            string saisie = await io.LireLigneAsync("Votre proposition : ");

            if (!int.TryParse(saisie, out int nombre))
            {
                await io.EcrireLigneAsync("Veuillez entrer un nombre valide.");
                continue;
            }

            if (nombre < secret)
                await io.EcrireLigneAsync("C'est plus !");
            else if (nombre > secret)
                await io.EcrireLigneAsync("C'est moins !");
            else
            {
                await io.EcrireLigneAsync($"Bravo ! Le nombre était {secret}.");
                break;
            }
        }
    }
}
