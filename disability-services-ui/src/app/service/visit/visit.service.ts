import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { map, catchError, retry, timeout, tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service';

// ============================================================================
// Enums
// ============================================================================

export enum VisitStatus {
  Scheduled = 'Scheduled',
  InProgress = 'InProgress',
  Completed = 'Completed',
  Cancelled = 'Cancelled'
}

export enum NextAction {
  None = 'None',
  ReferToSpecialist = 'ReferToSpecialist',
  ReferToStaffMember = 'ReferToStaffMember',
  ScheduleFollowUp = 'ScheduleFollowUp',
  ProvideAssistiveDevice = 'ProvideAssistiveDevice'
}

// ============================================================================
// Interfaces
// ============================================================================

export interface VisitDto {
  id: string;
  personId: string;
  personName: string;
  caseId: string;
  caseNumber: string;
  serviceId?: string;
  serviceName?: string;
  serviceTypeId?: string;
  serviceTypeName?: string;
  serviceReferralId?: string;
  visitDate: string;
  status: string;
  location?: string;
  assessmentNotes?: string;
  results?: string;
  nextAction: string;
  referralNotes?: string;
  followUpDate?: string;
  completedDate?: string;
  createdAt: string;
  updatedAt: string;
}

export interface VisitSummaryDto {
  id: string;
  personName: string;
  serviceTypeName?: string;
  visitDate: string;
  status: string;
  location?: string;
  nextAction: string;
}

export interface QuickVisitRequest {
  isNewPerson: boolean;
  personId?: string;
  firstName?: string;
  lastName?: string;
  phone?: string;
  email?: string;
  idNumber?: string;
  serviceId?: string;
  serviceTypeId: string;
  visitDate: string;
  location?: string;
  assessmentNotes?: string;
  results?: string;
  nextAction: string;
  referralNotes?: string;
  followUpDate?: string;
}

export interface QuickVisitResultDto {
  visit: VisitDto;
  personId: string;
  personName: string;
  personWasCreated: boolean;
  caseId: string;
  caseNumber: string;
  caseWasCreated: boolean;
  serviceReferralId?: string;
}

export interface UpdateVisitRequest {
  status?: string;
  assessmentNotes?: string;
  results?: string;
  nextAction?: string;
  referralNotes?: string;
  followUpDate?: string;
  completedDate?: string;
}

export interface VisitSearchRequest {
  personId?: string;
  caseId?: string;
  status?: string;
  serviceTypeId?: string;
  dateFrom?: string;
  dateTo?: string;
  searchTerm?: string;
  page?: number;
  pageSize?: number;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

// ============================================================================
// Visit Service
// ============================================================================

@Injectable({
  providedIn: 'root'
})
export class VisitService {
  private readonly apiUrl = `${environment.apiUrl}/visits`;
  private readonly defaultTimeout = 30000;
  private readonly maxRetries = 2;

  private visitsSubject = new BehaviorSubject<VisitSummaryDto[]>([]);
  public visits$ = this.visitsSubject.asObservable();

  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) {}

  private getHttpOptions() {
    return {
      headers: this.authService.getAuthHeaders()
    };
  }

  // =========================================================================
  // Quick Create (the main feature)
  // =========================================================================

  quickCreate(request: QuickVisitRequest): Observable<QuickVisitResultDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ message: 'You must be logged in', status: 401 }));
    }

    return this.http.post<QuickVisitResultDto>(`${this.apiUrl}/quick-create`, request, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(error => this.handleError(error, 'Error creating visit'))
      );
  }

  // =========================================================================
  // Search & Retrieval
  // =========================================================================

  searchVisits(request: VisitSearchRequest): Observable<PagedResult<VisitSummaryDto>> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ message: 'You must be logged in', status: 401 }));
    }

    let params = new HttpParams();
    if (request.searchTerm?.trim()) params = params.set('searchTerm', request.searchTerm.trim());
    if (request.personId) params = params.set('personId', request.personId);
    if (request.caseId) params = params.set('caseId', request.caseId);
    if (request.status) params = params.set('status', request.status);
    if (request.serviceTypeId) params = params.set('serviceTypeId', request.serviceTypeId);
    if (request.dateFrom) params = params.set('dateFrom', request.dateFrom);
    if (request.dateTo) params = params.set('dateTo', request.dateTo);
    params = params.set('page', (request.page || 1).toString());
    params = params.set('pageSize', (request.pageSize || 20).toString());

    return this.http.get<PagedResult<VisitSummaryDto>>(this.apiUrl, {
      ...this.getHttpOptions(),
      params
    }).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      tap(result => this.visitsSubject.next(result.items)),
      catchError(error => this.handleError(error, 'Error searching visits'))
    );
  }

  getVisitById(id: string): Observable<VisitDto> {
    return this.http.get<VisitDto>(`${this.apiUrl}/${id}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        catchError(error => this.handleError(error, 'Error fetching visit'))
      );
  }

  getTodaysVisits(): Observable<VisitSummaryDto[]> {
    return this.http.get<VisitSummaryDto[]>(`${this.apiUrl}/today`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        tap(visits => this.visitsSubject.next(visits)),
        catchError(error => this.handleError(error, 'Error fetching today\'s visits'))
      );
  }

  getVisitsByPerson(personId: string): Observable<VisitSummaryDto[]> {
    return this.http.get<VisitSummaryDto[]>(`${this.apiUrl}/person/${personId}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        catchError(error => this.handleError(error, 'Error fetching person visits'))
      );
  }

  updateVisit(id: string, request: UpdateVisitRequest): Observable<VisitDto> {
    return this.http.put<VisitDto>(`${this.apiUrl}/${id}`, request, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(error => this.handleError(error, 'Error updating visit'))
      );
  }

  // =========================================================================
  // Helper Methods
  // =========================================================================

  getVisitStatuses(): { value: string; label: string }[] {
    return [
      { value: 'Scheduled', label: 'Scheduled' },
      { value: 'InProgress', label: 'In Progress' },
      { value: 'Completed', label: 'Completed' },
      { value: 'Cancelled', label: 'Cancelled' }
    ];
  }

  getNextActions(): { value: string; label: string }[] {
    return [
      { value: 'None', label: 'No further action' },
      { value: 'ReferToSpecialist', label: 'Refer to specialist' },
      { value: 'ReferToStaffMember', label: 'Refer to staff member' },
      { value: 'ScheduleFollowUp', label: 'Schedule follow-up' },
      { value: 'ProvideAssistiveDevice', label: 'Provide assistive device' }
    ];
  }

  getStatusColor(status: string): string {
    const colors: { [key: string]: string } = {
      'Scheduled': 'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200',
      'InProgress': 'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200',
      'Completed': 'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200',
      'Cancelled': 'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200'
    };
    return colors[status] || colors['Scheduled'];
  }

  getNextActionColor(action: string): string {
    const colors: { [key: string]: string } = {
      'None': 'bg-gray-100 text-gray-800',
      'ReferToSpecialist': 'bg-orange-100 text-orange-800',
      'ReferToStaffMember': 'bg-orange-100 text-orange-800',
      'ScheduleFollowUp': 'bg-blue-100 text-blue-800',
      'ProvideAssistiveDevice': 'bg-purple-100 text-purple-800'
    };
    return colors[action] || colors['None'];
  }

  formatNextAction(action: string): string {
    const labels: { [key: string]: string } = {
      'None': 'No action needed',
      'ReferToSpecialist': 'Refer to specialist',
      'ReferToStaffMember': 'Refer to staff member',
      'ScheduleFollowUp': 'Schedule follow-up',
      'ProvideAssistiveDevice': 'Provide assistive device'
    };
    return labels[action] || action;
  }

  // =========================================================================
  // Error Handling
  // =========================================================================

  private handleError(error: HttpErrorResponse, context: string): Observable<never> {
    console.error(`${context}:`, error);

    let errorMessage = 'An unexpected error occurred';

    if (error.error instanceof ErrorEvent) {
      errorMessage = `Network error: ${error.error.message}`;
    } else {
      switch (error.status) {
        case 0:
          errorMessage = 'Unable to connect to the server.';
          break;
        case 400:
          errorMessage = error.error?.message || 'Invalid request data provided';
          break;
        case 401:
          errorMessage = 'Authentication required. Please log in again.';
          this.authService.logout();
          break;
        case 403:
          errorMessage = 'You do not have permission to perform this action.';
          break;
        case 404:
          errorMessage = 'The requested visit was not found.';
          break;
        case 500:
          errorMessage = 'An internal server error occurred. Please try again later.';
          break;
        default:
          errorMessage = error.error?.message || `Server error (${error.status})`;
      }
    }

    return throwError(() => ({ message: errorMessage, status: error.status }));
  }
}
