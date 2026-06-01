import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service';
import { CaseActivityDto } from './case.service';

export enum InternalReferralStatus {
  Pending = 'Pending',
  Accepted = 'Accepted',
  InProgress = 'InProgress',
  Completed = 'Completed',
  Cancelled = 'Cancelled',
  ReferredOn = 'ReferredOn'
}

export interface CreateCaseActionRequest {
  activityType: string | number;
  title: string;
  description: string;
  outcome?: string;
  activityDate?: string;
}

export interface CreateInternalReferralRequest {
  toUserId: string;
  serviceArea: string;
  instructions: string;
  dueDate?: string;
  parentReferralId?: string;
}

export interface CompleteInternalReferralRequest {
  completionNotes: string;
  addCaseAction: boolean;
}

export interface InternalCaseReferralDto {
  id: string;
  caseId: string;
  caseNumber: string;
  personId: string;
  personFullName: string;
  fromUserId: string;
  fromUserName: string;
  toUserId: string;
  toUserName: string;
  serviceArea: string;
  instructions: string;
  status: InternalReferralStatus | number | string;
  referredAt: string;
  dueDate?: string;
  completedAt?: string;
  completionNotes?: string;
  parentReferralId?: string;
}

export interface CaseParticipantDto {
  id: string;
  caseId: string;
  userId: string;
  userName: string;
  userEmail: string;
  role: string | number;
  notes?: string;
  joinedAt: string;
  leftAt?: string;
}

export interface UserNotificationDto {
  id: string;
  type: string;
  title: string;
  message: string;
  caseId?: string;
  internalReferralId?: string;
  isRead: boolean;
  createdAt: string;
  readAt?: string;
}

@Injectable({ providedIn: 'root' })
export class CaseWorkflowService {
  private readonly apiUrl = environment.apiUrl;

  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) {}

  private getHttpOptions() {
    return { headers: this.authService.getAuthHeaders() };
  }

  addCaseAction(caseId: string, request: CreateCaseActionRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}/cases/${caseId}/actions`, request, this.getHttpOptions());
  }

  createInternalReferral(caseId: string, request: CreateInternalReferralRequest): Observable<InternalCaseReferralDto> {
    return this.http.post<InternalCaseReferralDto>(
      `${this.apiUrl}/cases/${caseId}/internal-referrals`,
      request,
      this.getHttpOptions()
    );
  }

  getCaseInternalReferrals(caseId: string): Observable<InternalCaseReferralDto[]> {
    return this.http.get<InternalCaseReferralDto[]>(
      `${this.apiUrl}/cases/${caseId}/internal-referrals`,
      this.getHttpOptions()
    );
  }

  getCaseParticipants(caseId: string): Observable<CaseParticipantDto[]> {
    return this.http.get<CaseParticipantDto[]>(
      `${this.apiUrl}/cases/${caseId}/participants`,
      this.getHttpOptions()
    );
  }

  getCaseActivities(caseId: string): Observable<CaseActivityDto[]> {
    return this.http.get<CaseActivityDto[]>(
      `${this.apiUrl}/case-activities/case/${caseId}`,
      this.getHttpOptions()
    );
  }

  getMyInternalReferrals(): Observable<InternalCaseReferralDto[]> {
    return this.http.get<InternalCaseReferralDto[]>(
      `${this.apiUrl}/internal-referrals/my`,
      this.getHttpOptions()
    );
  }

  updateInternalReferralStatus(id: string, status: InternalReferralStatus): Observable<InternalCaseReferralDto> {
    return this.http.put<InternalCaseReferralDto>(
      `${this.apiUrl}/internal-referrals/${id}/status`,
      { status },
      this.getHttpOptions()
    );
  }

  completeInternalReferral(id: string, request: CompleteInternalReferralRequest): Observable<InternalCaseReferralDto> {
    return this.http.post<InternalCaseReferralDto>(
      `${this.apiUrl}/internal-referrals/${id}/complete`,
      request,
      this.getHttpOptions()
    );
  }

  referOn(id: string, request: CreateInternalReferralRequest): Observable<InternalCaseReferralDto> {
    return this.http.post<InternalCaseReferralDto>(
      `${this.apiUrl}/internal-referrals/${id}/refer-on`,
      request,
      this.getHttpOptions()
    );
  }

  getNotifications(unreadOnly = false): Observable<UserNotificationDto[]> {
    const params = new HttpParams().set('unreadOnly', String(unreadOnly));
    return this.http.get<UserNotificationDto[]>(`${this.apiUrl}/notifications`, {
      ...this.getHttpOptions(),
      params
    });
  }

  markNotificationRead(id: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/notifications/${id}/read`, {}, this.getHttpOptions());
  }
}
