import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { catchError, retry, timeout, tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service';
import { ServiceCategoryDto } from './service-category.service';

// ============================================================================
// DTOs and Interfaces
// ============================================================================

export interface ServiceTypeDto {
  id: string;
  name: string;
  description?: string;
  icon?: string;
  color?: string;
  displayOrder: number;
  isActive: boolean;
  categoryCount?: number;
  serviceCount?: number;
  categories?: ServiceCategoryDto[];
  createdAt: Date;
  updatedAt?: Date;
}

export interface CreateServiceTypeDto {
  name: string;
  description?: string;
  icon?: string;
  color?: string;
  displayOrder?: number;
  isActive?: boolean;
}

export interface UpdateServiceTypeDto {
  name: string;
  description?: string;
  icon?: string;
  color?: string;
  displayOrder?: number;
  isActive?: boolean;
}

export interface ApiError {
  message: string;
  errors?: { [key: string]: string[] };
  status?: number;
}

// ============================================================================
// Service Type Service
// ============================================================================

@Injectable({
  providedIn: 'root'
})
export class ServiceTypeService {
  private readonly apiUrl = `${environment.apiUrl}/service-types`;
  private readonly defaultTimeout = 30000;
  private readonly maxRetries = 2;

  // BehaviorSubjects for state management
  private serviceTypesSubject = new BehaviorSubject<ServiceTypeDto[]>([]);
  public serviceTypes$ = this.serviceTypesSubject.asObservable();

  private currentServiceTypeSubject = new BehaviorSubject<ServiceTypeDto | null>(null);
  public currentServiceType$ = this.currentServiceTypeSubject.asObservable();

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
  // Service Type Retrieval
  // =========================================================================

  /**
   * Get all service types
   */
  getAllServiceTypes(): Observable<ServiceTypeDto[]> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view service types',
        status: 401
      }));
    }

    return this.http.get<ServiceTypeDto[]>(this.apiUrl, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      tap(serviceTypes => this.serviceTypesSubject.next(serviceTypes)),
      catchError(error => this.handleError(error, 'Error retrieving service types'))
    );
  }

  /**
   * Get service type by ID
   */
  getServiceTypeById(id: string): Observable<ServiceTypeDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view service type details',
        status: 401
      }));
    }

    return this.http.get<ServiceTypeDto>(`${this.apiUrl}/${id}`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      tap(serviceType => this.currentServiceTypeSubject.next(serviceType)),
      catchError(error => this.handleError(error, 'Error retrieving service type'))
    );
  }

  /**
   * Get categories by service type ID
   */
  getCategoriesByServiceType(id: string): Observable<ServiceCategoryDto[]> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view service type categories',
        status: 401
      }));
    }

    return this.http.get<ServiceCategoryDto[]>(`${this.apiUrl}/${id}/categories`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      catchError(error => this.handleError(error, 'Error retrieving categories for service type'))
    );
  }

  // =========================================================================
  // Service Type Management
  // =========================================================================

  /**
   * Create a new service type
   */
  createServiceType(request: CreateServiceTypeDto): Observable<ServiceTypeDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to create a service type',
        status: 401
      }));
    }

    const validationError = this.validateCreateRequest(request);
    if (validationError) {
      return throwError(() => ({
        message: validationError,
        status: 400
      }));
    }

    const cleanedRequest = this.cleanCreateRequest(request);

    return this.http.post<ServiceTypeDto>(this.apiUrl, cleanedRequest, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      tap(serviceType => {
        const currentServiceTypes = this.serviceTypesSubject.value;
        this.serviceTypesSubject.next([...currentServiceTypes, serviceType]);
      }),
      catchError(error => this.handleError(error, 'Error creating service type'))
    );
  }

  /**
   * Update an existing service type
   */
  updateServiceType(id: string, request: UpdateServiceTypeDto): Observable<ServiceTypeDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to update a service type',
        status: 401
      }));
    }

    if (!id?.trim()) {
      return throwError(() => ({
        message: 'Service type ID is required',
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

    return this.http.put<ServiceTypeDto>(`${this.apiUrl}/${id}`, cleanedRequest, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      tap(updatedServiceType => {
        const currentServiceTypes = this.serviceTypesSubject.value;
        const index = currentServiceTypes.findIndex(st => st.id === id);
        if (index !== -1) {
          currentServiceTypes[index] = updatedServiceType;
          this.serviceTypesSubject.next([...currentServiceTypes]);
        }
        if (this.currentServiceTypeSubject.value?.id === id) {
          this.currentServiceTypeSubject.next(updatedServiceType);
        }
      }),
      catchError(error => this.handleError(error, 'Error updating service type'))
    );
  }

  /**
   * Delete a service type
   */
  deleteServiceType(id: string): Observable<void> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to delete a service type',
        status: 401
      }));
    }

    return this.http.delete<void>(`${this.apiUrl}/${id}`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      tap(() => {
        const currentServiceTypes = this.serviceTypesSubject.value;
        this.serviceTypesSubject.next(currentServiceTypes.filter(st => st.id !== id));
        if (this.currentServiceTypeSubject.value?.id === id) {
          this.currentServiceTypeSubject.next(null);
        }
      }),
      catchError(error => this.handleError(error, 'Error deleting service type'))
    );
  }

  // =========================================================================
  // Utility Methods
  // =========================================================================

  /**
   * Get active service types from BehaviorSubject
   */
  getActiveServiceTypes(): ServiceTypeDto[] {
    return this.serviceTypesSubject.value.filter(st => st.isActive);
  }

  /**
   * Clear current service type
   */
  clearCurrentServiceType(): void {
    this.currentServiceTypeSubject.next(null);
  }

  /**
   * Clear all service types cache
   */
  clearServiceTypesCache(): void {
    this.serviceTypesSubject.next([]);
  }

  // =========================================================================
  // Validation Methods
  // =========================================================================

  private validateCreateRequest(request: CreateServiceTypeDto): string | null {
    if (!request.name?.trim()) {
      return 'Service type name is required';
    }
    if (request.name.trim().length > 200) {
      return 'Service type name cannot exceed 200 characters';
    }
    if (request.description && request.description.length > 1000) {
      return 'Description cannot exceed 1000 characters';
    }
    if (request.icon && request.icon.length > 10) {
      return 'Icon cannot exceed 10 characters';
    }
    if (request.color && request.color.length > 20) {
      return 'Color cannot exceed 20 characters';
    }
    if (request.displayOrder !== undefined && request.displayOrder < 0) {
      return 'Display order cannot be negative';
    }
    return null;
  }

  private validateUpdateRequest(request: UpdateServiceTypeDto): string | null {
    if (!request.name?.trim()) {
      return 'Service type name is required';
    }
    if (request.name.trim().length > 200) {
      return 'Service type name cannot exceed 200 characters';
    }
    if (request.description !== undefined && request.description !== null) {
      if (request.description!.length > 1000) {
        return 'Description cannot exceed 1000 characters';
      }
    }
    if (request.icon !== undefined && request.icon !== null) {
      if (request.icon!.length > 10) {
        return 'Icon cannot exceed 10 characters';
      }
    }
    if (request.color !== undefined && request.color !== null) {
      if (request.color!.length > 20) {
        return 'Color cannot exceed 20 characters';
      }
    }
    if (request.displayOrder !== undefined && request.displayOrder !== null) {
      if (request.displayOrder! < 0) {
        return 'Display order cannot be negative';
      }
    }
    return null;
  }

  private cleanCreateRequest(request: CreateServiceTypeDto): CreateServiceTypeDto {
    return {
      name: request.name.trim(),
      description: request.description?.trim() || undefined,
      icon: request.icon?.trim() || undefined,
      color: request.color?.trim() || undefined,
      displayOrder: request.displayOrder ?? 0,
      isActive: request.isActive ?? true
    };
  }

  private cleanUpdateRequest(request: UpdateServiceTypeDto): UpdateServiceTypeDto {
    return {
      name: request.name.trim(),
      description: request.description?.trim() || undefined,
      icon: request.icon?.trim() || undefined,
      color: request.color?.trim() || undefined,
      displayOrder: request.displayOrder,
      isActive: request.isActive
    };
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
      // Client-side error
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
          this.authService.logout();
          break;
        case 403:
          errorMessage = 'You do not have permission to perform this action.';
          break;
        case 404:
          errorMessage = 'The requested service type was not found.';
          break;
        case 409:
          errorMessage = error.error?.message || 'A service type with this name already exists.';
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
