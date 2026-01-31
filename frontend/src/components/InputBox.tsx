import { useState, KeyboardEvent } from 'react';
import { PerplexityModel } from '../types';
import ModelSelector from './ModelSelector';
import './InputBox.css';

interface InputBoxProps {
  onSendMessage: (message: string) => void;
  isLoading: boolean;
  onStopStreaming: () => void;
  selectedModel: PerplexityModel;
  onModelChange: (model: PerplexityModel) => void;
}

const InputBox = ({ onSendMessage, isLoading, onStopStreaming, selectedModel, onModelChange }: InputBoxProps) => {
  const [input, setInput] = useState('');

  const handleSend = () => {
    if (input.trim() && !isLoading) {
      onSendMessage(input.trim());
      setInput('');
    }
  };

  const handleKeyPress = (e: KeyboardEvent<HTMLTextAreaElement>) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      handleSend();
    }
  };

  return (
    <div className="input-box">
      <ModelSelector
        selectedModel={selectedModel}
        onModelChange={onModelChange}
        disabled={isLoading}
      />
      <div className="input-container">
        <textarea
          value={input}
          onChange={(e) => setInput(e.target.value)}
          onKeyPress={handleKeyPress}
          placeholder="Type your message here..."
          disabled={isLoading}
          rows={1}
        />
        {isLoading ? (
          <button 
            className="stop-button" 
            onClick={onStopStreaming}
            title="Stop streaming"
          >
            ⬛ Stop
          </button>
        ) : (
          <button 
            className="send-button" 
            onClick={handleSend}
            disabled={!input.trim() || isLoading}
            title="Send message"
          >
            ➤ Send
          </button>
        )}
      </div>
    </div>
  );
};

export default InputBox;
