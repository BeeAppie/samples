#nullable enable
using BeeAppie.Unity.UI;

namespace BeeAppieSample
{
    public static partial class SampleFeatures
    {
        // The banner is on the home page, at the bottom, as where an ad banner would go.
        public static SampleFeature Promos() => new SampleFeature("Engage", "Promos", "Your other apps: card, fullscreen, banner",
            "Your company's other apps, once their promo is approved in the dashboard (App › Promos). The card takes no space when there is " +
            "nothing to show; a fullscreen shows at most every few minutes, never on the first launch. The banner is at the bottom of the home page.",
            "Features/Promos.cs",
            new SampleViewItem(SampleView.PromoCard),
            new SampleAction("Show a fullscreen promo", SampleKind.Primary, async () => await BeeAppieUI.ShowFullscreenPromoAsync()
                ? "Fullscreen promo closed"
                : "No fullscreen promo now (none, too soon, or the first launch)"));
    }
}
