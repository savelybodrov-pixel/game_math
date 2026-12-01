using Android.App;
using Android.Content.PM;
using Avalonia.Android;

namespace MathStorm.Android;

[Activity(Label = "MathStorm", Theme = "@android:style/Theme.Material.NoActionBar",
    MainLauncher = true, Exported = true, ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize)]
public class MainActivity : AvaloniaMainActivity;
