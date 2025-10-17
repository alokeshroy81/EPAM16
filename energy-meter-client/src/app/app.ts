import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FileUploadComponent } from './components/file-upload/file-upload.component';
import { MeterReadingListComponent } from './components/meter-reading-list/meter-reading-list.component';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, CommonModule, FileUploadComponent, MeterReadingListComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('energy-meter-client');
  activeTab: 'upload' | 'list' = 'upload';

  setActiveTab(tab: 'upload' | 'list') {
    this.activeTab = tab;
  }
}
