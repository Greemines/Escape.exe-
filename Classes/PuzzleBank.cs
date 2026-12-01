namespace EscapeExe;

public class KeywordQuestion
{
    public string Line { get; }
    public string[] Options { get; }
    public string Answer { get; }

    public KeywordQuestion(string line, string[] options, string answer)
    {
        Line = line;
        Options = options;
        Answer = answer;
    }
}

public class LogicCircuit
{
    public string[] LampText { get; }
    public Func<bool, bool, bool, bool, bool>[] Lamps { get; }
    public bool[] Answer { get; }

    public LogicCircuit(string[] lampText, Func<bool, bool, bool, bool, bool>[] lamps, bool[] answer)
    {
        LampText = lampText;
        Lamps = lamps;
        Answer = answer;
    }
}

public class LockClue
{
    public string Guess { get; }
    public int CorrectPlaces { get; }

    public LockClue(string guess, int correctPlaces)
    {
        Guess = guess;
        CorrectPlaces = correctPlaces;
    }

    public string Description
    {
        get
        {
            if (CorrectPlaces == 0)
            {
                return "No digit is in its right place";
            }
            if (CorrectPlaces == 1)
            {
                return "One digit is in its right place";
            }
            return CorrectPlaces + " digits are in their right places";
        }
    }
}

public static class PuzzleBank
{
    public static Random Rng { get; } = new Random();

    public static readonly List<KeywordQuestion> KeywordQuestions = new List<KeywordQuestion>
    {
        new KeywordQuestion("____ (int i = 0; i < 5; i++)", new[] { "for", "if", "int", "class" }, "for"),
        new KeywordQuestion("____ isOpen = true;", new[] { "bool", "int", "char", "string" }, "bool"),
        new KeywordQuestion("____ grade = 'A';", new[] { "char", "string", "bool", "class" }, "char"),
        new KeywordQuestion("____ (score > 50) { passed = true; }", new[] { "if", "for", "new", "int" }, "if"),
        new KeywordQuestion("____ name = \"Ali\";", new[] { "string", "char", "int", "bool" }, "string"),
        new KeywordQuestion("int[] nums = ____ int[5];", new[] { "new", "int", "var", "class" }, "new"),
        new KeywordQuestion("____ total = 3.75;", new[] { "double", "int", "char", "bool" }, "double"),
        new KeywordQuestion("public ____ Add(int a, int b) { return a + b; }", new[] { "int", "void", "class", "new" }, "int")
    };

    public static readonly List<LogicCircuit> LogicCircuits = new List<LogicCircuit>
    {
        new LogicCircuit(
            new[] { "L1 = A XOR B", "L2 = B AND C", "L3 = NOT (C AND D)" },
            new Func<bool, bool, bool, bool, bool>[]
            {
                (a, b, c, d) => a ^ b,
                (a, b, c, d) => b && c,
                (a, b, c, d) => !(c && d)
            },
            new[] { false, true, true, false }),

        new LogicCircuit(
            new[] { "L1 = A AND D", "L2 = NOT B", "L3 = C XOR D" },
            new Func<bool, bool, bool, bool, bool>[]
            {
                (a, b, c, d) => a && d,
                (a, b, c, d) => !b,
                (a, b, c, d) => c ^ d
            },
            new[] { true, false, false, true }),

        new LogicCircuit(
            new[] { "L1 = A AND B", "L2 = NOT C", "L3 = B XOR D" },
            new Func<bool, bool, bool, bool, bool>[]
            {
                (a, b, c, d) => a && b,
                (a, b, c, d) => !c,
                (a, b, c, d) => b ^ d
            },
            new[] { true, true, false, false }),

        new LogicCircuit(
            new[] { "L1 = NOT A", "L2 = B AND D", "L3 = C XOR B" },
            new Func<bool, bool, bool, bool, bool>[]
            {
                (a, b, c, d) => !a,
                (a, b, c, d) => b && d,
                (a, b, c, d) => c ^ b
            },
            new[] { false, true, false, true }),

        new LogicCircuit(
            new[] { "L1 = A XOR D", "L2 = C AND D", "L3 = NOT (A OR B)" },
            new Func<bool, bool, bool, bool, bool>[]
            {
                (a, b, c, d) => a ^ d,
                (a, b, c, d) => c && d,
                (a, b, c, d) => !(a || b)
            },
            new[] { false, false, true, true })
    };

