namespace MathStorm.Core;

public sealed record Lesson(string Title, string Explanation, string Formula, string Example);
public sealed record QuizQuestion(string Text, string[] Answers, int CorrectIndex, string Explanation);
public sealed record MathTopic(string Id, string Title, string Symbol, string Subtitle, Lesson Lesson,
    IReadOnlyList<QuizQuestion> Questions);
public sealed record AnswerReview(QuizQuestion Question, int SelectedIndex)
{
    public bool IsCorrect => SelectedIndex == Question.CorrectIndex;
}
public sealed record GameResult(string TopicId, DateTime CompletedUtc, int Correct, int Total, int Seconds);
