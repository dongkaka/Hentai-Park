using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.UI.ViewManagement;

namespace Park.App.Shell;

internal static class PageMotion
{
    internal static void FadeIn(FrameworkElement element)
    {
        if (!new UISettings().AnimationsEnabled)
        {
            element.Opacity = 1;
            return;
        }

        var started = false;
        element.Opacity = 0;
        void Begin()
        {
            var fade = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(150),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };
            Storyboard.SetTarget(fade, element);
            Storyboard.SetTargetProperty(fade, "Opacity");
            var board = new Storyboard();
            board.Children.Add(fade);
            board.Completed += (_, _) => element.Opacity = 1;
            board.Begin();
        }
        void Start(object sender, RoutedEventArgs args)
        {
            if (started) return;
            started = true;
            element.Loaded -= Start;
            Begin();
        }
        element.Loaded += Start;
        if (element.IsLoaded && !started)
        {
            started = true;
            element.Loaded -= Start;
            Begin();
        }
    }
}
