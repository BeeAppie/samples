namespace BeeAppieSamples;

public static partial class SampleFeatures
{
    // The home page shows the third kind: a banner at the bottom, as where an ad banner would go.
    public static SampleFeature Promos(ISampleUi ui) => new("Engage", "📣", "Promos", "Your other apps: card, fullscreen, banner",
        "Your company's other apps, once their promo is approved in the dashboard (App › Promos). The card takes no space when there is " +
        "nothing to show; a fullscreen shows at most every few minutes, never on the first launch.",
        "Features/Promos.cs",
        ui.HasScreens
            ?
            [
                new SampleViewItem(SampleView.PromoCard),
                new SampleAction("Show a fullscreen promo", SampleKind.Primary, async () =>
                    await ui.ShowFullscreenPromoAsync() ? "Fullscreen promo closed" : "No fullscreen promo now (none, too soon, or the first launch)")
            ]
            : []);
}
