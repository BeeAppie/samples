package com.beeappie.sample.features

import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import com.beeappie.sample.FeatureContext
import com.beeappie.ui.BeeAppieUI
import com.beeappie.ui.PromoCard

// The home page shows the third kind: a banner at the bottom, as where an ad banner would go (PromoBanner).
@Composable
fun ColumnScope.PromosPage(context: FeatureContext) {
    PromoCard(Modifier.align(Alignment.CenterHorizontally), onNoPromo = { context.log("No promo to show (no other app with an approved promo?)") })
    context.Primary("Show a fullscreen promo") {
        if (BeeAppieUI.showFullscreenPromo(context.activity)) "Fullscreen promo closed" else "No fullscreen promo now (none, too soon, or the first launch)"
    }
}
