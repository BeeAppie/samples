namespace BeeAppieSampleMaui;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        // BeeAppie's look for the sample's own page (light, honey accent); BeeAppie's screens follow it.
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(MauiProgram.Connected ? new MainPage() : new KeyPage()));
    }
}