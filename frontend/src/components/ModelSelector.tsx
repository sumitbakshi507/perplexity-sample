import { PerplexityModel, PERPLEXITY_MODELS } from '../types';
import './ModelSelector.css';

interface ModelSelectorProps {
  selectedModel: PerplexityModel;
  onModelChange: (model: PerplexityModel) => void;
  disabled?: boolean;
}

const ModelSelector = ({ selectedModel, onModelChange, disabled }: ModelSelectorProps) => {
  return (
    <div className="model-selector">
      <label htmlFor="model-select" className="model-label">
        AI Model:
      </label>
      <select
        id="model-select"
        value={selectedModel}
        onChange={(e) => onModelChange(e.target.value as PerplexityModel)}
        disabled={disabled}
        className="model-select"
      >
        {PERPLEXITY_MODELS.map((model) => (
          <option key={model.value} value={model.value}>
            {model.label} - {model.description}
          </option>
        ))}
      </select>
    </div>
  );
};

export default ModelSelector;
