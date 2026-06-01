import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { map, catchError, retry, timeout, tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service'; // Import AuthService

export interface UserDto {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  role: UserRole;
  organizationId?: string;
  organization?: OrganizationSummaryDto;
  isActive: boolean;
  emailConfirmed: boolean;
  lastLogin?: string;
  createdAt: string;
  updatedAt: string;
  createdBy?: string;
  updatedBy?: string;
}

export interface CreateUserRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  idNumber?: string;
  dateOfBirth?: string;
  gender?: string;
  role: UserRole;
  organizationId?: string;
}

export interface UpdateUserRequest {
  firstName: string;
  lastName: string;
  role: UserRole;
  organizationId?: string;
  isActive: boolean;
}

export interface UserSearchRequest {
  searchTerm?: string;
  organizationId?: string;
  role?: UserRole;
  isActive?: boolean;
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

export interface OrganizationSummaryDto {
  id: string;
  name: string;
  type: string;
  province?: string;
  isActive: boolean;
}

export interface PasswordResetResponse {
  temporaryPassword: string;
  message: string;
  expiresAt?: string;
}

export interface PasswordResetRequest {
  password?: string;
}

export interface CreateUserResponse {
  user: UserDto;
  temporaryPassword: string;
  message: string;
}

export enum UserRole {
  SuperAdmin = 'SuperAdmin',
  OrganizationAdmin = 'OrganizationAdmin',
  SocialWorker = 'SocialWorker',
  ServiceCoordinator = 'ServiceCoordinator',
  CaseManager = 'CaseManager',
  Assessor = 'Assessor',
  Supervisor = 'Supervisor',
  Viewer = 'Viewer'
}

export interface ApiError {
  message: string;
  errors?: { [key: string]: string[] };
  status?: number;
  originalError?: any;
}

export interface UserRoleOption {
  value: UserRole;
  label: string;
  description: string;
  permissions: string[];
}

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private readonly apiUrl = `${environment.apiUrl}/users`;
  private readonly defaultTimeout = 30000;
  private readonly maxRetries = 2;
  
  // Cache for organizations to reduce API calls
  private organizationsCache$ = new BehaviorSubject<OrganizationSummaryDto[]>([]);
  private userRolesCache: UserRoleOption[] = [];

  constructor(
    private http: HttpClient,
    private authService: AuthService // Inject AuthService
  ) {
    this.initializeUserRoles();
  }

  // Helper method to get authenticated headers - now using AuthService
  private getHttpOptions() {
    return {
      headers: this.authService.getAuthHeaders()
    };
  }

