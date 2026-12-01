using Avalonia.Controls;
using Avalonia.Media;

namespace MathStorm.Views;

public sealed class WindowHost : Window
{
    public WindowHost()
    {
        Title = "MathStorm";
        Width = 430;
        Height = 880;
        MinWidth = 340;
        MinHeight = 600;
        Background = Brush.Parse("#0B1020");
        Content = new MainView();
    }
}
