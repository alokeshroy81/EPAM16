import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

/**
 * Result of meter reading CSV upload
 */
export interface MeterReadingUploadResult {
  successfulReadings: number;
  failedReadings: number;
  totalReadings: number;
  failedReadingDetails?: FailedReadingDetail[];
}

/**
 * Details about a reading that failed to process
 */
export interface FailedReadingDetail {
  lineNumber: number;
  accountId?: string;
  dateTime?: string;
  meterValue?: string;
  reason: string;
}

/**
 * Meter reading data transfer object
 */
export interface MeterReadingDto {
  id: number;
  accountId: number;
  meterReadingDateTime: string;
  meterReadValue: number;
  accountFirstName: string;
  accountLastName: string;
  accountFullName: string;
}

/**
 * Paginated result wrapper
 */
export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

/**
 * Query parameters for fetching meter readings
 */
export interface MeterReadingQuery {
  page: number;
  pageSize: number;
  accountNameFilter?: string;
}

/**
 * API error response structure
 */
export interface ProblemDetails {
  title: string;
  detail: string;
  status: number;
}

/**
 * Service for managing meter readings
 */
@Injectable({
  providedIn: 'root'
})
export class MeterReadingService {
  private readonly apiUrl = 'http://localhost:5000/api/meter-reading';

  constructor(private http: HttpClient) { }

  /**
   * Upload a CSV file containing meter readings
   * @param file The CSV file to upload
   * @param includeDetails Whether to include detailed failure information
   * @returns Observable of upload result
   */
  uploadMeterReadings(file: File, includeDetails: boolean = false): Observable<MeterReadingUploadResult> {
    const formData = new FormData();
    formData.append('file', file);

    let params = new HttpParams();
    if (includeDetails) {
      params = params.set('includeDetails', 'true');
    }

    return this.http.post<MeterReadingUploadResult>(
      `${this.apiUrl}/meter-reading-uploads`,
      formData,
      { params }
    ).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Retrieve paginated meter readings with optional filtering
   * @param query Query parameters for pagination and filtering
   * @returns Observable of paginated results
   */
  getMeterReadings(query: MeterReadingQuery): Observable<PagedResult<MeterReadingDto>> {
    let params = new HttpParams()
      .set('page', query.page.toString())
      .set('pageSize', query.pageSize.toString());

    if (query.accountNameFilter) {
      params = params.set('accountNameFilter', query.accountNameFilter);
    }

    return this.http.get<PagedResult<MeterReadingDto>>(this.apiUrl, { params })
      .pipe(
        catchError(this.handleError)
      );
  }

  /**
   * Delete a meter reading by its ID
   * @param id The ID of the meter reading to delete
   * @returns Observable that completes when deletion is successful
   */
  deleteMeterReading(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`)
      .pipe(
        catchError(this.handleError)
      );
  }

  /**
   * Handle HTTP errors
   */
  private handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage = 'An unknown error occurred';

    if (error.error instanceof ErrorEvent) {
      // Client-side error
      errorMessage = `Client error: ${error.error.message}`;
    } else {
      // Server-side error
      if (error.error && typeof error.error === 'object' && 'detail' in error.error) {
        const problemDetails = error.error as ProblemDetails;
        errorMessage = problemDetails.detail || problemDetails.title;
      } else {
        errorMessage = `Server error: ${error.status} - ${error.statusText}`;
      }
    }

    console.error('API Error:', errorMessage, error);
    return throwError(() => new Error(errorMessage));
  }
}