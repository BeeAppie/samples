import React from 'react';
import BeeAppie, { PromoCard } from '@beeappie/react-native';
import { Button, styles, type Action, type FeatureContext } from '../sampleUi';

const fullscreen: Action = [
  'Show a fullscreen promo',
  async () =>
    (await BeeAppie.showFullscreenPromo())
      ? 'Fullscreen promo closed'
      : 'No fullscreen promo now (none, too soon, or the first launch)',
  'primary',
];

// The home page shows the third kind: a banner at the bottom, as where an ad banner would go (PromoBanner).
export function PromosPage({ page }: { page: FeatureContext }) {
  return (
    <>
      {/* Promos of the company's other apps: they take no space when there is nothing to show. */}
      <PromoCard style={styles.centered} onNoPromo={() => page.log('No promo to show (no other app with an approved promo?)')} />
      <Button action={fullscreen} page={page} />
    </>
  );
}
