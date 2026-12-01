using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using MathStorm.Core;

namespace MathStorm.Views;

public partial class MainView : UserControl
{
    private static readonly IBrush MainText = Brush.Parse("#F8FAFC");
    private static readonly IBrush MutedText = Brush.Parse("#9BAAC2");
    private static readonly IBrush Purple = Brush.Parse("#A78BFA");
    private readonly ProgressStore _progress = new();
    private MathTopic _topic = QuestionBank.Topics[0];
    private QuizSession? _session;
    private int _selected = -1;
    private string? _saveError;

    public MainView()
    {
        InitializeComponent();
        ShowHome();
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
    private void Reset(string subtitle)
    {
        PageContent.Children.Clear();
        PageSubtitle.Text = subtitle;
    }

    private static TextBlock Text(string text, int size = 16, IBrush? color = null, bool bold = false) => new()
    {
        Text = text,
        FontSize = size,
        Foreground = color ?? MainText,
        FontWeight = bold ? FontWeight.Bold : FontWeight.Normal,
        TextWrapping = TextWrapping.Wrap
    };

    private static Border Panel(Control content, string background = "#19243C", int padding = 18) => new()
    {
        Background = Brush.Parse(background), CornerRadius = new CornerRadius(22), Padding = new Thickness(padding), Child = content
    };

    private static StackPanel Stack(params Control[] controls)
    {
        var panel = new StackPanel { Spacing = 12 };
        foreach (var control in controls) panel.Children.Add(control);
        return panel;
    }

    private static Button Button(string label, Action click, string style = "primary")
    {
        var button = new Button { Content = label, Classes = { style }, HorizontalAlignment = HorizontalAlignment.Stretch };
        button.Click += (_, _) => click();
        return button;
    }

    private void Add(Control control) => PageContent.Children.Add(control);

    private void ShowHome()
    {
        Reset("ЕЖЕДНЕВНАЯ ТРЕНИРОВКА");
        Add(Text("Прокачай\nсвой мозг.", 38, MainText, true));
        Add(Text("Изучай математику, решай задачи и становись сильнее с каждым днём.", 15, MutedText));
        var stats = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*"), ColumnSpacing = 12 };
        var accuracy = Panel(Stack(Text($"{_progress.AccuracyPercent}%", 30, Purple, true), Text("Точность", 13, MutedText)));
        var attempts = Panel(Stack(Text($"{_progress.TestsTaken}", 30, Purple, true), Text("Тренировок", 13, MutedText)));
        stats.Children.Add(accuracy);
        Grid.SetColumn(attempts, 1);
        stats.Children.Add(attempts);
        Add(stats);
        Add(Panel(Stack(Text("⚡  Быстрый старт", 21, MainText, true),
            Text("10 заданий • выбранная тема • оценка в конце", 14, MutedText),
            Button("Начать тренировку  →", () => StartQuiz(_topic))), "#28214A", 22));
        Add(Text("Исследуй темы", 21, MainText, true));
        foreach (var topic in QuestionBank.Topics)
        {
            var copy = topic;
            Add(Button($"{topic.Symbol}    {topic.Title}   →", () => { _topic = copy; ShowTopics(); }, "secondary"));
        }
        if (_saveError is not null) Add(Text(_saveError, 12, Brush.Parse("#FCA5A5")));
    }

    private void ShowTopics()
    {
        Reset("ВЫБЕРИ НАПРАВЛЕНИЕ");
        Add(Text("Что будем\nизучать?", 34, MainText, true));
        Add(Text("В каждой теме есть краткая теория и 10 задач с четырьмя вариантами ответа.", 14, MutedText));
        foreach (var topic in QuestionBank.Topics)
        {
            var selected = topic;
            var content = Stack(Text($"{topic.Symbol}  {topic.Title}", 24, Purple, true),
                Text(topic.Subtitle, 14, MutedText),
                Button("Изучить теорию", () => { _topic = selected; ShowTheory(); }, "secondary"),
                Button("Начать тест  →", () => StartQuiz(selected)));
            Add(Panel(content));
        }
    }

    private void ShowTheory()
    {
        Reset("ТЕОРИЯ И ПРИМЕРЫ");
        Add(Text("Учись.\nПонимай.\nРешай.", 34, MainText, true));
        var choice = new ComboBox
        {
            ItemsSource = QuestionBank.Topics.Select(x => x.Title).ToArray(),
            SelectedIndex = QuestionBank.Topics.ToList().IndexOf(_topic),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinHeight = 48
        };
        choice.SelectionChanged += (_, _) =>
        {
            if (choice.SelectedIndex < 0 || choice.SelectedIndex >= QuestionBank.Topics.Count) return;
            _topic = QuestionBank.Topics[choice.SelectedIndex];
            ShowTheory();
        };
        Add(choice);
        Add(Panel(Stack(Text(_topic.Lesson.Title, 23, MainText, true),
            Text(_topic.Lesson.Explanation, 16, MutedText),
            Panel(Stack(Text("ФОРМУЛА", 12, Purple, true), Text(_topic.Lesson.Formula, 20, MainText, true)), "#28214A"),
            Text("Разбор примера", 18, MainText, true),
            Text(_topic.Lesson.Example, 16, MutedText))));
        Add(Button("Закрепить знания  →", () => StartQuiz(_topic)));
    }

    private void StartQuiz(MathTopic topic)
    {
        _topic = topic;
        _session = new QuizSession(topic);
        ShowQuestion();
    }

    private void ShowQuestion()
    {
        if (_session is null) return;
        if (_session.Finished) { ShowResult(); return; }
        _selected = -1;
        Reset("ТРЕНИРОВКА • " + _topic.Title.ToUpperInvariant());
        Add(Text($"ВОПРОС {_session.Position + 1} ИЗ {_session.Count}", 13, Purple, true));
        Add(new ProgressBar { Minimum = 0, Maximum = _session.Count, Value = _session.Position, Height = 7, Foreground = Purple, Background = Brush.Parse("#334155") });
        Add(Panel(Stack(Text("Реши задачу", 14, MutedText), Text(_session.Current.Text, 27, MainText, true)), "#28214A", 23));
        Add(Text("Выбери один ответ", 16, MutedText));
        var answers = new List<Button>();
        var letters = new[] { "A", "B", "C", "D" };
        for (var i = 0; i < _session.Current.Answers.Length; i++)
        {
            var number = i;
            var btn = Button($"{letters[i]}     {_session.Current.Answers[i]}", () =>
            {
                _selected = number;
                for (var j = 0; j < answers.Count; j++)
                    answers[j].Classes.Set("selected", j == number);
            }, "answer");
            answers.Add(btn);
            Add(btn);
        }
        var confirm = Button("Ответить  →", () =>
        {
            if (_selected < 0) return;
            _session.Answer(_selected);
            if (_session.Finished)
            {
                try { _progress.Add(_session.Result()); _saveError = null; }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                { _saveError = "Не удалось сохранить результат на устройстве."; }
                ShowResult();
            }
            else ShowQuestion();
        });
        Add(confirm);
    }

    private void ShowResult()
    {
        if (_session is null || !_session.Finished) return;
        Reset("ТРЕНИРОВКА ЗАВЕРШЕНА");
        var score = (int)Math.Round(_session.Correct * 100.0 / _session.Count);
        var title = score >= 90 ? "Отличная работа!" : score >= 70 ? "Хороший результат!" : "Практика делает сильнее!";
        Add(Text(title, 30, MainText, true));
        Add(Panel(Stack(Text($"{score} / 100", 42, Purple, true),
            Text($"Правильных ответов: {_session.Correct} из {_session.Count}", 16, MainText),
            Text($"Время: {_session.ElapsedSeconds / 60:00}:{_session.ElapsedSeconds % 60:00}", 14, MutedText)), "#28214A", 24));
        Add(Text("Разбор ответов", 23, MainText, true));
        for (var i = 0; i < _session.Reviews.Count; i++)
        {
            var review = _session.Reviews[i];
            Add(Panel(Stack(
                Text($"{(review.IsCorrect ? "✓" : "✕")}  {i + 1}. {review.Question.Text}", 16,
                    review.IsCorrect ? Brush.Parse("#86EFAC") : Brush.Parse("#FCA5A5"), true),
                Text($"Твой ответ: {review.Question.Answers[review.SelectedIndex]}", 14, MutedText),
                Text($"Верный ответ: {review.Question.Answers[review.Question.CorrectIndex]}", 14, MainText),
                Text(review.Question.Explanation, 13, MutedText)), "#19243C", 15));
        }
        Add(Button("Повторить тренировку", () => StartQuiz(_topic)));
        Add(Button("Повторить теорию", ShowTheory, "secondary"));
        Add(Button("На главную", ShowHome, "secondary"));
        if (_saveError is not null) Add(Text(_saveError, 13, Brush.Parse("#FCA5A5")));
    }

    private void HomeClick(object? sender, RoutedEventArgs e) => ShowHome();
    private void TopicsClick(object? sender, RoutedEventArgs e) => ShowTopics();
    private void TheoryClick(object? sender, RoutedEventArgs e) => ShowTheory();
}
