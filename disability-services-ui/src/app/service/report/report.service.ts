import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, timeout } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service';

// ============================================================================
// DTOs
// ============================================================================

export interface DashboardSummaryDto {
  totalPersons: number;
  totalVisits: number;
  activeCases: number;
  closedCases: number;
  totalServices: number;
  activeReferrals: number;
  openExternalTransfers: number;
  completedExternalTransfers: number;
  openInternalReferrals: number;
  completedInternalReferrals: number;
  collaborativeCases: number;
  achievementsRecorded: number;
  completedAssessments: number;
  overdueActivities: number;
  pendingApprovals: number;
  sharedClients: number;
  casesByMonth: MonthlyStatDto[];
  clientsByGender: CategoryStatDto[];
  clientsByDisabilityType: CategoryStatDto[];
  clientsByUser: ClientUserAllocationDto[];
  casesByDisabilityType: CategoryStatDto[];
  servicesByType: CategoryStatDto[];
  referralsByStatus: CategoryStatDto[];
  userWorkloads: UserWorkloadDto[];
  organizationStats: OrganizationStatDto[];
}

export interface MonthlyStatDto {
  year: number;
  month: number;
  monthName: string;
  count: number;
  value?: number;
}

export interface CategoryStatDto {
  category: string;
  count: number;
  percentage: number;
  value?: number;
}

export interface ClientUserAllocationDto {
  userId: string;
  userName: string;
  clientCount: number;
  percentage: number;
}

export interface UserWorkloadDto {
  userId: string;
  userName: string;
  role: string;
  activeCases: number;
  pendingTasks: number;
  completedThisMonth: number;
  participantCases: number;
  visitsRecorded: number;
  actionsRecorded: number;
  achievementsRecorded: number;
  internalReferralsSent: number;
  internalReferralsReceived: number;
  internalReferralsCompleted: number;
  workloadScore: number;
}

export interface OrganizationStatDto {
  organizationId: string;
  organizationName: string;
  organizationType: string;
  servicesOffered: number;
  activeReferrals: number;
  completedReferrals: number;
  completionRate: number;
  averageWaitTime: number;
}

export interface CaseReportDto {
  caseId: string;
  caseNumber: string;
  personName: string;
  primaryDisability: string;
  status: string;
  assignedSocialWorker: string;
  createdDate: string;
  closedDate?: string;
  daysOpen: number;
  totalReferrals: number;
  completedReferrals: number;
  externalTransfers: number;
  completedExternalTransfers: number;
  totalAssessments: number;
  totalVisits: number;
  totalCaseActions: number;
  achievementsRecorded: number;
  participantCount: number;
  participants: string;
  internalReferrals: number;
  completedInternalReferrals: number;
  openInternalReferrals: number;
  lastActivity: string;
  lastActivityDate?: string;
}

export interface ServiceReportDto {
  serviceId: string;
  serviceName: string;
  serviceTypeId?: string;
  serviceTypeName?: string;
  organizationName: string;
  totalReferrals: number;
  completedReferrals: number;
  pendingReferrals: number;
  cancelledReferrals: number;
  completionRate: number;
  averageProcessingDays: number;
  currentWaitingList: number;
  averageCost?: number;
}

export interface VisitReportDto {
  visitId: string;
  personName: string;
  caseNumber: string;
  assistedByName: string;
  serviceTypeName?: string;
  visitDate: string;
  status: string;
  location?: string;
  nextAction: string;
  followUpDate?: string;
  completedDate?: string;
  hasAssessmentNotes: boolean;
  hasResults: boolean;
}

export interface VisitStatsDto {
  totalVisits: number;
  completedVisits: number;
  scheduledVisits: number;
  cancelledVisits: number;
  followUpsRequired: number;
  referralsGenerated: number;
  visitsByServiceType: CategoryStatDto[];
  visitsByNextAction: CategoryStatDto[];
  visitsByStatus: CategoryStatDto[];
  visitsByMonth: MonthlyStatDto[];
}

export interface PerformanceMetricsDto {
  period: string;
  fromDate: string;
  toDate: string;
  newCases: number;
  closedCases: number;
  averageCaseResolutionDays: number;
  caseBacklog: number;
  serviceReferrals: number;
  serviceCompletionRate: number;
  averageServiceWaitTime: number;
  assessmentsCompleted: number;
  assessmentCompletionRate: number;
  averageAssessmentDuration: number;
  clientSatisfactionScore: number;
  serviceQualityScore: number;
  complianceScore: number;
  staffUtilization: number;
  budgetUtilization: number;
  resourceEfficiency: number;
}

