import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service';

// ============================================================================
// DTOs and Interfaces
// ============================================================================

export interface CaseDocumentDto {
  id: string;
  caseId: string;
  documentName: string;
  documentType: string;
  description?: string;
  filePath?: string;
  fileSize?: number;
  contentType: string;
  uploadedDate: Date;
  uploadedBy: string;
  uploadedByName?: string;
  expiryDate?: Date;
  isApproved: boolean;
  approvedBy?: string;
  approvedByName?: string;
  approvedDate?: Date;
  rejectionReason?: string;
  isConfidential: boolean;
  tags?: string[];
  version: number;
  category?: string;
}

export interface CreateCaseDocumentRequest {
  caseId: string;
  documentName: string;
  documentType: number;
  description?: string;
  expiryDate?: Date;
  isConfidential?: boolean;
  tags?: string[];
  category: number;
}

export interface UpdateCaseDocumentRequest {
  documentName?: string;
  documentType?: number;
  description?: string;
  expiryDate?: Date;
  isConfidential?: boolean;
  tags?: string[];
  category?: number;
}

export interface DocumentOption {
  value: number;
  label: string;
}

export interface CaseDocumentSearchRequest {
  caseId?: string;
  documentType?: string;
  isApproved?: boolean;
  isConfidential?: boolean;
  uploadedBy?: string;
  uploadedDateFrom?: Date;
  uploadedDateTo?: Date;
  expiryDateFrom?: Date;
  expiryDateTo?: Date;
  searchTerm?: string;
  category?: string;
  tags?: string[];
  pageNumber?: number;
  pageSize?: number;
  sortBy?: string;
  sortDescending?: boolean;
}

export interface PagedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class CaseDocumentService {
  private readonly apiUrl = `${environment.apiUrl}/case-documents`;

  constructor(private http: HttpClient, private authService: AuthService) { }

  private getHttpOptions() {
    return { headers: this.authService.getAuthHeaders() };
  }

  // =========================================================================
  // Search & Retrieval
  // =========================================================================

  searchCaseDocuments(request: CaseDocumentSearchRequest): Observable<PagedResult<CaseDocumentDto>> {
    let params = new HttpParams();

    if (request.caseId) params = params.set('caseId', request.caseId);
    if (request.documentType) params = params.set('documentType', request.documentType);
    if (request.isApproved !== undefined) params = params.set('isApproved', request.isApproved.toString());
    if (request.isConfidential !== undefined) params = params.set('isConfidential', request.isConfidential.toString());
    if (request.uploadedBy) params = params.set('uploadedBy', request.uploadedBy);
    if (request.uploadedDateFrom) params = params.set('uploadedDateFrom', request.uploadedDateFrom.toISOString());
    if (request.uploadedDateTo) params = params.set('uploadedDateTo', request.uploadedDateTo.toISOString());
    if (request.expiryDateFrom) params = params.set('expiryDateFrom', request.expiryDateFrom.toISOString());
    if (request.expiryDateTo) params = params.set('expiryDateTo', request.expiryDateTo.toISOString());
    if (request.searchTerm) params = params.set('searchTerm', request.searchTerm);
    if (request.category) params = params.set('category', request.category);
    if (request.tags && request.tags.length > 0) {
      request.tags.forEach(tag => params = params.append('tags', tag));
    }
    if (request.pageNumber) params = params.set('pageNumber', request.pageNumber.toString());
    if (request.pageSize) params = params.set('pageSize', request.pageSize.toString());
    if (request.sortBy) params = params.set('sortBy', request.sortBy);
    if (request.sortDescending !== undefined) params = params.set('sortDescending', request.sortDescending.toString());

    return this.http.get<PagedResult<CaseDocumentDto>>(this.apiUrl, { params, headers: this.authService.getAuthHeaders() });
  }

  getDocumentsByCase(caseId: string): Observable<CaseDocumentDto[]> {
    return this.http.get<CaseDocumentDto[]>(`${this.apiUrl}/case/${caseId}`, this.getHttpOptions());
  }

  getCaseDocumentById(id: string): Observable<CaseDocumentDto> {
    return this.http.get<CaseDocumentDto>(`${this.apiUrl}/${id}`, this.getHttpOptions());
  }

  // =========================================================================
  // Create, Update, Delete
  // =========================================================================

  createCaseDocument(request: CreateCaseDocumentRequest): Observable<CaseDocumentDto> {
    return this.http.post<CaseDocumentDto>(this.apiUrl, request, this.getHttpOptions());
  }

  updateCaseDocument(id: string, request: UpdateCaseDocumentRequest): Observable<CaseDocumentDto> {
    return this.http.put<CaseDocumentDto>(`${this.apiUrl}/${id}`, request, this.getHttpOptions());
  }

  deleteCaseDocument(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`, this.getHttpOptions());
  }

  // =========================================================================
  // File Operations
  // =========================================================================

  uploadDocument(id: string, file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);
    const headers = this.authService.getAuthHeaders().delete('Content-Type');
    return this.http.post(`${this.apiUrl}/${id}/upload`, formData, { headers });
  }

  downloadDocument(id: string): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/${id}/download`, { responseType: 'blob', headers: this.authService.getAuthHeaders() });
  }

  // =========================================================================
  // Approval Workflows
  // =========================================================================

  approveCaseDocument(id: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/approve`, {}, this.getHttpOptions());
  }

  rejectCaseDocument(id: string, reason: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/reject`, JSON.stringify(reason), {
      headers: this.authService.getAuthHeaders()
    });
  }

  getPendingApprovals(): Observable<CaseDocumentDto[]> {
    return this.http.get<CaseDocumentDto[]>(`${this.apiUrl}/pending-approvals`, this.getHttpOptions());
  }

  // =========================================================================
  // Utility Functions
  // =========================================================================

  getExpiringDocuments(daysAhead: number = 30): Observable<CaseDocumentDto[]> {
    const params = new HttpParams().set('daysAhead', daysAhead.toString());
    return this.http.get<CaseDocumentDto[]>(`${this.apiUrl}/expiring`, { params, headers: this.authService.getAuthHeaders() });
  }

  // Helper to get common document types
  getDocumentTypes(): DocumentOption[] {
    return [
      { value: 1, label: 'Identity Document' },
      { value: 2, label: 'Medical Report' },
      { value: 3, label: 'Assessment Report' },
      { value: 4, label: 'Photo' },
      { value: 5, label: 'Letter' },
      { value: 6, label: 'Form' },
      { value: 7, label: 'Contract' },
      { value: 8, label: 'Invoice' },
      { value: 9, label: 'Receipt' },
      { value: 10, label: 'Certificate' },
      { value: 11, label: 'Legal' },
      { value: 12, label: 'Insurance' },
      { value: 99, label: 'Other' }
    ];
  }

  // Helper to get document categories
  getDocumentCategories(): DocumentOption[] {
    return [
      { value: 1, label: 'Personal' },
      { value: 2, label: 'Medical' },
      { value: 3, label: 'Legal' },
      { value: 4, label: 'Financial' },
      { value: 5, label: 'Administrative' },
      { value: 6, label: 'Evidence' },
      { value: 7, label: 'Correspondence' },
      { value: 99, label: 'Other' }
    ];
  }
}
