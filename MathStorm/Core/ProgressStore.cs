using System.Text.Json;

namespace MathStorm.Core;

public sealed class ProgressStore
{
    private readonly string _path;
    private readonly List<GameResult> _history = [];
    public IReadOnlyList<GameResult> History => _history;
    public int TestsTaken => _history.Count;
    public int AccuracyPercent
    {
        get
        {
            var total = _history.Sum(x => x.Total);
            return total > 0 ? (int)Math.Round(_history.Sum(x => x.Correct) * 100.0 / total) : 0;
        }
    }

    public ProgressStore(string? directory = null)
    {
        directory ??= Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MathStorm");
        _path = Path.Combine(directory, "progress.json");
        try
        {
            if (File.Exists(_path))
                _history.AddRange(JsonSerializer.Deserialize<List<GameResult>>(File.ReadAllText(_path)) ?? []);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Corrupt or inaccessible history must not prevent a quiz from starting.
        }
    }

    public void Add(GameResult result)
    {
        _history.Add(result);
        var directory = Path.GetDirectoryName(_path)!;
        Directory.CreateDirectory(directory);
        File.WriteAllText(_path, JsonSerializer.Serialize(_history, new JsonSerializerOptions { WriteIndented = true }));
    }
}
