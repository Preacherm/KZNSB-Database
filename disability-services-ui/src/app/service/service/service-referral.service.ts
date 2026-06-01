import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { map, catchError, retry, timeout, tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service';

// ============================================================================
// DTOs and Interfaces
// ============================================================================

export enum ReferralStatus {
  Pending = 'Pending',
  Accepted = 'Accepted',
  InProgress = 'InProgress',
  Completed = 'Completed',
  Cancelled = 'Cancelled',
  Rejected = 'Rejected',
  OnWaitingList = 'OnWaitingList'
}

export enum ReferralPriority {
  Low = 'Low',
  Medium = 'Medium',
  High = 'High',
  Urgent = 'Urgent'
}

export enum ReferralUrgency {
  Routine = 'Routine',
  Urgent = 'Urgent',
  Emergency = 'Emergency'
}

export interface ServiceReferralDto {
  id: string;
  caseId: string;
  caseNumber?: string;
  personId?: string;
  personName?: string;
  serviceId: string;
  serviceName?: string;
  referringOrganizationId: string;
  referringOrganizationName?: string;
  receivingOrganizationId?: string;
  receivingOrganizationName?: string;
  status: ReferralStatus;
  priority: ReferralPriority;
  urgency: ReferralUrgency;
  referredDate: Date;
  referralDate?: Date;
  expectedStartDate?: Date;
  appointmentDate?: Date | string;
  actualStartDate?: Date;
  actualServiceDate?: Date;
  completedDate?: Date;
  completionDate?: Date;
  reason: string;
  referralReason?: string;
  notes?: string;
  outcome?: string;
  followUpRequired: boolean;
  requiresFollowUp?: boolean;
  followUpDate?: Date | string;
  consentObtained: boolean;
  consentProvided?: boolean;
  consentDate?: Date | string;
  createdAt: Date;
  updatedAt?: Date;
  createdById: string;
  updatedById?: string;
}

export const DEFAULT_SERVICE_REFERRAL_DTO: ServiceReferralDto = {
  id: '',
  caseId: '',
  caseNumber: '',
  personId: '',
  personName: '',
  serviceId: '',
  serviceName: '',
  referringOrganizationId: '',
  referringOrganizationName: '',
  receivingOrganizationId: '',
  receivingOrganizationName: '',
  status: ReferralStatus.Pending,
  priority: ReferralPriority.Medium,
  urgency: ReferralUrgency.Routine,
  referredDate: new Date(),
  expectedStartDate: undefined,
  actualStartDate: undefined,
  completedDate: undefined,
  reason: '',
  notes: '',
  outcome: '',
  followUpRequired: false,
  followUpDate: undefined,
  consentObtained: false,
  consentDate: undefined,
  createdAt: new Date(),
  updatedAt: new Date(),
  createdById: '',
  updatedById: ''
};

export interface CreateServiceReferralDto {
  caseId: string;
  serviceId: string;
  receivingOrganizationId?: string;
  priority: ReferralPriority;
  urgency: ReferralUrgency;
  appointmentDate?: Date | string;
  referralReason: string;
  notes?: string;
  followUpDate?: Date | string;
  consentProvided: boolean;
  consentDate?: Date | string;
}

export interface UpdateServiceReferralDto {
  status?: ReferralStatus;
  priority?: ReferralPriority;
  urgency?: ReferralUrgency;
  appointmentDate?: Date | string;
  completionDate?: Date | string;
  notes?: string;
  outcome?: string;
  followUpDate?: Date | string;
}

export interface ServiceReferralSearchDto {
  searchTerm?: string;
  caseId?: string;
  personId?: string;
  serviceId?: string;
  status?: ReferralStatus;
  priority?: ReferralPriority;
  urgency?: ReferralUrgency;
  referringOrganizationId?: string;
  receivingOrganizationId?: string;
  referredDateFrom?: Date;
  referredDateTo?: Date;
  followUpRequired?: boolean;
  overdueOnly?: boolean;
  page?: number;
  pageSize?: number;
}

export interface CancelReferralDto {
  reason: string;
}

export interface ReferralStatisticsDto {
  totalReferrals: number;
  pendingCount: number;
  inProgressCount: number;
  completedCount: number;
  cancelledCount: number;
  rejectedCount: number;
  overdueCount: number;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface ApiError {
  message: string;
  errors?: { [key: string]: string[] };
  status?: number;
}

export type Guid = string;

// ============================================================================
// Service Referral Service
// ============================================================================

@Injectable({
  providedIn: 'root'
})
export class ServiceReferralService {
  private readonly apiUrl = `${environment.apiUrl}/service-referrals`;
  private readonly defaultTimeout = 30000;
  private readonly maxRetries = 2;

  // BehaviorSubjects for state management
  private referralsSubject = new BehaviorSubject<ServiceReferralDto[]>([]);
  public referrals$ = this.referralsSubject.asObservable();

  private currentReferralSubject = new BehaviorSubject<ServiceReferralDto | null>(null);
  public currentReferral$ = this.currentReferralSubject.asObservable();

  private statisticsSubject = new BehaviorSubject<ReferralStatisticsDto | null>(null);
  public statistics$ = this.statisticsSubject.asObservable();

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
  // Referral Search & Retrieval
  // =========================================================================

  /**
   * Search service referrals with advanced filtering and pagination
   */
  searchReferrals(request: ServiceReferralSearchDto): Observable<PagedResult<ServiceReferralDto>> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to search service referrals',
        status: 401
      }));
    }

    let params = new HttpParams();

    if (request.searchTerm?.trim()) {
      params = params.set('searchTerm', request.searchTerm.trim());
    }
    if (request.caseId) {
      params = params.set('caseId', request.caseId);
    }
    if (request.personId) {
      params = params.set('personId', request.personId);
    }
    if (request.serviceId) {
      params = params.set('serviceId', request.serviceId);
    }
    if (request.status) {
      params = params.set('status', request.status);
    }
    if (request.priority) {
      params = params.set('priority', request.priority);
    }
    if (request.urgency) {
      params = params.set('urgency', request.urgency);
    }
    if (request.referringOrganizationId) {
      params = params.set('referringOrganizationId', request.referringOrganizationId);
    }
    if (request.receivingOrganizationId) {
      params = params.set('receivingOrganizationId', request.receivingOrganizationId);
    }
    if (request.referredDateFrom) {
      params = params.set('referredDateFrom', this.formatDate(request.referredDateFrom));
    }
    if (request.referredDateTo) {
      params = params.set('referredDateTo', this.formatDate(request.referredDateTo));
    }
    if (request.followUpRequired !== undefined) {
      params = params.set('followUpRequired', request.followUpRequired.toString());
    }
    if (request.overdueOnly !== undefined) {
      params = params.set('overdueOnly', request.overdueOnly.toString());
    }

    const page = request.page || 1;
    const pageSize = request.pageSize || 20;
    params = params.set('page', page.toString());
    params = params.set('pageSize', pageSize.toString());

    return this.http.get<PagedResult<ServiceReferralDto>>(this.apiUrl, {
      ...this.getHttpOptions(),
      params: params
    }).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      map(result => ({
        ...result,
        items: result.items.map(referral => this.normalizeReferral(referral))
      })),
      tap(result => {
        if (result.page === 1) {
          this.referralsSubject.next(result.items);
        }
      }),
      catchError(error => this.handleError(error, 'Error searching service referrals'))
    );
  }

  /**
   * Get referral by ID
   */
  getReferralById(id: string): Observable<ServiceReferralDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view referral details',
        status: 401
      }));
    }

    return this.http.get<ServiceReferralDto>(`${this.apiUrl}/${id}`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      map(referral => this.normalizeReferral(referral)),
      tap(referral => this.currentReferralSubject.next(referral)),
      catchError(error => this.handleError(error, 'Error retrieving referral'))
    );
  }

  /**
   * Get referrals for a specific case
   */
  getReferralsByCase(caseId: string): Observable<ServiceReferralDto[]> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view case referrals',
        status: 401
      }));
    }

    return this.http.get<ServiceReferralDto[]>(`${this.apiUrl}/case/${caseId}`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      map(referrals => referrals.map(referral => this.normalizeReferral(referral))),
      catchError(error => this.handleError(error, 'Error retrieving case referrals'))
    );
  }

  /**
   * Get overdue referrals
   */
  getOverdueReferrals(): Observable<ServiceReferralDto[]> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view overdue referrals',
        status: 401
      }));
    }

    return this.http.get<ServiceReferralDto[]>(`${this.apiUrl}/overdue`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      map(referrals => referrals.map(referral => this.normalizeReferral(referral))),
      catchError(error => this.handleError(error, 'Error retrieving overdue referrals'))
    );
  }

  /**
   * Get pending referrals
   */
  getPendingReferrals(): Observable<ServiceReferralDto[]> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view pending referrals',
        status: 401
      }));
    }

    return this.http.get<ServiceReferralDto[]>(`${this.apiUrl}/pending`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      map(referrals => referrals.map(referral => this.normalizeReferral(referral))),
      catchError(error => this.handleError(error, 'Error retrieving pending referrals'))
    );
  }

  /**
   * Get referral statistics
   */
  getReferralStatistics(): Observable<ReferralStatisticsDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view referral statistics',
        status: 401
      }));
    }

    return this.http.get<ReferralStatisticsDto>(`${this.apiUrl}/statistics`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      tap(stats => this.statisticsSubject.next(stats)),
      catchError(error => this.handleError(error, 'Error retrieving referral statistics'))
    );
  }

  // =========================================================================
  // Referral Management
  // =========================================================================

  /**
   * Create a new service referral
   */
  createReferral(request: CreateServiceReferralDto): Observable<ServiceReferralDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to create a referral',
        status: 401
      }));
    }

    return this.http.post<ServiceReferralDto>(this.apiUrl, request, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      map(referral => this.normalizeReferral(referral)),
      tap(referral => {
        const currentReferrals = this.referralsSubject.value;
        this.referralsSubject.next([...currentReferrals, referral]);
      }),
      catchError(error => this.handleError(error, 'Error creating referral'))
    );
  }

  /**
   * Update an existing referral
   */
  updateReferral(id: string, request: UpdateServiceReferralDto): Observable<ServiceReferralDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to update a referral',
        status: 401
      }));
    }

    return this.http.put<ServiceReferralDto>(`${this.apiUrl}/${id}`, request, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      map(referral => this.normalizeReferral(referral)),
      tap(updatedReferral => {
        const currentReferrals = this.referralsSubject.value;
        const index = currentReferrals.findIndex(r => r.id === id);
        if (index !== -1) {
          currentReferrals[index] = updatedReferral;
          this.referralsSubject.next([...currentReferrals]);
        }
        if (this.currentReferralSubject.value?.id === id) {
          this.currentReferralSubject.next(updatedReferral);
        }
      }),
      catchError(error => this.handleError(error, 'Error updating referral'))
    );
  }

  /**
   * Cancel a referral
   */
  cancelReferral(id: string, request: CancelReferralDto): Observable<void> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to cancel a referral',
        status: 401
      }));
    }

    return this.http.post<void>(`${this.apiUrl}/${id}/cancel`, request, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      tap(() => {
        const currentReferrals = this.referralsSubject.value;
        const index = currentReferrals.findIndex(r => r.id === id);
        if (index !== -1) {
          currentReferrals[index].status = ReferralStatus.Cancelled;
          this.referralsSubject.next([...currentReferrals]);
        }
        if (this.currentReferralSubject.value?.id === id) {
          const current = this.currentReferralSubject.value;
          current.status = ReferralStatus.Cancelled;
          this.currentReferralSubject.next(current);
        }
      }),
      catchError(error => this.handleError(error, 'Error cancelling referral'))
    );
  }

  // =========================================================================
  // Utility Methods
  // =========================================================================

  /**
   * Get referral status label
   */
  getReferralStatusLabel(status: ReferralStatus): string {
    const labels: { [key in ReferralStatus]: string } = {
      [ReferralStatus.Pending]: 'Pending',
      [ReferralStatus.Accepted]: 'Accepted',
      [ReferralStatus.InProgress]: 'In Progress',
      [ReferralStatus.Completed]: 'Completed',
      [ReferralStatus.Cancelled]: 'Cancelled',
      [ReferralStatus.Rejected]: 'Rejected',
      [ReferralStatus.OnWaitingList]: 'On Waiting List'
    };
    return labels[status] || status;
  }

  /**
   * Get referral status color class
   */
  getReferralStatusColorClass(status: ReferralStatus): string {
    const colors: { [key in ReferralStatus]: string } = {
      [ReferralStatus.Pending]: 'bg-yellow-100 text-yellow-800 dark:bg-yellow-900/20 dark:text-yellow-400',
      [ReferralStatus.Accepted]: 'bg-sky-100 text-sky-800 dark:bg-sky-900/20 dark:text-sky-400',
      [ReferralStatus.InProgress]: 'bg-blue-100 text-blue-800 dark:bg-blue-900/20 dark:text-blue-400',
      [ReferralStatus.Completed]: 'bg-green-100 text-green-800 dark:bg-green-900/20 dark:text-green-400',
      [ReferralStatus.Cancelled]: 'bg-gray-100 text-gray-800 dark:bg-gray-900/20 dark:text-gray-400',
      [ReferralStatus.Rejected]: 'bg-red-100 text-red-800 dark:bg-red-900/20 dark:text-red-400',
      [ReferralStatus.OnWaitingList]: 'bg-orange-100 text-orange-800 dark:bg-orange-900/20 dark:text-orange-400'
    };
    return colors[status] || '';
  }

  /**
   * Get all referral statuses for dropdowns
   */
  getReferralStatuses(): { value: ReferralStatus; label: string }[] {
    return Object.values(ReferralStatus).map(status => ({
      value: status,
      label: this.getReferralStatusLabel(status)
    }));
  }

  /**
   * Get referral priority label
   */
  getReferralPriorityLabel(priority: ReferralPriority): string {
    const labels: { [key in ReferralPriority]: string } = {
      [ReferralPriority.Low]: 'Low Priority',
      [ReferralPriority.Medium]: 'Medium Priority',
      [ReferralPriority.High]: 'High Priority',
      [ReferralPriority.Urgent]: 'Urgent'
    };
    return labels[priority] || priority;
  }

  /**
   * Get referral priority color class
   */
  getReferralPriorityColorClass(priority: ReferralPriority): string {
    const colors: { [key in ReferralPriority]: string } = {
      [ReferralPriority.Low]: 'bg-gray-100 text-gray-800 dark:bg-gray-900/20 dark:text-gray-400',
      [ReferralPriority.Medium]: 'bg-blue-100 text-blue-800 dark:bg-blue-900/20 dark:text-blue-400',
      [ReferralPriority.High]: 'bg-orange-100 text-orange-800 dark:bg-orange-900/20 dark:text-orange-400',
      [ReferralPriority.Urgent]: 'bg-red-100 text-red-800 dark:bg-red-900/20 dark:text-red-400'
    };
    return colors[priority] || '';
  }

  /**
   * Get all priorities for dropdowns
   */
  getReferralPriorities(): { value: ReferralPriority; label: string }[] {
    return Object.values(ReferralPriority).map(priority => ({
      value: priority,
      label: this.getReferralPriorityLabel(priority)
    }));
  }

  /**
   * Get referral urgency label
   */
  getReferralUrgencyLabel(urgency: ReferralUrgency): string {
    const labels: { [key in ReferralUrgency]: string } = {
      [ReferralUrgency.Routine]: 'Routine',
      [ReferralUrgency.Urgent]: 'Urgent',
      [ReferralUrgency.Emergency]: 'Emergency'
    };
    return labels[urgency] || urgency;
  }

  /**
   * Get all urgency levels for dropdowns
   */
  getReferralUrgencies(): { value: ReferralUrgency; label: string }[] {
    return Object.values(ReferralUrgency).map(urgency => ({
      value: urgency,
      label: this.getReferralUrgencyLabel(urgency)
    }));
  }

  /**
   * Format date for API
   */
  private formatDate(date: Date): string {
    return date.toISOString().split('T')[0];
  }

  /**
   * Clear current referral
   */
  clearCurrentReferral(): void {
    this.currentReferralSubject.next(null);
  }

  /**
   * Clear all referrals cache
   */
  clearReferralsCache(): void {
    this.referralsSubject.next([]);
  }

  /**
   * Clear statistics cache
   */
  clearStatisticsCache(): void {
    this.statisticsSubject.next(null);
  }

  private normalizeReferral(referral: ServiceReferralDto): ServiceReferralDto {
    const raw = referral as any;
    return {
      ...referral,
      referredDate: referral.referredDate || raw.referralDate,
      expectedStartDate: referral.expectedStartDate || referral.appointmentDate || raw.expectedServiceDate,
      actualStartDate: referral.actualStartDate || referral.actualServiceDate,
      completedDate: referral.completedDate || referral.completionDate,
      reason: referral.reason || referral.referralReason || '',
      followUpRequired: referral.followUpRequired ?? referral.requiresFollowUp ?? false,
      consentObtained: referral.consentObtained ?? referral.consentProvided ?? false,
      receivingOrganizationName: referral.receivingOrganizationName || raw.receivingOrganization?.name || raw.organizationName,
      referringOrganizationName: referral.referringOrganizationName || raw.referringOrganization?.name
    };
  }

  // =========================================================================
  // Error Handling
  // =========================================================================

  private handleError(error: HttpErrorResponse, context: string): Observable<never> {
    let errorMessage = 'An unexpected error occurred';
    let apiError: ApiError = {
      message: errorMessage,
      status: error.status
    };

    if (error.error instanceof ErrorEvent) {
      // Client-side error
      errorMessage = `${context}: ${error.error.message}`;
      apiError.message = errorMessage;
    } else {
      // Server-side error
      if (error.error && typeof error.error === 'object') {
        if (error.error.message) {
          errorMessage = error.error.message;
        }
        if (error.error.errors) {
          apiError.errors = error.error.errors;
        }
      } else if (error.error && typeof error.error === 'string') {
        errorMessage = error.error;
      } else {
        errorMessage = `${context}: ${error.status} - ${error.statusText || 'Unknown error'}`;
      }
      apiError.message = errorMessage;
    }

    console.error(`Service Referral Service Error [${error.status}]:`, errorMessage, error);
    return throwError(() => apiError);
  }
}
