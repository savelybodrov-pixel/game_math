using MathStorm.Core;
using Xunit;

namespace MathStorm.Tests;

public class QuizTests
{
    [Fact]
    public void AllQuestionsHaveFourAnswersAndValidCorrectIndex()
    {
        Assert.Equal(3, QuestionBank.Topics.Count);
        foreach (var topic in QuestionBank.Topics)
        {
            Assert.Equal(10, topic.Questions.Count);
            foreach (var question in topic.Questions)
            {
                Assert.Equal(4, question.Answers.Length);
                Assert.InRange(question.CorrectIndex, 0, 3);
                Assert.Equal(4, question.Answers.Distinct().Count());
            }
        }
    }

    [Fact]
    public void QuizRecordsCorrectAnswersAndEndsAfterAllQuestions()
    {
        var topic = QuestionBank.Topics[0];
        var session = new QuizSession(topic);
        foreach (var question in topic.Questions)
            Assert.True(session.Answer(question.CorrectIndex));
        Assert.True(session.Finished);
        Assert.Equal(10, session.Correct);
        Assert.Equal(10, session.Result().Total);
        Assert.Throws<InvalidOperationException>(() => _ = session.Current);
    }

    [Fact]
    public void ProgressIsPersistedAcrossInstances()
    {
        var dir = Path.Combine(Path.GetTempPath(), "MathStorm.Tests", Guid.NewGuid().ToString("N"));
        try
        {
            new ProgressStore(dir).Add(new GameResult("algebra", DateTime.UtcNow, 8, 10, 110));
            var loaded = new ProgressStore(dir);
            Assert.Equal(1, loaded.TestsTaken);
            Assert.Equal(80, loaded.AccuracyPercent);
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }
}
