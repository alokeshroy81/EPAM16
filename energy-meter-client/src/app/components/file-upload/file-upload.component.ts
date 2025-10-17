import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MeterReadingService, MeterReadingUploadResult } from '../../services/meter-reading.service';

@Component({
  selector: 'app-file-upload',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="upload-container">
      <h2>Meter Reading Upload</h2>
      
      <div class="upload-area" 
           (click)="fileInput.click()"
           (dragover)="onDragOver($event)"
           (dragleave)="onDragLeave($event)"
           (drop)="onDrop($event)"
           [class.drag-over]="isDragOver">
        
        <input #fileInput
               type="file"
               accept=".csv"
               (change)="onFileSelected($event)"
               style="display: none">
        
        <div class="upload-content">
          <svg class="upload-icon" width="64" height="64" viewBox="0 0 24 24" fill="currentColor">
            <path d="M14,2H6A2,2 0 0,0 4,4V20A2,2 0 0,0 6,22H18A2,2 0 0,0 20,20V8L14,2M18,20H6V4H13V9H18V20Z" />
          </svg>
          
          <p *ngIf="!selectedFile">
            <strong>Click to upload</strong> or drag and drop<br>
            CSV files only
          </p>
          
          <p *ngIf="selectedFile" class="selected-file">
            <strong>Selected:</strong> {{selectedFile.name}}
          </p>
        </div>
      </div>

      <button class="upload-btn" 
              [disabled]="!selectedFile || isUploading"
              (click)="uploadFile()">
        {{ isUploading ? 'Uploading...' : 'Upload Meter Readings' }}
      </button>

      <div *ngIf="uploadResult" class="result-container">
        <h3>Upload Results</h3>
        <div class="result-stats">
          <div class="stat success">
            <span class="label">Successful:</span>
            <span class="value">{{uploadResult.successfulReadings}}</span>
          </div>
          <div class="stat failed">
            <span class="label">Failed:</span>
            <span class="value">{{uploadResult.failedReadings}}</span>
          </div>
        </div>
      </div>

      <div *ngIf="errorMessage" class="error-message">
        {{errorMessage}}
      </div>
    </div>
  `,
  styles: [`
    .upload-container {
      max-width: 600px;
      margin: 0 auto;
      padding: 2rem;
      font-family: Arial, sans-serif;
    }

    h2 {
      text-align: center;
      color: #333;
      margin-bottom: 2rem;
    }

    .upload-area {
      border: 2px dashed #ccc;
      border-radius: 10px;
      padding: 3rem 2rem;
      text-align: center;
      cursor: pointer;
      transition: all 0.3s ease;
      margin-bottom: 2rem;
    }

    .upload-area:hover,
    .upload-area.drag-over {
      border-color: #007bff;
      background-color: #f8f9fa;
    }

    .upload-content {
      color: #666;
    }

    .upload-icon {
      color: #ccc;
      margin-bottom: 1rem;
    }

    .selected-file {
      color: #007bff;
      font-weight: 500;
    }

    .upload-btn {
      width: 100%;
      padding: 1rem;
      background-color: #007bff;
      color: white;
      border: none;
      border-radius: 5px;
      font-size: 1rem;
      cursor: pointer;
      transition: background-color 0.3s ease;
    }

    .upload-btn:hover:not(:disabled) {
      background-color: #0056b3;
    }

    .upload-btn:disabled {
      background-color: #ccc;
      cursor: not-allowed;
    }

    .result-container {
      margin-top: 2rem;
      padding: 1.5rem;
      border: 1px solid #ddd;
      border-radius: 5px;
      background-color: #f9f9f9;
    }

    .result-container h3 {
      margin-top: 0;
      color: #333;
    }

    .result-stats {
      display: flex;
      gap: 2rem;
    }

    .stat {
      display: flex;
      flex-direction: column;
      align-items: center;
      padding: 1rem;
      border-radius: 5px;
      min-width: 120px;
    }

    .stat.success {
      background-color: #d4edda;
      border: 1px solid #c3e6cb;
    }

    .stat.failed {
      background-color: #f8d7da;
      border: 1px solid #f5c6cb;
    }

    .stat .label {
      font-size: 0.9rem;
      color: #666;
      margin-bottom: 0.5rem;
    }

    .stat .value {
      font-size: 2rem;
      font-weight: bold;
      color: #333;
    }

    .error-message {
      margin-top: 1rem;
      padding: 1rem;
      background-color: #f8d7da;
      color: #721c24;
      border: 1px solid #f5c6cb;
      border-radius: 5px;
    }
  `]
})
export class FileUploadComponent {
  selectedFile: File | null = null;
  isUploading = false;
  isDragOver = false;
  uploadResult: MeterReadingUploadResult | null = null;
  errorMessage: string | null = null;

  constructor(private meterReadingService: MeterReadingService) {}

  onDragOver(event: DragEvent) {
    event.preventDefault();
    this.isDragOver = true;
  }

  onDragLeave(event: DragEvent) {
    event.preventDefault();
    this.isDragOver = false;
  }

  onDrop(event: DragEvent) {
    event.preventDefault();
    this.isDragOver = false;
    
    const files = event.dataTransfer?.files;
    if (files && files.length > 0) {
      this.handleFile(files[0]);
    }
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    const files = input.files;
    if (files && files.length > 0) {
      this.handleFile(files[0]);
    }
  }

  private handleFile(file: File) {
    if (!file.name.toLowerCase().endsWith('.csv')) {
      this.errorMessage = 'Please select a CSV file';
      return;
    }
    
    this.selectedFile = file;
    this.errorMessage = null;
    this.uploadResult = null;
  }

  uploadFile() {
    if (!this.selectedFile) return;

    this.isUploading = true;
    this.errorMessage = null;

    this.meterReadingService.uploadMeterReadings(this.selectedFile).subscribe({
      next: (result: MeterReadingUploadResult) => {
        this.uploadResult = result;
        this.isUploading = false;
      },
      error: (error: Error) => {
        this.errorMessage = `Upload failed: ${error.message}`;
        this.isUploading = false;
      }
    });
  }
}