export interface ReportRequestDto {
  reportType?: string;
  fromDate: string;
  toDate: string;
  organizationIds?: string[];
  userIds?: string[];
  province?: string;
  disabilityType?: string;
  serviceTypeId?: string;
  caseStatus?: string;
  includeConfidential?: boolean;
  format?: string;
}

export interface GeographicStatDto {
  province: string;
  provinceName: string;
  totalPersons: number;
  activeCases: number;
  availableServices: number;
  serviceProviders: number;
  serviceCoverageRatio: number;
  municipalities: MunicipalityStatDto[];
}

export interface MunicipalityStatDto {
  districtName: string;
  municipalityName: string;
  population: number;
  personsWithDisabilities: number;
  disabilityRate: number;
  serviceProviders: number;
  activeCases: number;
}

// ============================================================================
// Service
// ============================================================================

@Injectable({
  providedIn: 'root'
})
export class ReportService {
  private readonly apiUrl = `${environment.apiUrl}/reports`;
  private readonly defaultTimeout = 60000;

  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) {}

  private getHttpOptions() {
    return { headers: this.authService.getAuthHeaders() };
  }

  getDashboardSummary(workerId?: string): Observable<DashboardSummaryDto> {
    let url = `${this.apiUrl}/dashboard`;
    if (workerId) {
      url += `?workerId=${workerId}`;
    }
    return this.http.get<DashboardSummaryDto>(url, this.getHttpOptions())
      .pipe(timeout(this.defaultTimeout), catchError(e => this.handleError(e)));
  }

  getCaseReport(request: ReportRequestDto): Observable<CaseReportDto[]> {
    return this.http.post<CaseReportDto[]>(`${this.apiUrl}/cases`, request, this.getHttpOptions())
      .pipe(timeout(this.defaultTimeout), catchError(e => this.handleError(e)));
  }

  getServiceReport(request: ReportRequestDto): Observable<ServiceReportDto[]> {
    return this.http.post<ServiceReportDto[]>(`${this.apiUrl}/services`, request, this.getHttpOptions())
      .pipe(timeout(this.defaultTimeout), catchError(e => this.handleError(e)));
  }

  getVisitReport(request: ReportRequestDto): Observable<VisitReportDto[]> {
    return this.http.post<VisitReportDto[]>(`${this.apiUrl}/visits`, request, this.getHttpOptions())
      .pipe(timeout(this.defaultTimeout), catchError(e => this.handleError(e)));
  }

  getVisitStats(fromDate: string, toDate: string): Observable<VisitStatsDto> {
    const params = new HttpParams()
      .set('fromDate', fromDate)
      .set('toDate', toDate);

    return this.http.get<VisitStatsDto>(`${this.apiUrl}/visits/stats`, {
      ...this.getHttpOptions(), params
    }).pipe(timeout(this.defaultTimeout), catchError(e => this.handleError(e)));
  }

  getPerformanceMetrics(fromDate: string, toDate: string): Observable<PerformanceMetricsDto> {
    const params = new HttpParams()
      .set('fromDate', fromDate)
      .set('toDate', toDate);

    return this.http.get<PerformanceMetricsDto>(`${this.apiUrl}/performance`, {
      ...this.getHttpOptions(), params
    }).pipe(timeout(this.defaultTimeout), catchError(e => this.handleError(e)));
  }

  getGeographicStats(): Observable<GeographicStatDto[]> {
    return this.http.get<GeographicStatDto[]>(`${this.apiUrl}/geographic`, this.getHttpOptions())
      .pipe(timeout(this.defaultTimeout), catchError(e => this.handleError(e)));
  }

  getUserWorkload(): Observable<UserWorkloadDto[]> {
    return this.http.get<UserWorkloadDto[]>(`${this.apiUrl}/workload`, this.getHttpOptions())
      .pipe(timeout(this.defaultTimeout), catchError(e => this.handleError(e)));
  }

  getOrganizationPerformance(): Observable<OrganizationStatDto[]> {
    return this.http.get<OrganizationStatDto[]>(`${this.apiUrl}/organizations`, this.getHttpOptions())
      .pipe(timeout(this.defaultTimeout), catchError(e => this.handleError(e)));
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    const message = error.error?.message || error.message || 'An error occurred';
    console.error('Report Service Error:', message, error);
    return throwError(() => ({ message, status: error.status }));
  }
}
