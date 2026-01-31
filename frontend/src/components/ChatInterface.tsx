import { useState, useRef, useEffect } from 'react';
import { Message, PerplexityModel, UploadedDocument } from '../types';
import MessageList from './MessageList';
import InputBox from './InputBox';
import DocumentUpload from './DocumentUpload';
import './ChatInterface.css';

const ChatInterface = () => {
  const [messages, setMessages] = useState<Message[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [streamingMessage, setStreamingMessage] = useState('');
  const [selectedModel, setSelectedModel] = useState<PerplexityModel>('llama-3.1-sonar-small-128k-online');
  const [documents, setDocuments] = useState<UploadedDocument[]>([]);
  const abortControllerRef = useRef<AbortController | null>(null);

  const sendMessage = async (content: string) => {
    const userMessage: Message = {
      id: Date.now().toString(),
      role: 'user',
      content,
      timestamp: new Date(),
    };

    setMessages(prev => [...prev, userMessage]);
    setIsLoading(true);
    setStreamingMessage('');

    abortControllerRef.current = new AbortController();

    try {
      const response = await fetch('/api/chat/stream', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ 
          message: content,
          model: selectedModel,
          documentIds: documents.length > 0 ? documents.map(d => d.id) : undefined
        }),
        signal: abortControllerRef.current.signal,
      });

      if (!response.ok) {
        throw new Error('Network response was not ok');
      }

      const reader = response.body?.getReader();
      const decoder = new TextDecoder();
      let accumulatedText = '';

      if (reader) {
        while (true) {
          const { done, value } = await reader.read();
          
          if (done) break;
          
          const chunk = decoder.decode(value, { stream: true });
          accumulatedText += chunk;
          setStreamingMessage(accumulatedText);
        }
      }

      // Add the complete assistant message
      const assistantMessage: Message = {
        id: (Date.now() + 1).toString(),
        role: 'assistant',
        content: accumulatedText,
        timestamp: new Date(),
      };

      setMessages(prev => [...prev, assistantMessage]);
      setStreamingMessage('');
    } catch (error: any) {
      if (error.name !== 'AbortError') {
        console.error('Error sending message:', error);
        const errorMessage: Message = {
          id: (Date.now() + 1).toString(),
          role: 'assistant',
          content: 'Sorry, there was an error processing your request.',
          timestamp: new Date(),
        };
        setMessages(prev => [...prev, errorMessage]);
      }
    } finally {
      setIsLoading(false);
      abortControllerRef.current = null;
    }
  };

  const stopStreaming = () => {
    if (abortControllerRef.current) {
      abortControllerRef.current.abort();
      setIsLoading(false);
    }
  };

  const handleDocumentUpload = (document: UploadedDocument) => {
    setDocuments(prev => [...prev, document]);
  };

  const handleDocumentRemove = (documentId: string) => {
    setDocuments(prev => prev.filter(d => d.id !== documentId));
  };

  return (
    <div className="chat-interface">
      <div className="chat-header">
        <h1>Chat Prompt</h1>
        {documents.length > 0 && (
          <div className="document-badge">
            📄 {documents.length} document{documents.length > 1 ? 's' : ''} attached
          </div>
        )}
      </div>
      <div className="chat-content">
        <MessageList 
          messages={messages} 
          streamingMessage={streamingMessage}
          isStreaming={isLoading}
        />
      </div>
      <div className="chat-footer">
        <DocumentUpload
          documents={documents}
          onDocumentUpload={handleDocumentUpload}
          onDocumentRemove={handleDocumentRemove}
          disabled={isLoading}
        />
        <InputBox 
          onSendMessage={sendMessage} 
          isLoading={isLoading}
          onStopStreaming={stopStreaming}
          selectedModel={selectedModel}
          onModelChange={setSelectedModel}
        />
      </div>
    </div>
  );
};

export default ChatInterface;
