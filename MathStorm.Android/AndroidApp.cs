using Android.App;
using Android.Runtime;
using Avalonia;
using Avalonia.Android;

namespace MathStorm.Android;

[Application]
public class AndroidApp(IntPtr javaReference, JniHandleOwnership transfer)
    : AvaloniaAndroidApplication<App>(javaReference, transfer)
{
    protected override AppBuilder CreateAppBuilder() => AppBuilder.Configure<App>().UseAndroid();
}
