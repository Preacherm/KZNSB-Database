import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { map, catchError, retry, timeout, tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service';

// ============================================================================
// DTOs and Interfaces
// ============================================================================

export interface CaseNoteDto {
  id: string;
  caseId: string;
  authorId: string;
  author?: UserSummaryDto;
  title: string;
  content: string;
  type: string;
  isConfidential: boolean;
  createdAt: Date;
  updatedAt: Date;
  caseNumber: string;
  noteType: NoteType;
  priority: NotePriority;
  tags: string;
  followUpDate?: Date | null;
  isFollowUpComplete: boolean;
  assignedToId?: string | null;
  assignedToName: string;
  requiresApproval: boolean;
  isApproved: boolean;
  approvedById?: string | null;
  approvedByName: string;
  approvedDate?: Date | null;
  relatedPersonName: string;
  documents: CaseNoteDocumentDto[];
  comments: CaseNoteCommentDto[];
}

export interface UserSummaryDto {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
}

export interface CaseNoteDocumentDto {
  id: string;
  documentName: string;
  documentType: string;
  description: string;
  filePath: string;
  fileSizeBytes: number;
  contentType: string;
  isConfidential: boolean;
  uploadedByName: string;
  createdAt: Date;
}

export interface CaseNoteCommentDto {
  id: string;
  content: string;
  authorId: string;
  authorName: string;
  parentCommentId?: string | null;
  isEdited: boolean;
  editedDate?: Date | null;
  createdAt: Date;
  replies: CaseNoteCommentDto[];
}

export interface CreateCaseNoteRequest {
  caseId: string;
  title: string;
  content: string;
  type: string;
  isConfidential: boolean;
  noteType: NoteType;
  priority: NotePriority;
  tags?: string;
  followUpDate?: Date | null;
  assignedToId?: string | null;
  requiresApproval: boolean;
  relatedPersonId?: string | null;
  relatedServiceReferralId?: string | null;
  relatedAssessmentId?: string | null;
}

export interface UpdateCaseNoteRequest {
  title: string;
  content: string;
  type: string;
  isConfidential: boolean;
  noteType: NoteType;
  priority: NotePriority;
  tags?: string;
  followUpDate?: Date | null;
  isFollowUpComplete: boolean;
  assignedToId?: string | null;
}

export interface CaseNoteSearchRequest {
  searchTerm?: string;
  caseId?: string;
  authorId?: string;
  assignedToId?: string;
  type?: string;
  noteType?: NoteType;
  priority?: NotePriority;
  isConfidential?: boolean;
  requiresApproval?: boolean;
  isApproved?: boolean;
  hasFollowUp?: boolean;
  isFollowUpOverdue?: boolean;
  createdDateFrom?: Date;
  createdDateTo?: Date;
  tags?: string[];
  page?: number;
  pageSize?: number;
}

export interface CreateCaseNoteCommentRequest {
  content: string;
  parentCommentId?: string | null;
}

export interface UpdateCaseNoteCommentRequest {
  content: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export enum NoteType {
  Progress = 'Progress',
  Incident = 'Incident',
  Contact = 'Contact',
  Assessment = 'Assessment',
  Planning = 'Planning',
  Review = 'Review',
  Other = 'Other'
}

export enum NotePriority {
  Low = 'Low',
  Normal = 'Normal',
  High = 'High',
  Urgent = 'Urgent'
}

export interface ApiError {
  message: string;
  errors?: { [key: string]: string[] };
  status?: number;
}

// ============================================================================
// Case Note Service
// ============================================================================

@Injectable({
  providedIn: 'root'
})
export class CaseNoteService {
  private readonly apiUrl = `${environment.apiUrl}/case-notes`;
  private readonly defaultTimeout = 30000;
  private readonly maxRetries = 2;

  // BehaviorSubjects for state management
  private caseNotesSubject = new BehaviorSubject<CaseNoteDto[]>([]);
  public caseNotes$ = this.caseNotesSubject.asObservable();

  private currentCaseNoteSubject = new BehaviorSubject<CaseNoteDto | null>(null);
  public currentCaseNote$ = this.currentCaseNoteSubject.asObservable();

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
  // Case Note Search & Retrieval
  // =========================================================================

  /**
   * Search case notes with advanced filtering and pagination
   */
  searchCaseNotes(request: CaseNoteSearchRequest): Observable<PagedResult<CaseNoteDto>> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to search case notes',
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
    if (request.authorId) {
      params = params.set('authorId', request.authorId);
    }
    if (request.assignedToId) {
      params = params.set('assignedToId', request.assignedToId);
    }
    if (request.type) {
      params = params.set('type', request.type);
    }
    if (request.noteType) {
      params = params.set('noteType', request.noteType);
    }
    if (request.priority) {
      params = params.set('priority', request.priority);
    }
    if (request.isConfidential !== undefined) {
      params = params.set('isConfidential', request.isConfidential.toString());
    }
    if (request.requiresApproval !== undefined) {
      params = params.set('requiresApproval', request.requiresApproval.toString());
    }
    if (request.isApproved !== undefined) {
      params = params.set('isApproved', request.isApproved.toString());
    }
    if (request.hasFollowUp !== undefined) {
      params = params.set('hasFollowUp', request.hasFollowUp.toString());
    }
    if (request.isFollowUpOverdue !== undefined) {
      params = params.set('isFollowUpOverdue', request.isFollowUpOverdue.toString());
    }
    if (request.createdDateFrom) {
      params = params.set('createdDateFrom', this.formatDate(request.createdDateFrom));
    }
    if (request.createdDateTo) {
      params = params.set('createdDateTo', this.formatDate(request.createdDateTo));
    }

    const page = request.page || 1;
    const pageSize = request.pageSize || 20;
    params = params.set('page', page.toString());
    params = params.set('pageSize', pageSize.toString());

    return this.http.get<PagedResult<CaseNoteDto>>(this.apiUrl, {
      ...this.getHttpOptions(),
      params: params
    }).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      tap(result => {
        if (result.page === 1) {
          this.caseNotesSubject.next(result.items);
        }
      }),
      catchError(error => this.handleError(error, 'Error searching case notes'))
    );
  }

  /**
   * Get case notes for a specific case
   */
  getCaseNotesByCase(caseId: string): Observable<CaseNoteDto[]> {
    if (!caseId?.trim()) {
      return throwError(() => ({
        message: 'Case ID is required',
        status: 400
      }));
    }

    return this.http.get<CaseNoteDto[]>(`${this.apiUrl}/case/${caseId}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        tap(caseNotes => {
          this.caseNotesSubject.next(caseNotes);
        }),
        catchError(error => this.handleError(error, `Error fetching case notes for case ${caseId}`))
      );
  }

  /**
   * Get a specific case note by ID
   */
  getCaseNoteById(id: string): Observable<CaseNoteDto> {
    if (!id?.trim()) {
      return throwError(() => ({
        message: 'Case Note ID is required',
        status: 400
      }));
    }

    return this.http.get<CaseNoteDto>(`${this.apiUrl}/${id}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        tap(caseNote => {
          this.currentCaseNoteSubject.next(caseNote);
        }),
        catchError(error => this.handleError(error, `Error fetching case note ${id}`))
      );
  }

  /**
   * Get pending approvals for supervisors/admins
   */
  getPendingApprovals(): Observable<CaseNoteDto[]> {
    return this.http.get<CaseNoteDto[]>(`${this.apiUrl}/pending-approvals`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(error => this.handleError(error, 'Error fetching pending approvals'))
      );
  }

  /**
   * Get overdue follow-ups
   */
  getOverdueFollowUps(): Observable<CaseNoteDto[]> {
    return this.http.get<CaseNoteDto[]>(`${this.apiUrl}/overdue-followups`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(error => this.handleError(error, 'Error fetching overdue follow-ups'))
      );
  }

  // =========================================================================
  // Case Note Creation & Management
  // =========================================================================

  /**
   * Create a new case note
   */
  createCaseNote(request: CreateCaseNoteRequest): Observable<CaseNoteDto> {
    const validationError = this.validateCreateRequest(request);
    if (validationError) {
      return throwError(() => ({
        message: validationError,
        status: 400
      }));
    }

    return this.http.post<CaseNoteDto>(this.apiUrl, request, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        tap(newNote => {
          const currentNotes = this.caseNotesSubject.value;
          this.caseNotesSubject.next([newNote, ...currentNotes]);
        }),
        catchError(error => this.handleError(error, 'Error creating case note'))
      );
  }

  /**
   * Update an existing case note
   */
  updateCaseNote(id: string, request: UpdateCaseNoteRequest): Observable<CaseNoteDto> {
    if (!id?.trim()) {
      return throwError(() => ({
        message: 'Case Note ID is required',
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

    return this.http.put<CaseNoteDto>(`${this.apiUrl}/${id}`, request, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        tap(updatedNote => {
          const currentNotes = this.caseNotesSubject.value;
          const index = currentNotes.findIndex(n => n.id === id);
          if (index !== -1) {
            currentNotes[index] = updatedNote;
            this.caseNotesSubject.next([...currentNotes]);
          }
          if (this.currentCaseNoteSubject.value?.id === id) {
            this.currentCaseNoteSubject.next(updatedNote);
          }
        }),
        catchError(error => this.handleError(error, `Error updating case note ${id}`))
      );
  }

  /**
   * Delete a case note
   */
  deleteCaseNote(id: string): Observable<void> {
    if (!id?.trim()) {
      return throwError(() => ({
        message: 'Case Note ID is required',
        status: 400
      }));
    }

    return this.http.delete<void>(`${this.apiUrl}/${id}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        tap(() => {
          const currentNotes = this.caseNotesSubject.value.filter(n => n.id !== id);
          this.caseNotesSubject.next(currentNotes);
          if (this.currentCaseNoteSubject.value?.id === id) {
            this.currentCaseNoteSubject.next(null);
          }
        }),
        catchError(error => this.handleError(error, `Error deleting case note ${id}`))
      );
  }

  /**
   * Approve a case note
   */
  approveCaseNote(id: string): Observable<void> {
    if (!id?.trim()) {
      return throwError(() => ({
        message: 'Case Note ID is required',
        status: 400
      }));
    }

    return this.http.post<void>(`${this.apiUrl}/${id}/approve`, {}, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        tap(() => {
          // Refresh the note after approval
          this.getCaseNoteById(id).subscribe();
        }),
        catchError(error => this.handleError(error, `Error approving case note ${id}`))
      );
  }

  /**
   * Reject a case note
   */
  rejectCaseNote(id: string, reason: string): Observable<void> {
    if (!id?.trim()) {
      return throwError(() => ({
        message: 'Case Note ID is required',
        status: 400
      }));
    }

    if (!reason?.trim()) {
      return throwError(() => ({
        message: 'Rejection reason is required',
        status: 400
      }));
    }

    return this.http.post<void>(
      `${this.apiUrl}/${id}/reject`,
      JSON.stringify(reason.trim()),
      {
        headers: this.authService.getAuthHeaders().set('Content-Type', 'application/json')
      }
    ).pipe(
      timeout(this.defaultTimeout),
      tap(() => {
        this.getCaseNoteById(id).subscribe();
      }),
      catchError(error => this.handleError(error, `Error rejecting case note ${id}`))
    );
  }

  /**
   * Complete a follow-up
   */
  completeFollowUp(id: string): Observable<void> {
    if (!id?.trim()) {
      return throwError(() => ({
        message: 'Case Note ID is required',
        status: 400
      }));
    }

    return this.http.post<void>(`${this.apiUrl}/${id}/complete-followup`, {}, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        tap(() => {
          this.getCaseNoteById(id).subscribe();
        }),
        catchError(error => this.handleError(error, `Error completing follow-up ${id}`))
      );
  }

  // =========================================================================
  // Comment Management
  // =========================================================================

  /**
   * Add a comment to a case note
   */
  addComment(caseNoteId: string, request: CreateCaseNoteCommentRequest): Observable<CaseNoteCommentDto> {
    if (!caseNoteId?.trim()) {
      return throwError(() => ({
        message: 'Case Note ID is required',
        status: 400
      }));
    }

    if (!request.content?.trim()) {
      return throwError(() => ({
        message: 'Comment content is required',
        status: 400
      }));
    }

    return this.http.post<CaseNoteCommentDto>(`${this.apiUrl}/${caseNoteId}/comments`, request, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        tap(() => {
          this.getCaseNoteById(caseNoteId).subscribe();
        }),
        catchError(error => this.handleError(error, 'Error adding comment'))
      );
  }

  /**
   * Update a comment
   */
  updateComment(commentId: string, request: UpdateCaseNoteCommentRequest): Observable<CaseNoteCommentDto> {
    if (!commentId?.trim()) {
      return throwError(() => ({
        message: 'Comment ID is required',
        status: 400
      }));
    }

    if (!request.content?.trim()) {
      return throwError(() => ({
        message: 'Comment content is required',
        status: 400
      }));
    }

    return this.http.put<CaseNoteCommentDto>(`${this.apiUrl}/comments/${commentId}`, request, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(error => this.handleError(error, 'Error updating comment'))
      );
  }

  /**
   * Delete a comment
   */
  deleteComment(commentId: string): Observable<void> {
    if (!commentId?.trim()) {
      return throwError(() => ({
        message: 'Comment ID is required',
        status: 400
      }));
    }

    return this.http.delete<void>(`${this.apiUrl}/comments/${commentId}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(error => this.handleError(error, 'Error deleting comment'))
      );
  }

  // =========================================================================
  // Validation Methods
  // =========================================================================

  private validateCreateRequest(request: CreateCaseNoteRequest): string | null {
    if (!request.caseId?.trim()) {
      return 'Case ID is required';
    }
    if (!request.title?.trim()) {
      return 'Title is required';
    }
    if (request.title.trim().length < 3) {
      return 'Title must be at least 3 characters';
    }
    if (request.title.trim().length > 200) {
      return 'Title cannot exceed 200 characters';
    }
    if (!request.content?.trim()) {
      return 'Content is required';
    }
    return null;
  }

  private validateUpdateRequest(request: UpdateCaseNoteRequest): string | null {
    if (!request.title?.trim()) {
      return 'Title is required';
    }
    if (request.title.trim().length < 3) {
      return 'Title must be at least 3 characters';
    }
    if (request.title.trim().length > 200) {
      return 'Title cannot exceed 200 characters';
    }
    if (!request.content?.trim()) {
      return 'Content is required';
    }
    return null;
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
  getNoteTypes(): { value: NoteType; label: string }[] {
    return Object.values(NoteType).map(type => ({
      value: type,
      label: type
    }));
  }

  getNotePriorities(): { value: NotePriority; label: string }[] {
    return Object.values(NotePriority).map(priority => ({
      value: priority,
      label: priority
    }));
  }

  /**
   * Get note priority color for UI
   */
  getNotePriorityColor(priority: NotePriority): string {
    const colors: { [key in NotePriority]: string } = {
      [NotePriority.Low]: 'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200',
      [NotePriority.Normal]: 'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200',
      [NotePriority.High]: 'bg-orange-100 text-orange-800 dark:bg-orange-900 dark:text-orange-200',
      [NotePriority.Urgent]: 'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200'
    };
    return colors[priority] || colors[NotePriority.Normal];
  }

  /**
   * Format date for display
   */
  formatDateTime(date: Date | string | undefined | null): string {
    if (!date) return 'N/A';
    return new Date(date).toLocaleString();
  }

  /**
   * Format file size
   */
  formatFileSize(bytes: number): string {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return Math.round(bytes / Math.pow(k, i) * 100) / 100 + ' ' + sizes[i];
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
          errorMessage = 'The requested case note was not found.';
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
