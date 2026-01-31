import { useEffect, useRef } from 'react';
import { Message } from '../types';
import './MessageList.css';

interface MessageListProps {
  messages: Message[];
  streamingMessage: string;
  isStreaming: boolean;
}

const MessageList = ({ messages, streamingMessage, isStreaming }: MessageListProps) => {
  const messagesEndRef = useRef<HTMLDivElement>(null);

  const scrollToBottom = () => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  };

  useEffect(() => {
    scrollToBottom();
  }, [messages, streamingMessage]);

  return (
    <div className="message-list">
      {messages.length === 0 && !isStreaming && (
        <div className="empty-state">
          <div className="empty-icon">💬</div>
          <h2>Start a conversation</h2>
          <p>Send a message to begin chatting</p>
        </div>
      )}
      {messages.map((message) => (
        <div
          key={message.id}
          className={`message ${message.role}`}
        >
          <div className="message-content">
            <div className="message-role">
              {message.role === 'user' ? '👤 You' : '🤖 Assistant'}
            </div>
            <div className="message-text">{message.content}</div>
            <div className="message-time">
              {message.timestamp.toLocaleTimeString()}
            </div>
          </div>
        </div>
      ))}
      {streamingMessage && (
        <div className="message assistant streaming">
          <div className="message-content">
            <div className="message-role">🤖 Assistant</div>
            <div className="message-text">
              {streamingMessage}
              <span className="cursor">▋</span>
            </div>
          </div>
        </div>
      )}
      <div ref={messagesEndRef} />
    </div>
  );
};

export default MessageList;
