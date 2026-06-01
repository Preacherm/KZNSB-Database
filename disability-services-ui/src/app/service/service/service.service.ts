import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { map, catchError, retry, timeout, tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service';

// ============================================================================
// DTOs and Interfaces
// ============================================================================

export interface ServiceEligibilityDto {
  id: string;
  serviceId: string;
  minAge?: number;
  maxAge?: number;
  minIncome?: number;
  maxIncome?: number;
  disabilityTypes?: string[];
  geographicRestrictions?: string[];
  otherCriteria?: string;
}

export interface ServiceDto {
  id: string;
  name: string;
  description?: string;
  serviceTypeId?: string;
  serviceTypeName?: string;
  categoryId?: string;
  categoryName?: string;
  providerOrganizationId: string;
  providerOrganizationName?: string;
  cost?: number;
  duration?: string;
  location?: string;
  province?: string;
  district?: string;
  municipality?: string;
  contactInfo?: {
    phone?: string;
    email?: string;
    website?: string;
    address?: string;
  };
  capacity?: number;
  currentWaitingList?: number;
  isActive: boolean;
  eligibilityCriteria?: ServiceEligibilityDto[];
  createdAt: Date;
  updatedAt?: Date;
  createdById: string;
  updatedById?: string;
}

export const DEFAULT_SERVICE_DTO: ServiceDto = {
  id: '',
  name: '',
  description: '',
  serviceTypeId: '',
  serviceTypeName: '',
  categoryId: '',
  categoryName: '',
  providerOrganizationId: '',
  providerOrganizationName: '',
  cost: 0,
  duration: '',
  location: '',
  province: '',
  district: '',
  municipality: '',
  contactInfo: {
    phone: '',
    email: '',
    website: '',
    address: ''
  },
  capacity: 0,
  currentWaitingList: 0,
  isActive: true,
  eligibilityCriteria: [],
  createdAt: new Date(),
  updatedAt: new Date(),
  createdById: '',
  updatedById: ''
};

export interface CreateServiceDto {
  name: string;
  description?: string;
  serviceTypeId?: string;
  categoryId?: string;
  providerOrganizationId: string;
  cost?: number;
  duration?: string;
  location?: string;
  province?: string;
  district?: string;
  municipality?: string;
  contactInfo?: string;
  capacity?: number;
  isActive?: boolean;
  eligibilityCriteria?: CreateServiceEligibilityDto[];
}

export interface UpdateServiceDto {
  name?: string;
  description?: string;
  serviceTypeId?: string;
  categoryId?: string;
  cost?: number;
  duration?: string;
  location?: string;
  province?: string;
  district?: string;
  municipality?: string;
  contactInfo?: string;
  capacity?: number;
  isActive?: boolean;
}

export interface CreateServiceEligibilityDto {
  minAge?: number;
  maxAge?: number;
  minIncome?: number;
  maxIncome?: number;
  disabilityTypes?: string[];
  geographicRestrictions?: string[];
  otherCriteria?: string;
}

export interface ServiceSearchDto {
  searchTerm?: string;
  serviceTypeId?: string;
  categoryId?: string;
  providerOrganizationId?: string;
  province?: string;
  district?: string;
  municipality?: string;
  minCost?: number;
  maxCost?: number;
  isActive?: boolean;
  hasCapacity?: boolean;
  page?: number;
  pageSize?: number;
}

export interface UpdateWaitingListDto {
  currentWaitingList: number;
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
// Service Service
// ============================================================================

@Injectable({
  providedIn: 'root'
})
export class ServiceService {
  private readonly apiUrl = `${environment.apiUrl}/services`;
  private readonly defaultTimeout = 30000;
  private readonly maxRetries = 2;

  // BehaviorSubjects for state management
  private servicesSubject = new BehaviorSubject<ServiceDto[]>([]);
  public services$ = this.servicesSubject.asObservable();

  private currentServiceSubject = new BehaviorSubject<ServiceDto | null>(null);
  public currentService$ = this.currentServiceSubject.asObservable();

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
  // Service Search & Retrieval
  // =========================================================================

  /**
   * Search services with advanced filtering and pagination
   */
  searchServices(request: ServiceSearchDto): Observable<PagedResult<ServiceDto>> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to search services',
        status: 401
      }));
    }

    let params = new HttpParams();

    if (request.searchTerm?.trim()) {
      params = params.set('searchTerm', request.searchTerm.trim());
    }
    if (request.serviceTypeId) {
      params = params.set('serviceTypeId', request.serviceTypeId);
    }
    if (request.categoryId) {
      params = params.set('categoryId', request.categoryId);
    }
    if (request.providerOrganizationId) {
      params = params.set('providerOrganizationId', request.providerOrganizationId);
    }
    if (request.province) {
      params = params.set('province', request.province);
    }
    if (request.district) {
      params = params.set('district', request.district);
    }
    if (request.municipality) {
      params = params.set('municipality', request.municipality);
    }
    if (request.minCost !== undefined) {
      params = params.set('minCost', request.minCost.toString());
    }
    if (request.maxCost !== undefined) {
      params = params.set('maxCost', request.maxCost.toString());
    }
    if (request.isActive !== undefined) {
      params = params.set('isActive', request.isActive.toString());
    }
    if (request.hasCapacity !== undefined) {
      params = params.set('hasCapacity', request.hasCapacity.toString());
    }

    const page = request.page || 1;
    const pageSize = request.pageSize || 20;
    params = params.set('page', page.toString());
    params = params.set('pageSize', pageSize.toString());

    return this.http.get<PagedResult<ServiceDto>>(this.apiUrl, {
      ...this.getHttpOptions(),
      params: params
    }).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      tap(result => {
        if (result.page === 1) {
          this.servicesSubject.next(result.items);
        }
      }),
      catchError(error => this.handleError(error, 'Error searching services'))
    );
  }

  /**
   * Get service by ID
   */
  getServiceById(id: string): Observable<ServiceDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view service details',
        status: 401
      }));
    }

    return this.http.get<ServiceDto>(`${this.apiUrl}/${id}`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      tap(service => this.currentServiceSubject.next(service)),
      catchError(error => this.handleError(error, 'Error retrieving service'))
    );
  }

  /**
   * Get services by organization ID
   */
  getServicesByOrganization(organizationId: string): Observable<ServiceDto[]> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view organization services',
        status: 401
      }));
    }

    return this.http.get<ServiceDto[]>(`${this.apiUrl}/organization/${organizationId}`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      catchError(error => this.handleError(error, 'Error retrieving organization services'))
    );
  }

  /**
   * Get available services for a person (considering eligibility)
   */
  getAvailableServicesForPerson(personId: string): Observable<ServiceDto[]> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view available services',
        status: 401
      }));
    }

    return this.http.get<ServiceDto[]>(`${this.apiUrl}/available/${personId}`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      catchError(error => this.handleError(error, 'Error retrieving available services'))
    );
  }

  // =========================================================================
  // Service Management
  // =========================================================================

  /**
   * Create a new service
   */
  createService(request: CreateServiceDto): Observable<ServiceDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to create a service',
        status: 401
      }));
    }

    return this.http.post<ServiceDto>(this.apiUrl, request, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      tap(service => {
        const currentServices = this.servicesSubject.value;
        this.servicesSubject.next([...currentServices, service]);
      }),
      catchError(error => this.handleError(error, 'Error creating service'))
    );
  }

  /**
   * Update an existing service
   */
  updateService(id: string, request: UpdateServiceDto): Observable<ServiceDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to update a service',
        status: 401
      }));
    }

    return this.http.put<ServiceDto>(`${this.apiUrl}/${id}`, request, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      tap(updatedService => {
        const currentServices = this.servicesSubject.value;
        const index = currentServices.findIndex(s => s.id === id);
        if (index !== -1) {
          currentServices[index] = updatedService;
          this.servicesSubject.next([...currentServices]);
        }
        if (this.currentServiceSubject.value?.id === id) {
          this.currentServiceSubject.next(updatedService);
        }
      }),
      catchError(error => this.handleError(error, 'Error updating service'))
    );
  }

  /**
   * Delete a service (soft delete)
   */
  deleteService(id: string): Observable<void> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to delete a service',
        status: 401
      }));
    }

    return this.http.delete<void>(`${this.apiUrl}/${id}`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      tap(() => {
        const currentServices = this.servicesSubject.value;
        this.servicesSubject.next(currentServices.filter(s => s.id !== id));
        if (this.currentServiceSubject.value?.id === id) {
          this.currentServiceSubject.next(null);
        }
      }),
      catchError(error => this.handleError(error, 'Error deleting service'))
    );
  }

  /**
   * Update waiting list for a service
   */
  updateWaitingList(id: string, request: UpdateWaitingListDto): Observable<ServiceDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to update waiting list',
        status: 401
      }));
    }

    return this.http.patch<ServiceDto>(`${this.apiUrl}/${id}/waiting-list`, request, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      tap(updatedService => {
        const currentServices = this.servicesSubject.value;
        const index = currentServices.findIndex(s => s.id === id);
        if (index !== -1) {
          currentServices[index] = updatedService;
          this.servicesSubject.next([...currentServices]);
        }
        if (this.currentServiceSubject.value?.id === id) {
          this.currentServiceSubject.next(updatedService);
        }
      }),
      catchError(error => this.handleError(error, 'Error updating waiting list'))
    );
  }

  // =========================================================================
  // Utility Methods
  // =========================================================================

  /**
   * Clear current service
   */
  clearCurrentService(): void {
    this.currentServiceSubject.next(null);
  }

  /**
   * Clear all services cache
   */
  clearServicesCache(): void {
    this.servicesSubject.next([]);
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

    console.error(`Service Service Error [${error.status}]:`, errorMessage, error);
    return throwError(() => apiError);
  }
}
