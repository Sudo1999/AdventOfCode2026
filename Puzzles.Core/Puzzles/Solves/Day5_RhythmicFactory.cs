namespace Puzzles.Core;

public class Day5_RhythmicFactory : IPuzzle     // (Usine rythmique)
{
    public string Nom => GetType().Name;

    //public string input = "[9] [*9] [/2] [1->9] [oct] [bksp] []";     // Input de test
    public string input = "[/3] [*9] [9] [*7] [bksp] [oct] [0->3] [1->9] [7] []";

    public async Task ResoudreAsync(IPuzzleIO io)
    {
        int firstStarSum = 0;
        int secondStarSum = 0;
        string[] buttons = input.Split(" ");

        //int start = 9;
        int start1 = 9;      // Bouton [9]
        int start2 = 7;      // Bouton [7]
        int start3 = 3;      // Bouton [0->3]
        int[] starts = new int[] { start1, start2, start3 };

        HashSet<int> allTheNumbers = new HashSet<int>();
        HashSet<int> actualRound = new HashSet<int>(allTheNumbers);

        // Premier bouton
        //allTheNumbers.Add(start);
        foreach (int start in starts)
        {
            allTheNumbers.Add(start);
        }
        allTheNumbers.Add(0);

        actualRound = new HashSet<int>(allTheNumbers);

        // Deuxième bouton
        foreach (int number in actualRound)
        {
            applybuttons(number);
        }

        actualRound = new HashSet<int>(allTheNumbers);

        // Troisième bouton
        foreach (int number in actualRound)
        {
            applybuttons(number);
        }

        foreach (int number in allTheNumbers)
        {
            firstStarSum += number;
        }

        // Deuxième étoile

        actualRound = new HashSet<int>(allTheNumbers);

        bool haveToStop (int currentNumber)
        {
            return allTheNumbers.Contains(currentNumber) || currentNumber > 9999;
        }

        bool canContinue = true;
        while (canContinue)
        {
            canContinue = false;
            foreach (int number in actualRound)
            {
                applybuttons(number);
            }

            actualRound = new HashSet<int>(allTheNumbers);
        }

        foreach (int number in allTheNumbers)
        {
            secondStarSum += number;
        }

        // Sélection des boutons
        void applybuttons(int number)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                string action = buttons[i];
                switch (action)
                {
                    case "[]":
                        // Pas d'appel de bouton
                        int result;
                        break;
                    case "[9]":
                        result = AddOnRightDigit9(number);
                        if (!haveToStop(result))
                        {
                            canContinue = true;
                            allTheNumbers.Add(result);
                        }                            
                        break;
                    case "[7]":
                        result = AddOnRightDigit7(number);
                        if (!haveToStop(result))
                        {
                            canContinue = true;
                            allTheNumbers.Add(result);
                        }
                        break;
                    case "[1->9]":
                        result = From1to9(number);
                        if (!haveToStop(result))
                        {
                            canContinue = true;
                            allTheNumbers.Add(result);
                        }
                        break;
                    case "[0->3]":
                        result = From0to3(number);
                        if (!haveToStop(result))
                        {
                            canContinue = true;
                            allTheNumbers.Add(result);
                        }
                        break;
                    case "[*9]":
                        result = MultiplyBy9(number);
                        if (!haveToStop(result))
                        {
                            canContinue = true;
                            allTheNumbers.Add(result);
                        }
                        break;
                    case "[*7]":
                        result = MultiplyBy7(number);
                        if (!haveToStop(result))
                        {
                            canContinue = true;
                            allTheNumbers.Add(result);
                        }
                        break;
                    case "[/3]":
                        result = DivideBy3(number);
                        if (!haveToStop(result))
                        {
                            canContinue = true;
                            allTheNumbers.Add(result);
                        }
                        break;
                    case "[/2]":
                        result = DivideBy2(number);
                        if (!haveToStop(result))
                        {
                            canContinue = true;
                            allTheNumbers.Add(result);
                        }
                        break;
                    case "[oct]":
                        result = OctalRepresentation(number);
                        if (!haveToStop(result))
                        {
                            canContinue = true;
                            allTheNumbers.Add(result);
                        }
                        break;
                    case "[bksp]":
                        result = RemovesRightDigit(number);
                        if (!haveToStop(result))
                        {
                            canContinue = true;
                            allTheNumbers.Add(result);
                        }
                        break;
                    default:
                        break;
                }
            }
        }

        int AddOnRightDigit9(int number)
        {
            string initialNumber = number.ToString();
            string newNumber = initialNumber + "9";
            return int.Parse(newNumber);
        }

        int AddOnRightDigit7(int number)
        {
            string initialNumber = number.ToString();
            string newNumber = initialNumber + "7";
            return int.Parse(newNumber);
        }

        int From1to9(int number)
        {
            string initialNumber = number.ToString();
            char[] initialChars = initialNumber.ToCharArray();
            for (int i = 0; i < initialChars.Length; i++)
            {
                if (initialChars[i] == '1')
                    initialChars[i] = '9';
            }
            string newNumber = new string(initialChars);
            return int.Parse(newNumber);
        }

        int From0to3(int number)
        {
            string initialNumber = number.ToString();
            char[] initialChars = initialNumber.ToCharArray();
            for (int i = 0; i < initialChars.Length; i++)
            {
                if (initialChars[i] == '0')
                    initialChars[i] = '3';
            }
            string newNumber = new string(initialChars);
            return int.Parse(newNumber);
        }

        int MultiplyBy9(int number)
        {
            return number * 9;
        }

        int MultiplyBy7(int number)
        {
            return number * 7;
        }

        int DivideBy3(int number)
        {
            if (number == 0)
                return 0;
            return number / 3;
        }

        int DivideBy2(int number)
        {
            if (number == 0)
                return 0;
            return number / 2;
        }

        int OctalRepresentation(int number)
        {
            string octalValue = Convert.ToString(number, 8);
            return int.Parse(octalValue);
        }

        int RemovesRightDigit(int number)
        {
            string initialNumber = number.ToString();
            if (initialNumber.Length == 1)
                return 0;

            char[] initialChars = initialNumber.ToCharArray();
            char[] newChars = new char[initialChars.Length - 1];
            for (int i = 0; i < initialChars.Length - 1; i++)
            {
                newChars[i] = initialChars[i];
            }
            string newNumber = new string(newChars);
            return int.Parse(newNumber);
        }

        Console.WriteLine("Le résultat de la première étoile est " + firstStarSum);
        Console.WriteLine("Le résultat de la seconde étoile est " + secondStarSum);
    }
}
