export interface Message {
  id: string;
  role: 'user' | 'assistant';
  content: string;
  timestamp: Date;
}

export type PerplexityModel = 
  | 'llama-3.1-sonar-small-128k-online'
  | 'llama-3.1-sonar-large-128k-online'
  | 'llama-3.1-sonar-huge-128k-online';

export interface ModelOption {
  value: PerplexityModel;
  label: string;
  description: string;
}

export const PERPLEXITY_MODELS: ModelOption[] = [
  {
    value: 'llama-3.1-sonar-small-128k-online',
    label: 'Sonar Small',
    description: 'Fast and cost-effective'
  },
  {
    value: 'llama-3.1-sonar-large-128k-online',
    label: 'Sonar Large',
    description: 'More powerful responses'
  },
  {
    value: 'llama-3.1-sonar-huge-128k-online',
    label: 'Sonar Huge',
    description: 'Most capable model'
  }
];

export interface UploadedDocument {
  id: string;
  fileName: string;
  fileSize: number;
  uploadedAt: string;
  characterCount: number;
}
