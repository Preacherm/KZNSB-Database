import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service';

export interface AssessmentDto {
  id: string;
  personId: string;
  caseId?: string;
  conductedById: string;
  assessmentType: string;
  assessmentNumber: string;
  status: string;
  scheduledDate: string;
  completedDate?: string;
  purpose: string;
  location?: string;
  estimatedDurationMinutes: number;
  instructions?: string;
  notes?: string;
  findings?: string;
  recommendations?: string;
  summary?: string;
  disabilityLevel?: string;
  supportNeeds?: string;
  requiresFollowUp: boolean;
  nextAssessmentDate?: string;
  consentProvided: boolean;
  personName: string;
  caseNumber: string;
  assessorName: string;
}

export interface CreateAssessmentRequest {
  personId: string;
  caseId?: string;
  assessorId: string;
  assessmentType: string;
  scheduledDate: string;
  purpose: string;
  location?: string;
  estimatedDurationMinutes: number;
  instructions?: string;
  notes?: string;
  consentProvided: boolean;
}

@Injectable({ providedIn: 'root' })
export class AssessmentService {
  private readonly apiUrl = `${environment.apiUrl}/assessments`;

  constructor(private http: HttpClient, private authService: AuthService) {}

  private getHttpOptions() {
    return { headers: this.authService.getAuthHeaders() };
  }

  getAssessmentsByCase(caseId: string): Observable<AssessmentDto[]> {
    return this.http.get<AssessmentDto[]>(`${this.apiUrl}/case/${caseId}`, this.getHttpOptions());
  }

  createAssessment(request: CreateAssessmentRequest): Observable<AssessmentDto> {
    return this.http.post<AssessmentDto>(this.apiUrl, request, this.getHttpOptions());
  }

  searchAssessments(request: { caseId?: string; personId?: string; page?: number; pageSize?: number }): Observable<any> {
    let params = new HttpParams();
    if (request.caseId) params = params.set('caseId', request.caseId);
    if (request.personId) params = params.set('personId', request.personId);
    if (request.page) params = params.set('page', request.page.toString());
    if (request.pageSize) params = params.set('pageSize', request.pageSize.toString());
    return this.http.get<any>(this.apiUrl, { params, headers: this.authService.getAuthHeaders() });
  }
}
