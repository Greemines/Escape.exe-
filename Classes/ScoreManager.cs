using System.Text.Json;

namespace EscapeExe;

public static class ScoreManager
{
    public const int PointsPerRoom = 200;
    public const int PointsPerHint = 50;
    public const int TotalRooms = 6;

    private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "scores.json");

    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    public static int CalculateScore()
    {
        int roomsSolved = Math.Min(GameSession.RoomsSolved, TotalRooms);
        int score = (roomsSolved * PointsPerRoom) + GameSession.TimeLeft - (GameSession.HintsUsed * PointsPerHint);
        return Math.Max(0, score);
    }

    public static void SaveCurrentResult()
    {
        ScoreEntry entry = new ScoreEntry
        {
            Name = GameSession.PlayerName,
            Score = CalculateScore(),
            TimeTakenSeconds = GameSession.TimeTaken,
            Date = DateTime.Now,
            Escaped = GameSession.RoomsSolved >= TotalRooms
        };

        List<ScoreEntry> scores = LoadScores();
        scores.Add(entry);

        try
        {
            string json = JsonSerializer.Serialize(scores, JsonOptions);
            File.WriteAllText(FilePath, json);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Your score could not be saved.\n" + ex.Message, "Save error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    public static List<ScoreEntry> LoadScores()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                File.WriteAllText(FilePath, "[]");
                return new List<ScoreEntry>();
            }

            string json = File.ReadAllText(FilePath);
            List<ScoreEntry>? scores = JsonSerializer.Deserialize<List<ScoreEntry>>(json);
            return scores ?? new List<ScoreEntry>();
        }
        catch
        {
            return new List<ScoreEntry>();
        }
    }

    public static List<ScoreEntry> GetTopTen()
    {
        return LoadScores()
            .OrderByDescending(s => s.Score)
            .ThenBy(s => s.TimeTakenSeconds)
            .Take(10)
            .ToList();
    }
}