import 'package:beeappie_flutter/beeappie_flutter.dart';
import 'package:flutter/material.dart';

import '../sample_ui.dart';

List<Widget> pollsPage(FeatureContext page) => [
      page.button(screen('Polls', BeeAppieScreen.polls, Kind.primary)),
      page.button(screen('Announcements', BeeAppieScreen.communications)),
    ];
