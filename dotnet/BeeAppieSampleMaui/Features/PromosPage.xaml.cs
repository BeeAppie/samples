using BeeAppie.Maui;

namespace BeeAppieSampleMaui;

public partial class PromosPage : FeaturePage
{
    public PromosPage() => InitializeComponent();

    private void OnNoPromo(object? sender, EventArgs e) => Log("No promo to show (no other app with an approved promo?)");

    private async void OnFullscreenPromo(object? sender, EventArgs e) =>
        Log(await BeeAppieUI.ShowFullscreenPromoAsync(Navigation) ? "Fullscreen promo closed" : "No fullscreen promo now (none, too soon, or the first launch)");

    /// <summary>A banner at the bottom of a screen, as where an ad banner would go (the home page has one too).</summary>
    private async void OnOpenPromoBanner(object? sender, EventArgs e)
    {
        var banner = new PromoBannerView();
        banner.NoPromo += OnNoPromo;
        var content = new Grid { RowDefinitions = { new(GridLength.Star), new(GridLength.Auto) } };
        content.Add(new Label { Text = "Your screen's content", HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center });
        content.Add(banner, 0, 1);
        await Navigation.PushAsync(new ContentPage { Title = "Promo banner", Content = content });
    }
}
