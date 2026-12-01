# MATHSTORM — математический тренажёр

MVP Android/Windows на C#, .NET 10 и Avalonia 12.2.0. Интерфейс на русском языке.

## Возможности

- 5 состояний/экранов: Главная, Темы, Тренировка, Теория, Результат;
- три темы по 10 заданий (арифметика, алгебра, геометрия);
- четыре варианта ответа, проверка и итоговая оценка от 0 до 100;
- разбор всех ответов и пояснения к задачам;
- сохранение истории тестов в локальный JSON-файл;
- повторение темы и тренировки без регистрации и сетевого доступа.

## Требования

- .NET 10 SDK;
- для Android: Android SDK и workload `dotnet workload install android`;
- свежий Rider / Visual Studio с Android-инструментами.

## Запуск на компьютере

```sh
dotnet run --project MathStorm.Desktop/MathStorm.Desktop.csproj
```

## Android

```sh
dotnet workload install android
dotnet build MathStorm.Android/MathStorm.Android.csproj -c Debug
# Подключите устройство через adb, затем:
dotnet build MathStorm.Android/MathStorm.Android.csproj -t:Install -c Debug
```

APK будет в `MathStorm.Android/bin/Debug/net10.0-android/` при успешной сборке.

## Тесты

```sh
dotnet test MathStorm.Tests/MathStorm.Tests.csproj
```

## Архитектура

- `MathStorm/Core/QuestionBank.cs` — предметный контент;
- `MathStorm/Core/QuizSession.cs` — чистая логика тестирования;
- `MathStorm/Core/ProgressStore.cs` — локальное хранение;
- `MathStorm/Views/MainView.axaml` — общая разметка;
- `MathStorm/Views/MainView.axaml.cs` — код взаимодействия и построение карточек;
- `MathStorm.Android` и `MathStorm.Desktop` — независимые точки входа.

## Статус

Это исходная MVP-реализация. В окружении генерации нет .NET SDK, поэтому компиляция и тесты не запускались. Не является проверенным APK. Для production нужны проверка на реальных устройствах, обработка системной навигации назад, более надёжное хранилище, расширение банка заданий и accessibility.
