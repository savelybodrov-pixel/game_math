using System.Diagnostics;

namespace MathStorm.Core;

public sealed class QuizSession
{
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    private readonly List<AnswerReview> _answers = [];
    public MathTopic Topic { get; }
    public IReadOnlyList<AnswerReview> Reviews => _answers;
    public int Position => _answers.Count;
    public int Count => Topic.Questions.Count;
    public bool Finished => Position >= Count;
    public QuizQuestion Current => !Finished ? Topic.Questions[Position] : throw new InvalidOperationException("Тест завершён");
    public int Correct => _answers.Count(x => x.IsCorrect);
    public int ElapsedSeconds => (int)_stopwatch.Elapsed.TotalSeconds;

    public QuizSession(MathTopic topic) => Topic = topic;

    public bool Answer(int index)
    {
        if (Finished || index < 0 || index >= Current.Answers.Length)
            throw new ArgumentOutOfRangeException(nameof(index));
        var question = Current;
        _answers.Add(new AnswerReview(question, index));
        if (Finished) _stopwatch.Stop();
        return index == question.CorrectIndex;
    }

    public GameResult Result()
    {
        if (!Finished) throw new InvalidOperationException("Тест ещё не завершён");
        return new GameResult(Topic.Id, DateTime.UtcNow, Correct, Count, ElapsedSeconds);
    }
}
