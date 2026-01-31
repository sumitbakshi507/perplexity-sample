import { useState, useRef } from 'react';
import { UploadedDocument } from '../types';
import './DocumentUpload.css';

interface DocumentUploadProps {
  documents: UploadedDocument[];
  onDocumentUpload: (document: UploadedDocument) => void;
  onDocumentRemove: (documentId: string) => void;
  disabled?: boolean;
}

const DocumentUpload = ({ documents, onDocumentUpload, onDocumentRemove, disabled }: DocumentUploadProps) => {
  const [isDragging, setIsDragging] = useState(false);
  const [isUploading, setIsUploading] = useState(false);
  const fileInputRef = useRef<HTMLInputElement>(null);

  const handleDragOver = (e: React.DragEvent) => {
    e.preventDefault();
    if (!disabled) {
      setIsDragging(true);
    }
  };

  const handleDragLeave = (e: React.DragEvent) => {
    e.preventDefault();
    setIsDragging(false);
  };

  const handleDrop = async (e: React.DragEvent) => {
    e.preventDefault();
    setIsDragging(false);

    if (disabled) return;

    const files = Array.from(e.dataTransfer.files);
    if (files.length > 0) {
      await uploadFile(files[0]);
    }
  };

  const handleFileSelect = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const files = e.target.files;
    if (files && files.length > 0) {
      await uploadFile(files[0]);
    }
    // Reset input
    if (fileInputRef.current) {
      fileInputRef.current.value = '';
    }
  };

  const uploadFile = async (file: File) => {
    const allowedTypes = [
      'application/pdf',
      'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
      'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
    ];

    if (!allowedTypes.includes(file.type)) {
      alert('Only PDF, DOCX, and XLSX files are supported');
      return;
    }

    if (file.size > 10 * 1024 * 1024) {
      alert('File size must be less than 10MB');
      return;
    }

    setIsUploading(true);

    try {
      const formData = new FormData();
      formData.append('file', file);

      const response = await fetch('/api/document/upload', {
        method: 'POST',
        body: formData,
      });

      if (!response.ok) {
        const error = await response.text();
        throw new Error(error || 'Upload failed');
      }

      const document: UploadedDocument = await response.json();
      onDocumentUpload(document);
    } catch (error: any) {
      console.error('Error uploading file:', error);
      alert(`Error uploading file: ${error.message}`);
    } finally {
      setIsUploading(false);
    }
  };

  const handleRemove = async (documentId: string) => {
    try {
      const response = await fetch(`/api/document/${documentId}`, {
        method: 'DELETE',
      });

      if (response.ok) {
        onDocumentRemove(documentId);
      }
    } catch (error) {
      console.error('Error removing document:', error);
    }
  };

  const formatFileSize = (bytes: number) => {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
    return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
  };

  return (
    <div className="document-upload">
      <div
        className={`drop-zone ${isDragging ? 'dragging' : ''} ${disabled ? 'disabled' : ''}`}
        onDragOver={handleDragOver}
        onDragLeave={handleDragLeave}
        onDrop={handleDrop}
        onClick={() => !disabled && fileInputRef.current?.click()}
      >
        <input
          ref={fileInputRef}
          type="file"
          accept=".pdf,.docx,.xlsx"
          onChange={handleFileSelect}
          disabled={disabled}
          style={{ display: 'none' }}
        />
        {isUploading ? (
          <div className="upload-status">
            <div className="spinner"></div>
            <p>Uploading and processing...</p>
          </div>
        ) : (
          <>
            <div className="upload-icon">📄</div>
            <p className="upload-text">
              <strong>Drop files here</strong> or click to browse
            </p>
            <p className="upload-hint">Supported: PDF, DOCX, XLSX (max 10MB)</p>
          </>
        )}
      </div>

      {documents.length > 0 && (
        <div className="documents-list">
          <h4>Uploaded Documents ({documents.length})</h4>
          {documents.map((doc) => (
            <div key={doc.id} className="document-item">
              <div className="document-icon">📄</div>
              <div className="document-info">
                <div className="document-name">{doc.fileName}</div>
                <div className="document-meta">
                  {formatFileSize(doc.fileSize)} • {doc.characterCount.toLocaleString()} characters
                </div>
              </div>
              <button
                className="remove-button"
                onClick={() => handleRemove(doc.id)}
                disabled={disabled}
                title="Remove document"
              >
                ✕
              </button>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

export default DocumentUpload;
