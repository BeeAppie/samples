import BeeAppie
import BeeAppieUI
import SwiftUI

// The home page shows the third kind: a banner at the bottom, as where an ad banner would go (PromoBanner).
struct PromosPage: View {
    var body: some View {
        FeaturePage(.promos) { context in
            PromoCard { context.log("No promo to show (no other app with an approved promo?)") }.frame(maxWidth: .infinity)
            #if os(iOS)
            ActionButtons(context, SampleAction(title: "Show a fullscreen promo", kind: .primary) {
                await BeeAppieUI.showFullscreenPromo() ? "Fullscreen promo closed" : "No fullscreen promo now (none, too soon, or the first launch)"
            })
            #endif
        }
    }
}
