import 'dart:async';

import 'package:beeappie_flutter/beeappie_flutter.dart';
import 'package:flutter/material.dart';

import '../sample_ui.dart';

final SampleAction reportProblem = ('Report a problem from code', () async {
  final conversation = await BeeAppie.client.createConversation(title: 'Problem in the sample');
  await BeeAppie.client.sendMessage(conversation.id, text: 'The checkout button does nothing.');
  await BeeAppie.openConversation(conversation.id);
  return 'Conversation started';
}, Kind.plain);

final SampleAction closeLatest = ('Rename and close my latest conversation', () async {
  final open = (await BeeAppie.client.getConversations()).where((c) => c.status != ConversationStatus.closed).toList()
    ..sort((a, b) => (b.lastMessageAt ?? b.createdAt ?? DateTime(0)).compareTo(a.lastMessageAt ?? a.createdAt ?? DateTime(0)));
  if (open.isEmpty) return 'No open conversation';
  await BeeAppie.client.renameConversation(open.first.id, '${open.first.title ?? 'Conversation'} (solved)');
  await BeeAppie.client.closeConversation(open.first.id);
  return 'Renamed and closed: the team sees it as solved';
}, Kind.plain);

final SampleAction realTime = ('Test the real-time connection', () async {
  // A message sent over HTTP comes back on the live connection, as the team's replies do.
  final chat = await BeeAppie.chat();
  final conversation = await BeeAppie.client.createConversation(title: 'Real-time test');
  await chat.joinConversation(conversation.id);
  final received = Completer<String>();
  final subscription = chat.events.listen((event) {
    if (event is ChatMessage && event.message.conversationId == conversation.id && !received.isCompleted) {
      received.complete(event.message.text ?? '');
    }
  });
  await BeeAppie.client.sendMessage(conversation.id, text: 'Hello in real time');
  final text = await received.future.timeout(const Duration(seconds: 10));
  await subscription.cancel();
  return 'Received "$text" over the live connection';
}, Kind.plain);

List<Widget> supportPage(FeatureContext page) => [
      // The ready-made screens: the user's conversations with the team, and the feedback form.
      page.button(screen('Support chat', BeeAppieScreen.support, Kind.primary)),
      page.button(screen('Send feedback', BeeAppieScreen.feedback)),
      for (final action in [reportProblem, closeLatest, realTime]) page.button(action),
    ];
