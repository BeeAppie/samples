import 'package:beeappie_flutter/beeappie_flutter.dart';
import 'package:flutter/material.dart';

import '../sample_ui.dart';

// The home page shows the third kind: a banner at the bottom, as where an ad banner would go (BeeAppiePromoBanner).
List<Widget> promosPage(FeatureContext page) => [
      // Promos of the company's other apps: they take no space when there is nothing to show.
      Center(child: BeeAppiePromoCard(onNoPromo: () => page.log('No promo to show (no other app with an approved promo?)'))),
      page.button(('Show a fullscreen promo', () async => await BeeAppie.showFullscreenPromo()
          ? 'Fullscreen promo closed'
          : 'No fullscreen promo now (none, too soon, or the first launch)', Kind.primary)),
    ];