    public static readonly string[] CipherWords =
    {
        "CLASS", "LOOP", "ARRAY", "DEBUG", "STRING",
        "METHOD", "OBJECT", "BINARY", "SYNTAX", "COMPILE"
    };

    public static int[] GenerateExitCode()
    {
        return Enumerable.Range(0, 10).OrderBy(n => Rng.Next()).Take(5).ToArray();
    }

    public static int[] ShuffleDigits(int[] code)
    {
        int[] shuffled = code.OrderBy(n => Rng.Next()).ToArray();
        while (shuffled.SequenceEqual(code))
        {
            shuffled = code.OrderBy(n => Rng.Next()).ToArray();
        }
        return shuffled;
    }

    private static int CountCorrectPlaces(int[] guess, int[] code)
    {
        int count = 0;
        for (int i = 0; i < code.Length; i++)
        {
            if (guess[i] == code[i])
            {
                count++;
            }
        }
        return count;
    }

    private static List<int[]> AllOrders(int[] digits)
    {
        List<int[]> result = new List<int[]>();
        if (digits.Length == 1)
        {
            result.Add(new[] { digits[0] });
            return result;
        }

        for (int i = 0; i < digits.Length; i++)
        {
            int first = digits[i];
            int[] rest = digits.Where((d, index) => index != i).ToArray();
            foreach (int[] order in AllOrders(rest))
            {
                result.Add(new[] { first }.Concat(order).ToArray());
            }
        }
        return result;
    }

    public static List<LockClue> BuildLockClues(int[] code)
    {
        List<int[]> allOrders = AllOrders(code);
        List<int[]> candidates = new List<int[]>(allOrders);
        List<LockClue> clues = new List<LockClue>();
        int attempts = 0;

        while (candidates.Count > 1 && attempts < 50)
        {
            attempts++;
            int[]? bestGuess = null;
            int bestWorst = int.MaxValue;

            for (int t = 0; t < 40; t++)
            {
                int[] guess = allOrders[Rng.Next(allOrders.Count)];
                if (guess.SequenceEqual(code))
                {
                    continue;
                }

                int worst = candidates
                    .GroupBy(c => CountCorrectPlaces(guess, c))
                    .Max(g => g.Count());

                if (worst < bestWorst)
                {
                    bestWorst = worst;
                    bestGuess = guess;
                }
            }

            if (bestGuess == null || bestWorst >= candidates.Count)
            {
                continue;
            }

            int[] chosen = bestGuess;
            int correct = CountCorrectPlaces(chosen, code);
            clues.Add(new LockClue(string.Join(" ", chosen), correct));
            candidates = candidates.Where(c => CountCorrectPlaces(chosen, c) == correct).ToList();
        }

        return clues;
    }

    public static KeywordQuestion GetKeywordQuestion()
    {
        return KeywordQuestions[Rng.Next(KeywordQuestions.Count)];
    }

    public static string[] ShuffleOptions(string[] options)
    {
        return options.OrderBy(o => Rng.Next()).ToArray();
    }

    public static LogicCircuit GetLogicCircuit()
    {
        return LogicCircuits[Rng.Next(LogicCircuits.Count)];
    }

    public static int GenerateBinaryNumber()
    {
        return Rng.Next(5, 16);
    }

    public static string ToFourBitBinary(int number)
    {
        return Convert.ToString(number, 2).PadLeft(4, '0');
    }

    public static string GetCipherWord()
    {
        return CipherWords[Rng.Next(CipherWords.Length)];
    }

    public static int GetCipherShift()
    {
        return Rng.Next(1, 6);
    }

    public static string CaesarEncode(string word, int shift)
    {
        string result = "";
        foreach (char letter in word)
        {
            result += (char)('A' + (letter - 'A' + shift) % 26);
        }
        return result;
    }

    public static int[] GenerateTraceArray()
    {
        return Enumerable.Range(1, 9).OrderBy(n => Rng.Next()).Take(4).ToArray();
    }

    public static int[] BubbleSortOnePass(int[] input)
    {
        int[] result = (int[])input.Clone();
        for (int i = 0; i < result.Length - 1; i++)
        {
            if (result[i] > result[i + 1])
            {
                int temp = result[i];
                result[i] = result[i + 1];
                result[i + 1] = temp;
            }
        }
        return result;
    }
}