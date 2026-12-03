namespace EscapeExe;

public static class GameSession
{
    public const int TotalSeconds = 600;
    public const int MaxHints = 3;
    public const int PenaltySeconds = 30;
    public const int WrongAnswersPerPenalty = 3;

    private static readonly System.Windows.Forms.Timer gameTimer = CreateTimer();

    public static string PlayerName { get; set; } = "";
    public static string PlayerEmail { get; set; } = "";
    public static int TimeLeft { get; set; } = TotalSeconds;
    public static int HintsUsed { get; set; }
    public static int WrongAnswers { get; set; }
    public static int RoomsSolved { get; set; }
    public static int[] ExitCode { get; set; } = new int[5];
    public static int[] Digits { get; set; } = new int[5];

    public static int TimeTaken => TotalSeconds - TimeLeft;
    public static int HintsLeft => MaxHints - HintsUsed;

    public static event Action? TimeChanged;
    public static event Action? TimeUp;

    private static System.Windows.Forms.Timer CreateTimer()
    {
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        timer.Interval = 1000;
        timer.Tick += GameTimer_Tick;
        return timer;
    }

    public static void StartNewGame(string playerName, string playerEmail = "")
    {
        PlayerName = playerName;
        PlayerEmail = playerEmail;
        TimeLeft = TotalSeconds;
        HintsUsed = 0;
        WrongAnswers = 0;
        RoomsSolved = 0;
        ExitCode = PuzzleBank.GenerateExitCode();
        Digits = PuzzleBank.ShuffleDigits(ExitCode);
        gameTimer.Start();
        TimeChanged?.Invoke();
    }

    public static void StopTimer()
    {
        gameTimer.Stop();
    }

    public static string FormatTime(int seconds)
    {
        if (seconds < 0)
        {
            seconds = 0;
        }
        return $"{seconds / 60:00}:{seconds % 60:00}";
    }

    public static bool TryUseHint()
    {
        if (HintsUsed >= MaxHints)
        {
            return false;
        }
        HintsUsed++;
        return true;
    }

    public static void ResetWrongAnswers()
    {
        WrongAnswers = 0;
    }

    public static bool RegisterWrongAnswer()
    {
        WrongAnswers++;

        if (WrongAnswers % WrongAnswersPerPenalty != 0)
        {
            GameSounds.Wrong();
            return false;
        }

        TimeLeft -= PenaltySeconds;
        if (TimeLeft < 0)
        {
            TimeLeft = 0;
        }

        GameSounds.Penalty();
        TimeChanged?.Invoke();

        if (TimeLeft == 0)
        {
            EndGameByTimeUp();
        }

        return true;
    }

    private static void EndGameByTimeUp()
    {
        gameTimer.Stop();
        GameSounds.GameOver();
        TimeUp?.Invoke();
    }

    private static void GameTimer_Tick(object? sender, EventArgs e)
    {
        if (TimeLeft > 0)
        {
            TimeLeft--;
        }

        if (TimeLeft == 60 || TimeLeft == 10)
        {
            GameSounds.Alarm();
        }

        TimeChanged?.Invoke();

        if (TimeLeft <= 0)
        {
            EndGameByTimeUp();
        }
    }
}