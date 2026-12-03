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

	public static bool IsNewBest { get; private set; }

	public static int CalculateScore()
	{
		int roomsSolved = Math.Min(GameSession.RoomsSolved, TotalRooms);
		int score = (roomsSolved * PointsPerRoom) + GameSession.TimeLeft - (GameSession.HintsUsed * PointsPerHint);
		return Math.Max(0, score);
	}

	private static string GetPlayerKey(ScoreEntry entry)
	{
		if (!string.IsNullOrWhiteSpace(entry.Email))
		{
			return "email:" + entry.Email.Trim().ToLower();
		}
		return "name:" + entry.Name.Trim().ToLower();
	}

	private static bool IsBetter(ScoreEntry newEntry, ScoreEntry oldEntry)
	{
		if (newEntry.Score != oldEntry.Score)
		{
			return newEntry.Score > oldEntry.Score;
		}
		return newEntry.TimeTakenSeconds < oldEntry.TimeTakenSeconds;
	}

	public static void SaveCurrentResult()
	{
		ScoreEntry entry = new ScoreEntry
		{
			Name = GameSession.PlayerName.Trim(),
			Email = GameSession.PlayerEmail.Trim().ToLower(),
			Score = CalculateScore(),
			TimeTakenSeconds = GameSession.TimeTaken,
			Date = DateTime.Now,
			Escaped = GameSession.RoomsSolved >= TotalRooms
		};

		List<ScoreEntry> scores = LoadScores();
		string key = GetPlayerKey(entry);
		ScoreEntry? existing = scores.FirstOrDefault(s => GetPlayerKey(s) == key);

		if (existing == null)
		{
			scores.Add(entry);
			IsNewBest = true;
		}
		else if (IsBetter(entry, existing))
		{
			scores.Remove(existing);
			scores.Add(entry);
			IsNewBest = true;
		}
		else
		{
			existing.Name = entry.Name;
			IsNewBest = false;
		}

		try
		{
			string json = JsonSerializer.Serialize(scores, JsonOptions);
			File.WriteAllText(FilePath, json);
		}
		catch (Exception ex)
		{
			GameDialog.Show("Your score could not be saved.\n" + ex.Message, "Save error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
			.GroupBy(s => GetPlayerKey(s))
			.Select(group => group
				.OrderByDescending(s => s.Score)
				.ThenBy(s => s.TimeTakenSeconds)
				.First())
			.OrderByDescending(s => s.Score)
			.ThenBy(s => s.TimeTakenSeconds)
			.Take(10)
			.ToList();
	}
}