import * as React from 'react';
import { Avatar } from '@fluentui/react-components';
import { Chat, ChatMessage, ChatMyMessage } from '@fluentui-contrib/react-chat';

export const SampleChat = () => {
  return (
    <Chat>
      <ChatMessage avatar={<Avatar name="Ashley McCarthy"  />}>
       @ 5001 183A TOLL RD #I 100 
       added to the list of addresses. 
      </ChatMessage>
      <ChatMyMessage >Property account was updated</ChatMyMessage>
            <ChatMessage avatar={<Avatar name="Ashley McCarthy"  />}>
    Added Property Account Claim: 18793797.
      </ChatMessage>
    </Chat>
  );
};