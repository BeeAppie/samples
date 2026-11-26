import 'package:beeappie_flutter/beeappie_flutter.dart';
import 'package:flutter/material.dart';

import '../sample_setup.dart';
import '../sample_ui.dart';
import 'account_page.dart';
import 'analytics_page.dart';
import 'leaderboards_page.dart';
import 'remote_config_page.dart';
import 'remote_content_page.dart';
import 'support_page.dart';
import 'user_data_page.dart';

/// Started means BeeAppie answered: the app key is known and the user is ready (or created when first needed).
final SampleAction connection = ('Check the connection to BeeAppie', () async =>
    await BeeAppie.ensureStarted() ? 'Connected to BeeAppie' : 'Not connected: is the device online, and the app key right?', Kind.plain);

/// The actions that need no screen and leave the user as they are, one after the other; each result goes to [log]. A step
/// that needs something set up in the dashboard first (the sample's content, sign-in) says what, as SETUP, without failing.
Future<void> runSelfTest(void Function(String) log) async {
  var failed = 0;
  Future<void> run(SampleAction action) async {
    try {
      log(await action.$2());
    } on SetupNeeded catch (setup) {
      log('SETUP ${action.$1}: ${setup.message}');
    } on BeeAppieApiException catch (error) {
      if (error.code == ErrorCodes.notFound) {
        log('SETUP ${action.$1}: ${error.message} ${SetupNeeded.addContent}');
      } else {
        failed++;
        log('${action.$1} failed: $error');
      }
    } catch (error) {
      failed++;
      log('${action.$1} failed: $error');
    }
  }

  log('Self test started');
  if (SampleKey.inUse.value case final key?) log('KEY  $key');
  await run(('Allow everything', () async {
    await BeeAppie.setConsent(Consent.all);
    return '${await BeeAppie.consent()}';
  }, Kind.plain));
  for (final action in [signIn, trackEvent, reportError, setProperties, submitScore, refreshConfig]) {
    await run(action);
  }
  await run(('Sample config', () async {
    final values = await BeeAppie.config();
    final welcome = values.getString('welcome_message');
    if (welcome == null) throw SetupNeeded('the app has no welcome_message value. ${SetupNeeded.addContent}');
    return 'welcome_message=$welcome, max_lives=${values.getInt('max_lives')}';
  }, Kind.plain));
  for (final action in [entitlements, saveSetting, realTime, flush]) {
    await run(action);
  }
  await run(('Polls', () async {
    final polls = await BeeAppie.client.getPolls();
    if (polls.isEmpty) throw SetupNeeded('the app has no open poll. ${SetupNeeded.addContent}');
    final open = polls.where((p) => !p.hasVoted && p.options.isNotEmpty).firstOrNull;
    if (open == null) return '${polls.length} poll(s), all voted';
    await BeeAppie.client.vote(open.id, [PollChoice(open.options.first.id)]);
    return 'Voted in ${open.title}: ${(await BeeAppie.client.getPollResults(open.id)).totalVotes} vote(s)';
  }, Kind.plain));
  await run(('Announcements', () async {
    final items = await BeeAppie.client.getCommunications();
    if (items.isEmpty) throw SetupNeeded('the app has no announcement. ${SetupNeeded.addContent}');
    {
      await BeeAppie.client.markCommunicationViewed(items.first.id);
      await BeeAppie.client.markCommunicationAcknowledged(items.first.id);
    }
    return '${items.length}, first read and acknowledged';
  }, Kind.plain));
  await run(('Remote content', () => tips(), Kind.plain));
  await run(('Feedback', () async {
    final conversation = await BeeAppie.client.submitFeedback(FeedbackCategory.idea, 'Sent from the Flutter sample', rating: 5);
    return 'conversation ${conversation.id}';
  }, Kind.plain));
  await refreshStatus();
  log(failed == 0 ? 'Self test finished' : 'Self test finished: $failed failed');
}

List<Widget> selfTestPage(FeatureContext page) => [
      SampleButton('Run the self test', Kind.primary, () => runSelfTest(page.log)),
      page.button(connection),
    ];
