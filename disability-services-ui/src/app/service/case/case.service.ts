import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { map, catchError, retry, timeout, tap, switchMap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service';

// ============================================================================
// DTOs and Interfaces
// ============================================================================

export enum CaseStatus {
  Open = 'Open',
  InProgress = 'InProgress',
  OnHold = 'OnHold',
  Closed = 'Closed',
  Transferred = 'Transferred'
}

export enum Priority {
  Low = 'Low',
  Medium = 'Medium',
  High = 'High',
  Urgent = 'Urgent'
}

export enum ReferralStatus {
  Pending = 'Pending',
  Approved = 'Approved',
  InProgress = 'InProgress',
  Completed = 'Completed',
  Cancelled = 'Cancelled'
}

export interface CaseDto {
  id: string;
  caseNumber: string;
  personId: string;
  personFullName: string;
  title: string;
  description?: string;
  caseSummary?: string;
  status: CaseStatus;
  priority: Priority;
  openedDate: string;
  closedDate?: Date | null;
  estimatedCompletionDate?: string | null;
  primaryWorkerId: string;
  primaryWorkerName?: string;
  secondaryWorkerId?: string | null;
  secondaryWorkerName?: string;
  organizationId: string;
  goals?: string;
  notes?: string;
  serviceReferralsCount: number;
  activeCasesNotesCount: number;
  documentsCount: number;
  assessmentsCount: number;
  createdAt: Date;
  updatedAt: Date;
  createdById: string;
  updatedById: string;
}

export const DEFAULT_CASE_DTO: CaseDto = {
  id: '',
  caseNumber: '',
  personId: '',
  personFullName: '',
  title: '',
  description: '',
  caseSummary: '',
  status: CaseStatus.Open,
  priority: Priority.Medium,
  openedDate: new Date().toDateString(),
  closedDate: null,
  estimatedCompletionDate: null,
  primaryWorkerId: '',
  primaryWorkerName: '',
  secondaryWorkerId: null,
  secondaryWorkerName: '',
  organizationId: '',
  goals: '',
  notes: '',
  serviceReferralsCount: 0,
  activeCasesNotesCount: 0,
  documentsCount: 0,
  assessmentsCount: 0,
  createdAt: new Date(),
  updatedAt: new Date(),
  createdById: '',
  updatedById: ''
};

export interface CaseSummaryDto {
  id: string;
  caseNumber: string;
  title: string;
  personFullName: string;
  status: CaseStatus;
  priority: Priority;
  openedDate: Date;
  primaryWorkerName: string;
}

export interface CaseDetailDto extends CaseDto {
  person?: {
    id: string;
    fullName: string;
    idNumber?: string;
    dateOfBirth?: Date;
    phone?: string;
    email?: string;
    province?: string;
  };
  primaryWorker?: {
    id: string;
    firstName: string;
    lastName: string;
    email: string;
  };
  secondaryWorker?: {
    id: string;
    firstName: string;
    lastName: string;
    email: string;
  };
  serviceReferrals?: ServiceReferralSummaryDto[];
  caseNotes?: CaseNoteSummaryDto[];
  documents?: CaseDocumentSummaryDto[];
  assessments?: AssessmentSummaryDto[];
  activities?: CaseActivityDto[];
}

export interface ServiceReferralSummaryDto {
  id: string;
  serviceId: string;
  serviceName: string;
  status: ReferralStatus;
  referredDate: Date;
  completedDate?: Date | null;
}

export interface CaseNoteSummaryDto {
  id: string;
  title: string;
  createdAt: Date;
  authorName: string;
  isApproved: boolean;
}

export interface CaseDocumentSummaryDto {
  id: string;
  documentName: string;
  documentType: string;
  uploadedDate: Date;
  isApproved: boolean;
}

export interface AssessmentSummaryDto {
  id: string;
  title: string;
  assessmentType: string;
  scheduledDate: Date;
  completedDate?: Date | null;
}

export interface CaseActivityDto {
  id: string;
  activityType: string;
  title?: string;
  description: string;
  activityDate: Date;
  performedByName?: string;
  activityBy?: string;
  status?: string;
  outcome?: string;
}

export interface CreateCaseRequest {
  personId: string;
  title: string;
  description?: string;
  caseSummary?: string;
  status?: CaseStatus;
  priority?: Priority;
  estimatedCompletionDate?: Date;
  primaryWorkerId: string;
  goals?: string[];
  notes?: string;
}

export interface UpdateCaseRequest {
  title?: string;
  description?: string;
  caseSummary?: string;
  status?: CaseStatus;
  priority?: Priority;
  estimatedCompletionDate?: string;
  primaryWorkerId?: string;
  secondaryWorkerId?: string;
  goals?: string[];
  notes?: string;
}

export interface CaseSearchRequest {
  searchTerm?: string;
  personId?: string;
  status?: CaseStatus;
  priority?: Priority;
  workerId?: string;
  organizationId?: string;
  openedDateFrom?: Date;
  openedDateTo?: Date;
  page?: number;
  pageSize?: number;
}

export interface CloseCaseRequest {
  reason: string;
  outcome?: string;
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

// Chart Data Integration
export interface ChartDataPoint {
  personId: string;
  personName: string;
  disabilityType?: string;
  caseCount?: number;
  priority?: Priority;
  status?: CaseStatus;
}

export interface ChartAnalysisResult {
  type: 'disability-distribution' | 'case-status' | 'priority-analysis' | 'worker-assignment';
  label: string;
  dataPoints: ChartDataPoint[];
  recommendations: string[];
}

export interface DashboardStatsDto {
  totalClients: number;
  totalCases: number;
  activeCases: number;
  overdueCases: number;
}

export type Guid = string;
// ============================================================================
// Case Service
// ============================================================================

@Injectable({
  providedIn: 'root'
})
export class CaseService {
  private readonly apiUrl = `${environment.apiUrl}/cases`;
  private readonly defaultTimeout = 30000;
  private readonly maxRetries = 2;

  // BehaviorSubjects for state management
  private casesSubject = new BehaviorSubject<CaseDto[]>([]);
  public cases$ = this.casesSubject.asObservable();

  private currentCaseSubject = new BehaviorSubject<CaseDto | null>(null);
  public currentCase$ = this.currentCaseSubject.asObservable();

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
  // Case Search & Retrieval
  // =========================================================================

  /**
   * Search cases with advanced filtering and pagination
   */
  searchCases(request: CaseSearchRequest): Observable<PagedResult<CaseDto>> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to search cases',
        status: 401
      }));
    }

    let params = new HttpParams();

    if (request.searchTerm?.trim()) {
      params = params.set('searchTerm', request.searchTerm.trim());
    }
    if (request.personId) {
      params = params.set('personId', request.personId);
    }
    if (request.status) {
      params = params.set('status', request.status);
    }
    if (request.priority) {
      params = params.set('priority', request.priority);
    }
    if (request.workerId) {
      params = params.set('workerId', request.workerId);
    }
    if (request.organizationId) {
      params = params.set('organizationId', request.organizationId);
    }
    if (request.openedDateFrom) {
      params = params.set('openedDateFrom', this.formatDate(request.openedDateFrom));
    }
    if (request.openedDateTo) {
      params = params.set('openedDateTo', this.formatDate(request.openedDateTo));
    }

    const page = request.page || 1;
    const pageSize = request.pageSize || 20;
    params = params.set('page', page.toString());
    params = params.set('pageSize', pageSize.toString());

    return this.http.get<PagedResult<CaseDto>>(this.apiUrl, {
      ...this.getHttpOptions(),
      params: params
    }).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      tap(result => {
        if (result.page === 1) {
          this.casesSubject.next(result.items);
        }
      }),
      catchError(error => this.handleError(error, 'Error searching cases'))
    );
  }

  /**
   * Get cases for current user
   */
  getMyCases(request?: CaseSearchRequest): Observable<PagedResult<CaseDto>> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in',
        status: 401
      }));
    }

    const searchRequest: CaseSearchRequest = {
      ...request,
      page: request?.page || 1,
      pageSize: request?.pageSize || 20
    };

    return this.searchCases(searchRequest);
  }

  /**
   * Get cases for a specific person
   */
  getCasesByPersonId(personId: string, page: number = 1, pageSize: number = 20): Observable<PagedResult<CaseDto>> {
    if (!personId?.trim()) {
      return throwError(() => ({
        message: 'Person ID is required',
        status: 400
      }));
    }

    return this.searchCases({
      personId,
      page,
      pageSize
    });
  }

  /**
   * Get cases by organization
   */
  getCasesByOrganizationId(organizationId: string, page: number = 1, pageSize: number = 20): Observable<PagedResult<CaseDto>> {
    if (!organizationId?.trim()) {
      return throwError(() => ({
        message: 'Organization ID is required',
        status: 400
      }));
    }

    return this.searchCases({
      organizationId,
      page,
      pageSize
    });
  }

  /**
   * Get cases assigned to a specific worker
   */
  getCasesByWorkerId(workerId: string, page: number = 1, pageSize: number = 20): Observable<PagedResult<CaseDto>> {
    if (!workerId?.trim()) {
      return throwError(() => ({
        message: 'Worker ID is required',
        status: 400
      }));
    }

    return this.searchCases({
      workerId,
      page,
      pageSize
    });
  }

  /**
   * Get dashboard statistics scoped by the current user's role
   */
  getDashboardStats(): Observable<DashboardStatsDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in',
        status: 401
      }));
    }

    return this.http.get<DashboardStatsDto>(
      `${this.apiUrl}/dashboard-stats`,
      this.getHttpOptions()
    ).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      catchError(error => this.handleError(error, 'Error fetching dashboard stats'))
    );
  }

  /**
   * Get overdue cases
   */
  getOverdueCases(daysSinceUpdate: number = 7): Observable<CaseDto[]> {
    const params = new HttpParams().set('daysSinceUpdate', daysSinceUpdate.toString());

    return this.http.get<CaseDto[]>(`${this.apiUrl}/overdue`, {
      ...this.getHttpOptions(),
      params
    }).pipe(
      timeout(this.defaultTimeout),
      catchError(error => this.handleError(error, 'Error fetching overdue cases'))
    );
  }

  /**
   * Get a specific case by ID with full details
   */
  getCaseById(id: string): Observable<CaseDetailDto> {
    if (!id?.trim()) {
      return throwError(() => ({
        message: 'Case ID is required',
        status: 400
      }));
    }

    return this.http.get<CaseDetailDto>(`${this.apiUrl}/${id}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        tap(caseDetail => {
          this.currentCaseSubject.next(caseDetail);
        }),
        catchError(error => this.handleError(error, `Error fetching case ${id}`))
      );
  }

  /**
   * Get case summary (lightweight version)
   */
  getCaseSummary(id: string): Observable<CaseSummaryDto> {
    if (!id?.trim()) {
      return throwError(() => ({
        message: 'Case ID is required',
        status: 400
      }));
    }

    return this.http.get<CaseSummaryDto>(`${this.apiUrl}/${id}/summary`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(error => this.handleError(error, `Error fetching case summary ${id}`))
      );
  }

  // =========================================================================
  // Case Creation & Management
  // =========================================================================

  /**
   * Create a new case
   */
  createCase(request: CreateCaseRequest): Observable<CaseDto> {
    const validationError = this.validateCreateRequest(request);
    if (validationError) {
      return throwError(() => ({
        message: validationError,
        status: 400
      }));
    }

    const cleanedRequest = this.cleanCreateRequest(request);

    return this.http.post<CaseDto>(this.apiUrl, cleanedRequest, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        tap(newCase => {
          // Update local state
          const currentCases = this.casesSubject.value;
          this.casesSubject.next([newCase, ...currentCases]);
        }),
        catchError(error => this.handleError(error, 'Error creating case'))
      );
  }

  /**
   * Update an existing case
   */
  updateCase(id: string, request: UpdateCaseRequest): Observable<CaseDto> {
    if (!id?.trim()) {
      return throwError(() => ({
        message: 'Case ID is required',
        status: 400
      }));
    }

    const validationError = this.validateUpdateRequest(request);
    if (validationError) {
      return throwError(() => ({
        message: validationError,
        status: 400
      }));
    }

    const cleanedRequest = this.cleanUpdateRequest(request);

    return this.http.put<CaseDto>(`${this.apiUrl}/${id}`, cleanedRequest, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        tap(updatedCase => {
          // Update local state
          const currentCases = this.casesSubject.value;
          const index = currentCases.findIndex(c => c.id === id);
          if (index !== -1) {
            currentCases[index] = updatedCase;
            this.casesSubject.next([...currentCases]);
          }
          if (this.currentCaseSubject.value?.id === id) {
            this.currentCaseSubject.next(updatedCase);
          }
        }),
        catchError(error => this.handleError(error, `Error updating case ${id}`))
      );
  }

  /**
   * Assign a case to a worker
   */
  // Assign a case (map to PUT /cases/{id} with UpdateCaseRequest)
assignCase(caseId: string, primaryWorkerId: string, secondaryWorkerId?: string) {
  if (!caseId?.trim() || !primaryWorkerId?.trim()) {
    return throwError(() => ({ message: 'Case ID and Primary Staff Member ID are required', status: 400 }));
  }
  const req: UpdateCaseRequest = {
    primaryWorkerId,
    secondaryWorkerId: secondaryWorkerId || undefined
  };
  return this.updateCase(caseId, req);
}

// Update status (map to PUT /cases/{id})
updateCaseStatus(caseId: string, status: CaseStatus) {
  if (!caseId?.trim()) {
    return throwError(() => ({ message: 'Case ID is required', status: 400 }));
  }
  const req: UpdateCaseRequest = { status };
  return this.updateCase(caseId, req);
}

// Update priority (map to PUT /cases/{id})
updateCasePriority(caseId: string, priority: Priority) {
  if (!caseId?.trim()) {
    return throwError(() => ({ message: 'Case ID is required', status: 400 }));
  }
  const req: UpdateCaseRequest = { priority };
  return this.updateCase(caseId, req);
}

// Close case (API returns { message }, not CaseDto) -> post then refresh
closeCase(caseId: string, request: CloseCaseRequest) {
  if (!caseId?.trim()) {
    return throwError(() => ({ message: 'Case ID is required', status: 400 }));
  }
  if (!request.reason?.trim()) {
    return throwError(() => ({ message: 'Closure reason is required', status: 400 }));
  }

  return this.http.post<{ message: string }>(`${this.apiUrl}/${caseId}/close`, request, this.getHttpOptions())
    .pipe(
      timeout(this.defaultTimeout),
      // refresh to reflect closed status; CaseDetailDto extends CaseDto so this is safe to surface
      switchMap(() => this.getCaseById(caseId)),
      tap(closedCase => {
        // sync BehaviorSubjects
        const arr = this.casesSubject.value.slice();
        const idx = arr.findIndex(c => c.id === caseId);
        if (idx !== -1) {
          arr[idx] = closedCase; // CaseDetailDto is a superset of CaseDto
          this.casesSubject.next(arr);
        }
        this.currentCaseSubject.next(closedCase);
      }),
      catchError(error => this.handleError(error, `Error closing case ${caseId}`))
    );
}

reopenCase(caseId: string, reason: string) {
  if (!caseId?.trim()) {
    return throwError(() => ({ message: 'Case ID is required', status: 400 }));
  }
  if (!reason?.trim()) {
    return throwError(() => ({ message: 'Reopen reason is required', status: 400 }));
  }
  return this.http.post<{ message: string }>(`${this.apiUrl}/${caseId}/reopen`, { reason }, this.getHttpOptions())
    .pipe(
      timeout(this.defaultTimeout),
      switchMap(() => this.getCaseById(caseId)),
      tap(reopenedCase => {
        const arr = this.casesSubject.value.slice();
        const idx = arr.findIndex(c => c.id === caseId);
        if (idx !== -1) {
          arr[idx] = reopenedCase;
          this.casesSubject.next(arr);
        }
        this.currentCaseSubject.next(reopenedCase);
      }),
      catchError(error => this.handleError(error, `Error reopening case ${caseId}`))
    );
}
// Delete is not supported by current API.
deleteCase(id: string) {
  return throwError(() => ({ message: 'Delete is not supported by the API.', status: 405 }));
}


  // =========================================================================
  // CHART DATA INTEGRATION
  // =========================================================================

  /**
   * Generate case creation URL with chart data
   * Used to create a case from a chart data point with pre-populated suggestions
   */
  generateChartDataUrl(
    personId: string,
    suggestedPriority?: Priority,
    suggestedStatus?: CaseStatus,
    chartType: 'disability-distribution' | 'case-status' | 'priority-analysis' | 'worker-assignment' = 'disability-distribution'
  ): string {
    const chartData = {
      type: chartType,
      label: this.getChartTypeLabel(chartType),
      personId,
      suggestedPriority: suggestedPriority || Priority.Medium,
      suggestedStatus: suggestedStatus || CaseStatus.Open
    };

    const encodedData = encodeURIComponent(JSON.stringify(chartData));
    return `/cases/new?chartData=${encodedData}`;
  }

  /**
   * Create a case directly from chart analysis data
   * This method processes chart data and creates a case with suggested values
   * @param chartDataPoint - Data point from chart analysis
   * @param caseTitle - Title for the new case
   * @param chartType - Type of chart the data came from
   * @param primaryWorkerId - Optional worker ID, uses default if not provided
   * @returns Observable<CaseDto> - Created case
   */
  createCaseFromChartData(
    chartDataPoint: ChartDataPoint,
    caseTitle: string,
    chartType: 'disability-distribution' | 'case-status' | 'priority-analysis' | 'worker-assignment',
    primaryWorkerId?: string
  ): Observable<CaseDto> {
    if (!chartDataPoint.personId?.trim()) {
      return throwError(() => ({
        message: 'Person ID is required from chart data',
        status: 400
      }));
    }

    if (!caseTitle?.trim()) {
      return throwError(() => ({
        message: 'Case title is required',
        status: 400
      }));
    }

    // Use provided worker ID or default
    const workerId = primaryWorkerId || 'default-worker';
    
    if (!workerId?.trim()) {
      return throwError(() => ({
        message: 'Primary worker ID is required to create a case',
        status: 400
      }));
    }

    // Build the case request from chart data with required primaryWorkerId
    const request: CreateCaseRequest = {
      personId: chartDataPoint.personId,
      title: caseTitle,
      priority: chartDataPoint.priority || Priority.Medium,
      status: chartDataPoint.status || CaseStatus.Open,
      primaryWorkerId: workerId,
      notes: `Created from ${this.getChartTypeLabel(chartType)} analysis.\nDisability Type: ${chartDataPoint.disabilityType || 'N/A'}`
    };

    return this.createCase(request);
  }

  /**
   * Get bulk case creation data from chart analysis
   * Useful for analyzing multiple chart points and suggesting bulk case creation
   */
  getBulkCaseCreationSuggestions(analysisResult: ChartAnalysisResult): Observable<ChartAnalysisResult> {
    // Process recommendations and return analysis
    return new Observable(observer => {
      try {
        observer.next(analysisResult);
        observer.complete();
      } catch (error) {
        observer.error(error);
      }
    });
  }

  /**
   * Get priority recommendation based on chart analysis
   */
  getPriorityRecommendation(disabilityType?: string, caseCount?: number): Priority {
    if (caseCount && caseCount > 5) {
      return Priority.Urgent;
    }

    if (disabilityType?.toLowerCase().includes('mental') || 
        disabilityType?.toLowerCase().includes('cognitive')) {
      return Priority.High;
    }

    return Priority.Medium;
  }

  /**
   * Get status recommendation based on chart analysis
   */
  getStatusRecommendation(caseCount?: number): CaseStatus {
    return CaseStatus.Open;
  }

  private getChartTypeLabel(chartType: string): string {
    const labels: { [key: string]: string } = {
      'disability-distribution': 'Disability Distribution Chart',
      'case-status': 'Case Status Analysis',
      'priority-analysis': 'Priority Analysis',
      'worker-assignment': 'Worker Assignment Analysis'
    };
    return labels[chartType] || 'Chart Analysis';
  }

  // =========================================================================
  // Validation Methods
  // =========================================================================

  private validateCreateRequest(request: CreateCaseRequest): string | null {
    if (!request.personId?.trim()) {
      return 'Person ID is required';
    }
    if (!request.title?.trim()) {
      return 'Case title is required';
    }
    if (request.title.trim().length < 3) {
      return 'Case title must be at least 3 characters';
    }
    if (request.title.trim().length > 200) {
      return 'Case title cannot exceed 200 characters';
    }
    if (!request.primaryWorkerId?.trim()) {
      return 'Primary worker assignment is required';
    }
    if (request.description && request.description.length > 1000) {
      return 'Description cannot exceed 1000 characters';
    }
    if (request.caseSummary && request.caseSummary.length > 500) {
      return 'Case summary cannot exceed 500 characters';
    }
    return null;
  }

  private validateUpdateRequest(request: UpdateCaseRequest): string | null {
    if (request.title !== undefined && request.title !== null) {
      if (!request.title.trim()) {
        return 'Case title cannot be empty';
      }
      if (request.title.trim().length < 3) {
        return 'Case title must be at least 3 characters';
      }
      if (request.title.trim().length > 200) {
        return 'Case title cannot exceed 200 characters';
      }
    }

    if (request.description !== undefined && request.description !== null) {
      if (request.description.length > 1000) {
        return 'Description cannot exceed 1000 characters';
      }
    }

    if (request.caseSummary !== undefined && request.caseSummary !== null) {
      if (request.caseSummary.length > 500) {
        return 'Case summary cannot exceed 500 characters';
      }
    }

    return null;
  }

  private cleanCreateRequest(request: CreateCaseRequest): CreateCaseRequest {
    return {
      ...request,
      title: request.title.trim(),
      description: request.description?.trim() || undefined,
      caseSummary: request.caseSummary?.trim() || undefined,
      notes: request.notes?.trim() || undefined,
      goals: request.goals?.map(g => g.trim()).filter(g => g) || undefined
    };
  }

  private cleanUpdateRequest(request: UpdateCaseRequest): UpdateCaseRequest {
    return {
      ...request,
      title: request.title?.trim() || undefined,
      description: request.description?.trim() || undefined,
      caseSummary: request.caseSummary?.trim() || undefined,
      notes: request.notes?.trim() || undefined,
      goals: request.goals?.map(g => g.trim()).filter(g => g) || undefined
    };
  }

  // =========================================================================
  // Helper Methods
  // =========================================================================

  /**
   * Format date for API
   */
  private formatDate(date: Date | string): string {
    const d = new Date(date);
    return d.toISOString().split('T')[0];
  }

  /**
   * Get enum options for dropdowns
   */
  getCaseStatuses(): { value: CaseStatus; label: string }[] {
    return Object.values(CaseStatus).map(status => ({
      value: status,
      label: this.formatEnumValue(status)
    }));
  }

  getPriorities(): { value: Priority; label: string }[] {
    return Object.values(Priority).map(priority => ({
      value: priority,
      label: priority
    }));
  }

  getReferralStatuses(): { value: ReferralStatus; label: string }[] {
    return Object.values(ReferralStatus).map(status => ({
      value: status,
      label: this.formatEnumValue(status)
    }));
  }

  /**
   * Format enum value to readable string
   */
  formatEnumValue(value: string): string {
    return value
      .replace(/([A-Z])/g, ' $1')
      .replace(/^./, str => str.toUpperCase())
      .trim();
  }

  /**
   * Get case status color for UI
   */
  getCaseStatusColor(status: CaseStatus): string {
    const colors: { [key in CaseStatus]: string } = {
      [CaseStatus.Open]: 'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200',
      [CaseStatus.InProgress]: 'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200',
      [CaseStatus.OnHold]: 'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200',
      [CaseStatus.Closed]: 'bg-gray-100 text-gray-800 dark:bg-gray-900 dark:text-gray-200',
      [CaseStatus.Transferred]: 'bg-purple-100 text-purple-800 dark:bg-purple-900 dark:text-purple-200'
    };
    return colors[status] || colors[CaseStatus.Open];
  }

  /**
   * Get priority color for UI
   */
  getPriorityColor(priority: Priority): string {
    const colors: { [key in Priority]: string } = {
      [Priority.Low]: 'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200',
      [Priority.Medium]: 'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200',
      [Priority.High]: 'bg-orange-100 text-orange-800 dark:bg-orange-900 dark:text-orange-200',
      [Priority.Urgent]: 'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200'
    };
    return colors[priority] || colors[Priority.Medium];
  }

  /**
   * Get referral status color for UI
   */
  getReferralStatusColor(status: ReferralStatus): string {
    const colors: { [key in ReferralStatus]: string } = {
      [ReferralStatus.Pending]: 'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200',
      [ReferralStatus.Approved]: 'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200',
      [ReferralStatus.InProgress]: 'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200',
      [ReferralStatus.Completed]: 'bg-gray-100 text-gray-800 dark:bg-gray-900 dark:text-gray-200',
      [ReferralStatus.Cancelled]: 'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200'
    };
    return colors[status] || colors[ReferralStatus.Pending];
  }

  /**
   * Check if case can be closed
   */
  canCloseCase(caseStatus: CaseStatus): boolean {
    return caseStatus !== CaseStatus.Closed;
  }

  /**
   * Check if case can be reopened
   */
  canReopenCase(caseStatus: CaseStatus): boolean {
    return caseStatus === CaseStatus.Closed;
  }

  /**
   * Check if case can be assigned
   */
  canAssignCase(caseStatus: CaseStatus): boolean {
    return [CaseStatus.Open, CaseStatus.OnHold, CaseStatus.Transferred].includes(caseStatus);
  }

  /**
   * Calculate days since case opened
   */
  getDaysSinceOpened(openedDate: Date | string): number {
    const opened = new Date(openedDate);
    const today = new Date();
    const diff = today.getTime() - opened.getTime();
    return Math.floor(diff / (1000 * 3600 * 24));
  }

  /**
   * Check if case is overdue (no updates in specified days)
   */
  isOverdue(updatedDate: Date | string, daysSinceUpdate: number = 7): boolean {
    const updated = new Date(updatedDate);
    const today = new Date();
    const diff = today.getTime() - updated.getTime();
    const daysDiff = Math.floor(diff / (1000 * 3600 * 24));
    return daysDiff > daysSinceUpdate;
  }

  // =========================================================================
  // Error Handling
  // =========================================================================

  private handleError(error: HttpErrorResponse, context: string): Observable<never> {
    console.error(`${context}:`, error);

    let errorMessage = 'An unexpected error occurred';
    let apiError: ApiError = {
      message: errorMessage,
      status: error.status
    };

    if (error.error instanceof ErrorEvent) {
      errorMessage = `Network error: ${error.error.message}`;
      apiError.message = errorMessage;
    } else {
      switch (error.status) {
        case 0:
          errorMessage = 'Unable to connect to the server. Please check your internet connection.';
          break;
        case 400:
          if (error.error?.errors) {
            apiError.errors = error.error.errors;
            const errorMessages = Object.keys(error.error.errors)
              .map(key => error.error.errors[key].join(', '))
              .join('; ');
            errorMessage = `Validation error: ${errorMessages}`;
          } else {
            errorMessage = error.error?.message || 'Invalid request data provided';
          }
          break;
        case 401:
          errorMessage = 'Authentication required. Please log in again.';
          this.authService.logout();
          break;
        case 403:
          errorMessage = 'You do not have permission to perform this action.';
          break;
        case 404:
          errorMessage = 'The requested case was not found.';
          break;
        case 409:
          errorMessage = error.error?.message || 'A case with this information already exists.';
          break;
        case 422:
          errorMessage = error.error?.message || 'The provided data could not be processed.';
          break;
        case 500:
          errorMessage = 'An internal server error occurred. Please try again later.';
          break;
        default:
          errorMessage = error.error?.message || `Server error (${error.status}): ${error.statusText}`;
      }

      apiError.message = errorMessage;
    }

    return throwError(() => apiError);
  }
}
