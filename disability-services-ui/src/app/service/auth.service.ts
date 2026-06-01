import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { BehaviorSubject, Observable, throwError } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface UserInfo {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  organizationId?: string;
  organizationName?: string;
}

export interface LoginResponse {
  token: string;
  user: UserInfo;
}

export interface ApiError {
  message: string;
  errors?: any;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = environment.apiUrl; // Uses your environment config
  private currentUserSubject: BehaviorSubject<UserInfo | null>;
  public currentUser: Observable<UserInfo | null>;
  private tokenKey = 'disability_services_token';
  private userKey = 'disability_services_user';

  constructor(
    private http: HttpClient,
    private router: Router
  ) {
    const storedUser = localStorage.getItem(this.userKey);
    this.currentUserSubject = new BehaviorSubject<UserInfo | null>(
      storedUser ? JSON.parse(storedUser) : null
    );
    this.currentUser = this.currentUserSubject.asObservable();
  }

  public get currentUserValue(): UserInfo | null {
    return this.currentUserSubject.value;
  }

  // Add this method that was missing
  public getCurrentUser(): UserInfo | null {
    return this.currentUserValue;
  }

  public get token(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  public isAuthenticated(): boolean {
    const token = this.token;
    if (!token) return false;
    
    // Check if token is expired
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      const currentTime = Math.floor(Date.now() / 1000);
      return payload.exp > currentTime;
    } catch {
      return false;
    }
  }

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/auth/login`, credentials)
      .pipe(
        map(response => {
          if (response.token && response.user) {
            // Store user details and JWT token in local storage
            localStorage.setItem(this.tokenKey, response.token);
            localStorage.setItem(this.userKey, JSON.stringify(response.user));
            this.currentUserSubject.next(response.user);
          }
          return response;
        }),
        catchError(this.handleError)
      );
  }

  logout(): void {
    // Remove user from local storage
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.userKey);
    this.currentUserSubject.next(null);
    this.router.navigate(['/auth/cover-login']);
  }

  refreshToken(): Observable<{token: string}> {
    const currentToken = this.token;
    if (!currentToken) {
      return throwError(() => new Error('No token available'));
    }

    return this.http.post<{token: string}>(`${this.apiUrl}/auth/refresh`, { token: currentToken })
      .pipe(
        map(response => {
          if (response.token) {
            localStorage.setItem(this.tokenKey, response.token);
          }
          return response;
        }),
        catchError(this.handleError)
      );
  }

  register(userData: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/auth/register`, userData)
      .pipe(catchError(this.handleError));
  }

  private handleError(error: any): Observable<never> {
    let errorMessage = 'An error occurred';
    
    if (error.error?.message) {
      errorMessage = error.error.message;
    } else if (error.error?.errors) {
      // Handle validation errors
      const errors = error.error.errors;
      errorMessage = Object.keys(errors).map(key => errors[key].join(', ')).join('; ');
    } else if (error.message) {
      errorMessage = error.message;
    }

    console.error('Auth Service Error:', error);
    return throwError(() => ({ message: errorMessage, originalError: error }));
  }

  // Get authorization headers for API calls
  getAuthHeaders(): HttpHeaders {
    const token = this.token;
    return new HttpHeaders({
      'Authorization': token ? `Bearer ${token}` : '',
      'Content-Type': 'application/json'
    });
  }

  // Check if user has specific role
  hasRole(role: string): boolean {
    const user = this.currentUserValue;
    return user?.role?.toLowerCase() === role.toLowerCase();
  }

  // Check if user has any of the specified roles
  hasAnyRole(roles: string[]): boolean {
    const user = this.currentUserValue;
    if (!user?.role) return false;
    return roles.some(role => role.toLowerCase() === user.role.toLowerCase());
  }

  // Additional helper methods for user management
  canManageUsers(): boolean {
    return this.hasAnyRole(['SuperAdmin', 'OrganizationAdmin']);
  }

  canManageOrganizations(): boolean {
    return this.hasAnyRole(['SuperAdmin', 'OrganizationAdmin']);
  }

  canViewReports(): boolean {
    return this.hasAnyRole(['SuperAdmin', 'OrganizationAdmin', 'Supervisor', 'SocialWorker']);
  }

  // Get user's full name
  getUserFullName(): string {
    const user = this.currentUserValue;
    if (!user) return '';
    return `${user.firstName} ${user.lastName}`.trim();
  }

  // Get user's organization context
  getUserOrganizationId(): string | undefined {
    return this.currentUserValue?.organizationId;
  }

  // Check if user belongs to specific organization
  belongsToOrganization(organizationId: string): boolean {
    const userOrgId = this.getUserOrganizationId();
    return userOrgId === organizationId;
  }

  // Check if user can access organization data
  canAccessOrganization(organizationId: string): boolean {
    const user = this.currentUserValue;
    if (!user) return false;
    
    // SuperAdmin can access any organization
    if (user.role === 'SuperAdmin') return true;
    
    // Other users can only access their own organization
    return this.belongsToOrganization(organizationId);
  }
}
