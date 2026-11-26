import React from 'react';
import BeeAppie from '@beeappie/react-native';
import { Button, screen, type Action, type FeatureContext } from '../sampleUi';

const reportProblem: Action = [
  'Report a problem from code',
  async () => {
    const conversation = await BeeAppie.client.createConversation('Problem in the sample');
    await BeeAppie.client.sendMessage(conversation.id, { text: 'The checkout button does nothing.' });
    await BeeAppie.openConversation(conversation.id);
    return 'Conversation started';
  },
];

const closeLatest: Action = [
  'Rename and close my latest conversation',
  async () => {
    const latest = (await BeeAppie.client.getConversations())
      .filter(c => c.status !== 'Closed')
      .sort((a, b) => (b.lastMessageAt ?? b.createdAt ?? '').localeCompare(a.lastMessageAt ?? a.createdAt ?? ''))[0];
    if (!latest) return 'No open conversation';
    await BeeAppie.client.renameConversation(latest.id, `${latest.title ?? 'Conversation'} (solved)`);
    await BeeAppie.client.closeConversation(latest.id);
    return 'Renamed and closed: the team sees it as solved';
  },
];

export const realTime: Action = [
  'Test the real-time connection',
  async () => {
    // A message sent over HTTP comes back on the live connection, as the team's replies do.
    const chat = await BeeAppie.chat();
    const conversation = await BeeAppie.client.createConversation('Real-time test');
    await chat.joinConversation(conversation.id);
    const received = new Promise<string>((resolve, reject) => {
      const stop = chat.addListener(event => {
        if (event.kind === 'message' && event.message.conversationId === conversation.id) {
          stop();
          resolve(event.message.text ?? '');
        }
      });
      setTimeout(() => reject(new Error('nothing arrived in 10 seconds')), 10000);
    });
    await BeeAppie.client.sendMessage(conversation.id, { text: 'Hello in real time' });
    return `Received "${await received}" over the live connection`;
  },
];

export function SupportPage({ page }: { page: FeatureContext }) {
  // The ready-made screens: the user's conversations with the team, and the feedback form.
  return (
    <>
      {[screen('Support chat', 'support', 'primary'), screen('Send feedback', 'feedback'), reportProblem, closeLatest, realTime].map(action => (
        <Button key={action[0]} action={action} page={page} />
      ))}
    </>
  );
}
