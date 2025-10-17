import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MeterReadingService, PagedResult, MeterReadingDto, MeterReadingQuery } from '../../services/meter-reading.service';

@Component({
  selector: 'app-meter-reading-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="list-container">
      <h2>Meter Readings</h2>
      
      <!-- Filter Section -->
      <div class="filter-section">
        <div class="filter-group">
          <label for="accountFilter">Filter by Account Name:</label>
          <input 
            id="accountFilter"
            type="text" 
            [(ngModel)]="accountNameFilter" 
            (input)="onFilterChange()"
            placeholder="Enter first name or last name"
            class="filter-input">
          <button (click)="clearFilter()" class="clear-btn" *ngIf="accountNameFilter">Clear</button>
        </div>
      </div>

      <!-- Loading State -->
      <div *ngIf="isLoading" class="loading">
        Loading meter readings...
      </div>

      <!-- Error State -->
      <div *ngIf="errorMessage" class="error-message">
        {{errorMessage}}
      </div>

      <!-- Results Info -->
      <div *ngIf="pagedResult && !isLoading" class="results-info">
        Showing {{getStartIndex()}} - {{getEndIndex()}} of {{pagedResult.totalCount}} records
        <span *ngIf="accountNameFilter" class="filter-info">
          (filtered by "{{accountNameFilter}}")
        </span>
      </div>

      <!-- Table -->
      <div *ngIf="pagedResult && !isLoading" class="table-container">
        <table class="readings-table">
          <thead>
            <tr>
              <th>Account ID</th>
              <th>Account Name</th>
              <th>Reading Date/Time</th>
              <th>Meter Value</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let reading of pagedResult.items">
              <td>{{reading.accountId}}</td>
              <td>{{reading.accountFullName}}</td>
              <td>{{formatDateTime(reading.meterReadingDateTime)}}</td>
              <td>{{reading.meterReadValue}}</td>
            </tr>
          </tbody>
        </table>

        <!-- No Results -->
        <div *ngIf="pagedResult.items.length === 0" class="no-results">
          <p>No meter readings found.</p>
          <p *ngIf="accountNameFilter">Try adjusting your filter or <button (click)="clearFilter()" class="link-btn">clear the filter</button>.</p>
        </div>
      </div>

      <!-- Pagination -->
      <div *ngIf="pagedResult && pagedResult.totalPages > 1" class="pagination">
        <button 
          (click)="goToPage(1)" 
          [disabled]="!pagedResult.hasPreviousPage"
          class="page-btn">
          First
        </button>
        
        <button 
          (click)="goToPage(currentPage - 1)" 
          [disabled]="!pagedResult.hasPreviousPage"
          class="page-btn">
          Previous
        </button>
        
        <span class="page-info">
          Page {{currentPage}} of {{pagedResult.totalPages}}
        </span>
        
        <button 
          (click)="goToPage(currentPage + 1)" 
          [disabled]="!pagedResult.hasNextPage"
          class="page-btn">
          Next
        </button>
        
        <button 
          (click)="goToPage(pagedResult.totalPages)" 
          [disabled]="!pagedResult.hasNextPage"
          class="page-btn">
          Last
        </button>

        <div class="page-size-control">
          <label for="pageSize">Items per page:</label>
          <select id="pageSize" [(ngModel)]="pageSize" (change)="onPageSizeChange()" class="page-size-select">
            <option value="10">10</option>
            <option value="25">25</option>
            <option value="50">50</option>
            <option value="100">100</option>
          </select>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .list-container {
      max-width: 1200px;
      margin: 0 auto;
      padding: 2rem;
      font-family: Arial, sans-serif;
    }

    h2 {
      color: #333;
      margin-bottom: 2rem;
    }

    .filter-section {
      background-color: #f8f9fa;
      padding: 1.5rem;
      border-radius: 8px;
      margin-bottom: 2rem;
    }

    .filter-group {
      display: flex;
      align-items: center;
      gap: 1rem;
      flex-wrap: wrap;
    }

    .filter-group label {
      font-weight: 500;
      color: #555;
    }

    .filter-input {
      padding: 0.5rem;
      border: 1px solid #ddd;
      border-radius: 4px;
      min-width: 250px;
    }

    .clear-btn {
      padding: 0.5rem 1rem;
      background-color: #6c757d;
      color: white;
      border: none;
      border-radius: 4px;
      cursor: pointer;
    }

    .clear-btn:hover {
      background-color: #545b62;
    }

    .loading {
      text-align: center;
      padding: 3rem;
      color: #666;
      font-size: 1.1rem;
    }

    .error-message {
      background-color: #f8d7da;
      color: #721c24;
      border: 1px solid #f5c6cb;
      border-radius: 5px;
      padding: 1rem;
      margin-bottom: 2rem;
    }

    .results-info {
      margin-bottom: 1rem;
      color: #666;
      font-size: 0.9rem;
    }

    .filter-info {
      font-style: italic;
      color: #007bff;
    }

    .table-container {
      background-color: white;
      border-radius: 8px;
      overflow: hidden;
      box-shadow: 0 2px 4px rgba(0,0,0,0.1);
      margin-bottom: 2rem;
    }

    .readings-table {
      width: 100%;
      border-collapse: collapse;
    }

    .readings-table th,
    .readings-table td {
      padding: 1rem;
      text-align: left;
      border-bottom: 1px solid #eee;
    }

    .readings-table th {
      background-color: #f8f9fa;
      font-weight: 600;
      color: #333;
    }

    .readings-table tbody tr:hover {
      background-color: #f5f5f5;
    }

    .no-results {
      padding: 3rem;
      text-align: center;
      color: #666;
    }

    .link-btn {
      background: none;
      border: none;
      color: #007bff;
      cursor: pointer;
      text-decoration: underline;
    }

    .link-btn:hover {
      color: #0056b3;
    }

    .pagination {
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 1rem;
      flex-wrap: wrap;
    }

    .page-btn {
      padding: 0.5rem 1rem;
      border: 1px solid #ddd;
      background-color: white;
      cursor: pointer;
      border-radius: 4px;
    }

    .page-btn:hover:not(:disabled) {
      background-color: #f8f9fa;
    }

    .page-btn:disabled {
      opacity: 0.5;
      cursor: not-allowed;
    }

    .page-info {
      color: #666;
      font-weight: 500;
    }

    .page-size-control {
      display: flex;
      align-items: center;
      gap: 0.5rem;
    }

    .page-size-select {
      padding: 0.25rem;
      border: 1px solid #ddd;
      border-radius: 4px;
    }

    @media (max-width: 768px) {
      .readings-table {
        font-size: 0.9rem;
      }
      
      .readings-table th,
      .readings-table td {
        padding: 0.75rem 0.5rem;
      }

      .filter-group {
        flex-direction: column;
        align-items: stretch;
      }

      .filter-input {
        min-width: unset;
      }
    }
  `]
})
export class MeterReadingListComponent implements OnInit {
  pagedResult: PagedResult<MeterReadingDto> | null = null;
  isLoading = false;
  errorMessage: string | null = null;
  currentPage = 1;
  pageSize = 10;
  accountNameFilter = '';
  private filterTimeout: any;

  constructor(private meterReadingService: MeterReadingService) {}

  ngOnInit() {
    this.loadMeterReadings();
  }

  loadMeterReadings() {
    this.isLoading = true;
    this.errorMessage = null;

    const query: MeterReadingQuery = {
      page: this.currentPage,
      pageSize: this.pageSize,
      accountNameFilter: this.accountNameFilter || undefined
    };

    this.meterReadingService.getMeterReadings(query).subscribe({
      next: (result) => {
        this.pagedResult = result;
        this.isLoading = false;
      },
      error: (error) => {
        this.errorMessage = `Failed to load meter readings: ${error.error?.message || error.message}`;
        this.isLoading = false;
      }
    });
  }

  onFilterChange() {
    clearTimeout(this.filterTimeout);
    this.filterTimeout = setTimeout(() => {
      this.currentPage = 1;
      this.loadMeterReadings();
    }, 500);
  }

  clearFilter() {
    this.accountNameFilter = '';
    this.currentPage = 1;
    this.loadMeterReadings();
  }

  goToPage(page: number) {
    this.currentPage = page;
    this.loadMeterReadings();
  }

  onPageSizeChange() {
    this.currentPage = 1;
    this.loadMeterReadings();
  }

  getStartIndex(): number {
    if (!this.pagedResult) return 0;
    return (this.currentPage - 1) * this.pageSize + 1;
  }

  getEndIndex(): number {
    if (!this.pagedResult) return 0;
    return Math.min(this.currentPage * this.pageSize, this.pagedResult.totalCount);
  }

  formatDateTime(dateTimeString: string): string {
    const date = new Date(dateTimeString);
    return date.toLocaleString();
  }
}