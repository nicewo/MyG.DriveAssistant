namespace MyG.DriveAssistant.Mobile;

public sealed class App : Application
{
    public App() => UserAppTheme = AppTheme.Dark;

    protected override Window CreateWindow(IActivationState? activationState) => new(new MainPage());
}