  // User CRUD Operations
  searchUsers(request: UserSearchRequest): Observable<PagedResult<UserDto>> {
    // Check if user is authenticated
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ 
        message: 'You must be logged in to search users',
        status: 401 
      }));
    }

    let params = new HttpParams();
    
    if (request.searchTerm?.trim()) {
      params = params.set('searchTerm', request.searchTerm.trim());
    }
    if (request.organizationId) {
      params = params.set('organizationId', request.organizationId);
    }
    if (request.role) {
      params = params.set('role', request.role);
    }
    if (request.isActive !== undefined) {
      params = params.set('isActive', request.isActive.toString());
    }
    
    // Pagination with defaults
    const page = request.page || 1;
    const pageSize = request.pageSize || 20;
    params = params.set('page', page.toString());
    params = params.set('pageSize', pageSize.toString());

    const options = {
      ...this.getHttpOptions(),
      params: params
    };

    return this.http.get<PagedResult<UserDto>>(this.apiUrl, options)
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        tap(result => this.logApiCall('GET', '/users', { success: true, count: result.items.length })),
        catchError(error => this.handleError(error, 'Error searching users'))
      );
  }

  getUserById(id: string): Observable<UserDto> {
    if (!id?.trim()) {
      return throwError(() => this.createValidationError('User ID is required'));
    }

    // Check if user is authenticated
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ 
        message: 'You must be logged in to view user details',
        status: 401 
      }));
    }

    return this.http.get<UserDto>(`${this.apiUrl}/${id}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        tap(user => this.logApiCall('GET', `/users/${id}`, { success: true, userId: user.id })),
        catchError(error => this.handleError(error, `Error fetching user ${id}`))
      );
  }

  getUsersByOrganization(organizationId: string): Observable<UserDto[]> {
    if (!organizationId?.trim()) {
      return throwError(() => this.createValidationError('Organization ID is required'));
    }

    // Check if user is authenticated
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ 
        message: 'You must be logged in to view organization users',
        status: 401 
      }));
    }

    return this.http.get<UserDto[]>(`${this.apiUrl}/organization/${organizationId}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        tap(users => this.logApiCall('GET', `/users/organization/${organizationId}`, { success: true, count: users.length })),
        catchError(error => this.handleError(error, `Error fetching users for organization ${organizationId}`))
      );
  }

  createUser(request: CreateUserRequest): Observable<CreateUserResponse> {
    // Check if user is authenticated
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ 
        message: 'You must be logged in to create a user',
        status: 401 
      }));
    }

    const validationError = this.validateCreateRequest(request);
    if (validationError) {
      return throwError(() => this.createValidationError(validationError));
    }

    const cleanedRequest = this.cleanCreateRequest(request);

    return this.http.post<CreateUserResponse>(this.apiUrl, cleanedRequest, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        tap(response => this.logApiCall('POST', '/users', { 
          success: true, 
          userId: response.user.id,
          email: response.user.email 
        })),
        catchError(error => this.handleError(error, 'Error creating user'))
      );
  }

  updateUser(id: string, request: UpdateUserRequest): Observable<UserDto> {
    if (!id?.trim()) {
      return throwError(() => this.createValidationError('User ID is required'));
    }

    // Check if user is authenticated
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ 
        message: 'You must be logged in to update a user',
        status: 401 
      }));
    }

    const validationError = this.validateUpdateRequest(request);
    if (validationError) {
      return throwError(() => this.createValidationError(validationError));
    }

    const cleanedRequest = this.cleanUpdateRequest(request);

    return this.http.put<UserDto>(`${this.apiUrl}/${id}`, cleanedRequest, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        tap(user => this.logApiCall('PUT', `/users/${id}`, { success: true, userId: user.id })),
        catchError(error => this.handleError(error, `Error updating user ${id}`))
      );
  }

  deactivateUser(id: string): Observable<void> {
    if (!id?.trim()) {
      return throwError(() => this.createValidationError('User ID is required'));
    }

    // Check if user is authenticated
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ 
        message: 'You must be logged in to deactivate a user',
        status: 401 
      }));
    }

    return this.http.patch<void>(`${this.apiUrl}/${id}/deactivate`, {}, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        tap(() => this.logApiCall('PATCH', `/users/${id}/deactivate`, { success: true })),
        catchError(error => this.handleError(error, `Error deactivating user ${id}`))
      );
  }

  activateUser(id: string): Observable<void> {
    if (!id?.trim()) {
      return throwError(() => this.createValidationError('User ID is required'));
    }

    // Check if user is authenticated
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ 
        message: 'You must be logged in to activate a user',
        status: 401 
      }));
    }

    return this.http.patch<void>(`${this.apiUrl}/${id}/activate`, {}, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        tap(() => this.logApiCall('PATCH', `/users/${id}/activate`, { success: true })),
        catchError(error => this.handleError(error, `Error activating user ${id}`))
      );
  }

  resetPassword(id: string, password?: string): Observable<PasswordResetResponse> {
    if (!id?.trim()) {
      return throwError(() => this.createValidationError('User ID is required'));
    }

    // Check if user is authenticated
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ 
        message: 'You must be logged in to reset passwords',
        status: 401 
      }));
    }

    const body: PasswordResetRequest = password?.trim() ? { password: password.trim() } : {};

    return this.http.post<PasswordResetResponse>(`${this.apiUrl}/${id}/reset-password`, body, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        tap(() => this.logApiCall('POST', `/users/${id}/reset-password`, { success: true })),
        catchError(error => this.handleError(error, `Error resetting password for user ${id}`))
      );
  }

  // Validation Methods
  private validateCreateRequest(request: CreateUserRequest): string | null {
    if (!request.email?.trim()) {
      return 'Email address is required';
    }

    if (!this.isValidEmail(request.email)) {
      return 'Please enter a valid email address';
    }

    if (!request.password?.trim()) {
      return 'Password is required';
    }

    if (!this.isValidPassword(request.password)) {
      return 'Password must be at least 8 characters with uppercase, lowercase, number, and special character';
    }

    if (!request.firstName?.trim()) {
      return 'First name is required';
    }

    if (request.firstName.trim().length > 50) {
      return 'First name cannot exceed 50 characters';
    }

    if (!request.lastName?.trim()) {
      return 'Last name is required';
    }

    if (request.lastName.trim().length > 50) {
      return 'Last name cannot exceed 50 characters';
    }

    if (!request.role) {
      return 'User role is required';
    }

    if (!this.isValidUserRole(request.role)) {
      return 'Invalid user role selected';
    }

    // Validate organization requirement based on role
    if (request.role !== UserRole.SuperAdmin && !request.organizationId?.trim()) {
      return 'Organization is required for this role';
    }

    return null;
  }

  private validateUpdateRequest(request: UpdateUserRequest): string | null {
    if (!request.firstName?.trim()) {
      return 'First name is required';
    }

    if (request.firstName.trim().length > 50) {
      return 'First name cannot exceed 50 characters';
    }

    if (!request.lastName?.trim()) {
      return 'Last name is required';
    }

    if (request.lastName.trim().length > 50) {
      return 'Last name cannot exceed 50 characters';
    }

    if (!request.role) {
      return 'User role is required';
    }

    if (!this.isValidUserRole(request.role)) {
      return 'Invalid user role selected';
    }

    // Validate organization requirement based on role
    if (request.role !== UserRole.SuperAdmin && !request.organizationId?.trim()) {
      return 'Organization is required for this role';
    }

    return null;
  }

  private cleanCreateRequest(request: CreateUserRequest): CreateUserRequest {
    return {
      email: request.email.trim().toLowerCase(),
      password: request.password.trim(),
      firstName: this.capitalizeFirstLetter(request.firstName.trim()),
      lastName: this.capitalizeFirstLetter(request.lastName.trim()),
      role: request.role,
      organizationId: request.organizationId?.trim() || undefined
    };
  }

  private cleanUpdateRequest(request: UpdateUserRequest): UpdateUserRequest {
    return {
      firstName: this.capitalizeFirstLetter(request.firstName.trim()),
      lastName: this.capitalizeFirstLetter(request.lastName.trim()),
      role: request.role,
      organizationId: request.organizationId?.trim() || undefined,
      isActive: request.isActive
    };
  }

  private isValidPassword(password: string): boolean {
    // At least 8 characters, 1 uppercase, 1 lowercase, 1 number, 1 special character
    const passwordRegex = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z\d]).{8,}$/;
    return passwordRegex.test(password);
  }

  private isValidUserRole(role: UserRole): boolean {
    return Object.values(UserRole).includes(role);
  }

  // Public method for email validation
  isValidEmail(email: string): boolean {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
  }

  private capitalizeFirstLetter(text: string): string {
    return text.charAt(0).toUpperCase() + text.slice(1).toLowerCase();
  }

  // Helper Methods
  getUserRoleOptions(): UserRoleOption[] {
    return this.userRolesCache;
  }

  getUserRoleLabel(role: UserRole): string {
    const option = this.userRolesCache.find(r => r.value === role);
    return option?.label || role.toString();
  }

  getUserRoleDescription(role: UserRole): string {
    const option = this.userRolesCache.find(r => r.value === role);
    return option?.description || '';
  }

  getUserRolePermissions(role: UserRole): string[] {
    const option = this.userRolesCache.find(r => r.value === role);
    return option?.permissions || [];
  }

  generateSecurePassword(): string {
    const length = 12;
    const lowercase = 'abcdefghijklmnopqrstuvwxyz';
    const uppercase = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ';
    const numbers = '0123456789';
    const symbols = '@$!%*?&';
    
    let password = '';
    
    // Ensure at least one character from each category
    password += lowercase.charAt(Math.floor(Math.random() * lowercase.length));
    password += uppercase.charAt(Math.floor(Math.random() * uppercase.length));
    password += numbers.charAt(Math.floor(Math.random() * numbers.length));
    password += symbols.charAt(Math.floor(Math.random() * symbols.length));
    
    // Fill the rest randomly
    const allChars = lowercase + uppercase + numbers + symbols;
    for (let i = password.length; i < length; i++) {
      password += allChars.charAt(Math.floor(Math.random() * allChars.length));
    }
    
    // Shuffle the password
    return password.split('').sort(() => Math.random() - 0.5).join('');
  }

  getPasswordStrength(password: string): { score: number; feedback: string } {
    if (!password) return { score: 0, feedback: 'Password is required' };
    
    let score = 0;
    let feedback = '';
    
    if (password.length >= 8) score += 20;
    if (password.length >= 12) score += 10;
    if (/[a-z]/.test(password)) score += 20;
    if (/[A-Z]/.test(password)) score += 20;
    if (/\d/.test(password)) score += 20;
    if (/[@$!%*?&]/.test(password)) score += 10;
    
    if (score < 30) feedback = 'Weak - Add more character types';
    else if (score < 60) feedback = 'Fair - Consider adding more characters';
    else if (score < 80) feedback = 'Good - Strong password';
    else feedback = 'Excellent - Very strong password';
    
    return { score, feedback };
  }

  // Organizations Cache Management
  getOrganizationsCache(): Observable<OrganizationSummaryDto[]> {
    return this.organizationsCache$.asObservable();
  }

  updateOrganizationsCache(organizations: OrganizationSummaryDto[]): void {
    this.organizationsCache$.next(organizations);
  }

  // Error Handling
  private handleError(error: HttpErrorResponse, context: string): Observable<never> {
    console.error(`${context}:`, error);

    let errorMessage = 'An unexpected error occurred';
    let apiError: ApiError = {
      message: errorMessage,
      status: error.status,
      originalError: error
    };

    if (error.error instanceof ErrorEvent) {
      // Client-side or network error
      errorMessage = `Network error: ${error.error.message}`;
      apiError.message = errorMessage;
    } else {
      // Server-side error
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
          // Handle token expiration using AuthService
          this.authService.logout();
          break;
        case 403:
          errorMessage = 'You do not have permission to perform this action.';
          break;
        case 404:
          errorMessage = 'The requested user was not found.';
          break;
        case 409:
          errorMessage = error.error?.message || 'A user with this email address already exists.';
          break;
        case 422:
          errorMessage = error.error?.message || 'The provided data could not be processed.';
          break;
        case 429:
          errorMessage = 'Too many requests. Please wait a moment and try again.';
          break;
        case 500:
          errorMessage = 'An internal server error occurred. Please try again later.';
          break;
        case 502:
        case 503:
        case 504:
          errorMessage = 'The service is temporarily unavailable. Please try again later.';
          break;
        default:
          if (error.error?.message) {
            errorMessage = error.error.message;
          } else {
            errorMessage = `Server error (${error.status}): ${error.statusText || 'Unknown error'}`;
          }
      }
      
      apiError.message = errorMessage;
    }

    // Log error for debugging
    this.logApiCall('ERROR', context, { error: apiError });

    return throwError(() => apiError);
  }

  private createValidationError(message: string): ApiError {
    return {
      message,
      status: 400
    };
  }

  // Utility Methods
  private initializeUserRoles(): void {
    this.userRolesCache = [
      { 
        value: UserRole.SuperAdmin, 
        label: 'Super Administrator', 
        description: 'Full system access across all organizations with complete administrative privileges',
        permissions: ['*'] // All permissions
      },
      { 
        value: UserRole.OrganizationAdmin, 
        label: 'Admin User', 
        description: 'Organization administration, user management, services, case oversight, and reporting',
        permissions: ['org:*', 'users:*', 'cases:*', 'services:*', 'reports:view']
      },
      { 
        value: UserRole.SocialWorker, 
        label: 'KZNSB Staff Member', 
        description: 'Employee access for client assistance, visits, cases, referrals, notes, assessments, reports, and supervisor-style operational work',
        permissions: ['cases:*', 'persons:*', 'visits:*', 'referrals:*', 'assessments:*', 'notes:*', 'reports:view']
      },
      { 
        value: UserRole.ServiceCoordinator, 
        label: 'Service Coordinator', 
        description: 'Service coordination and referral management across the organization',
        permissions: ['services:*', 'referrals:*', 'cases:view', 'persons:view']
      },
      { 
        value: UserRole.CaseManager, 
        label: 'Case Manager', 
        description: 'Specific case coordination responsibilities with workflow management',
        permissions: ['cases:manage', 'persons:view', 'activities:*', 'notes:*']
      },
      { 
        value: UserRole.Assessor, 
        label: 'Assessor', 
        description: 'Assessment creation and management with evaluation capabilities',
        permissions: ['assessments:*', 'persons:view', 'cases:view', 'reports:assessments']
      },
      { 
        value: UserRole.Supervisor, 
        label: 'Supervisor', 
        description: 'Approval workflows and oversight with team management capabilities',
        permissions: ['approvals:*', 'cases:supervise', 'users:view', 'reports:*']
      },
      { 
        value: UserRole.Viewer, 
        label: 'Viewer', 
        description: 'Read-only access to permitted data with basic reporting capabilities',
        permissions: ['view:*', 'reports:basic']
      }
    ];
  }

  private logApiCall(method: string, endpoint: string, details: any): void {
    if (environment.production) return; // Only log in development
    
    console.log(`[UserService] ${method} ${endpoint}`, details);
  }

  // Public utility methods for components
  isOrganizationRequired(role: UserRole): boolean {
    return role !== UserRole.SuperAdmin;
  }

  canUserCreateRole(currentUserRole: UserRole, targetRole: UserRole): boolean {
    if (currentUserRole === UserRole.SuperAdmin) return true;
    
    if (currentUserRole === UserRole.OrganizationAdmin) {
      return [UserRole.OrganizationAdmin, UserRole.SocialWorker].includes(targetRole);
    }
    
    return false;
  }

  getAvailableRolesForUser(currentUserRole: UserRole): UserRoleOption[] {
    if (currentUserRole === UserRole.SuperAdmin) {
      return this.userRolesCache.filter(role =>
        [UserRole.SuperAdmin, UserRole.OrganizationAdmin, UserRole.SocialWorker].includes(role.value)
      );
    }
    
    if (currentUserRole === UserRole.OrganizationAdmin) {
      return this.userRolesCache.filter(role => 
        [UserRole.OrganizationAdmin, UserRole.SocialWorker].includes(role.value)
      );
    }
    
    return [];
  }

  getCurrentUser(): any {
    const userStr = localStorage.getItem('user');
    if (userStr) {
      try {
        return JSON.parse(userStr);
      } catch (error) {
        console.error('Error parsing user data:', error);
        return null;
      }
    }
    return null;
  }

}
