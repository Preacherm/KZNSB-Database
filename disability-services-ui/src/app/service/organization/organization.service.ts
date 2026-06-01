import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { map, catchError, retry, timeout } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service'; // Import your AuthService

export interface OrganizationDto {
  id: string;
  name: string;
  type: string;
  province?: Province;
  district?: string;
  municipality?: string;
  registrationNumber?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
  users: UserSummaryDto[];
  services: ServiceSummaryDto[];
}

export interface OrganizationSummaryDto {
  id: string;
  name: string;
  type: string;
  province?: string;
}

export interface CreateOrganizationRequest {
  name: string;
  type: string;
  province?: string;
  district?: string;
  municipality?: string;
  registrationNumber?: string;
  contactEmail: string;    // Add required contact email
  contactPhone: string;    // Add required contact phone
}

export interface UpdateOrganizationRequest {
  name: string;
  province?: string; // Changed from Province enum to string
  district?: string;
  municipality?: string;
  registrationNumber?: string;
  isActive: boolean;
}

export interface UserSummaryDto {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
}

export interface ServiceSummaryDto {
  id: string;
  name: string;
  category: string;
  isActive: boolean;
}

export interface ApiError {
  message: string;
  errors?: { [key: string]: string[] };
  status?: number;
  originalError?: any;
}

export enum Province {
  EasternCape = 'EasternCape',
  FreeState = 'FreeState',
  Gauteng = 'Gauteng',
  KwaZuluNatal = 'KwaZuluNatal',
  Limpopo = 'Limpopo',
  Mpumalanga = 'Mpumalanga',
  NorthWest = 'NorthWest',
  NorthernCape = 'NorthernCape',
  WesternCape = 'WesternCape'
}

export enum OrganizationType {
  NPO = 'NPO',
  Government = 'Government',
  HealthcareFacility = 'HealthcareFacility',
  EducationalInstitution = 'EducationalInstitution',
  CommunityBasedOrganization = 'CommunityBasedOrganization',
  PrivateServiceProvider = 'PrivateServiceProvider'
}

@Injectable({
  providedIn: 'root'
})
export class OrganizationService {
  private readonly apiUrl = `${environment.apiUrl}/organizations`;
  private readonly defaultTimeout = 30000; // 30 seconds
  private readonly maxRetries = 2;

  constructor(
    private http: HttpClient,
    private authService: AuthService // Inject AuthService
  ) {}

  // Helper method to get authenticated headers
  private getHttpOptions() {
    return {
      headers: this.authService.getAuthHeaders()
    };
  }

  getAllOrganizations(searchParams?: any): Observable<OrganizationDto[]> {
    let params = new HttpParams();
    
    if (searchParams) {
      Object.keys(searchParams).forEach(key => {
        if (searchParams[key] !== null && searchParams[key] !== undefined && searchParams[key] !== '') {
          params = params.set(key, searchParams[key].toString());
        }
      });
    }

    const options = {
      ...this.getHttpOptions(),
      params: params
    };

    return this.http.get<OrganizationDto[]>(this.apiUrl, options)
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        catchError(this.handleError.bind(this))
      );
  }

  getOrganizationById(id: string): Observable<OrganizationDto> {
    if (!id) {
      return throwError(() => ({ message: 'Organization ID is required' }));
    }

    return this.http.get<OrganizationDto>(`${this.apiUrl}/${id}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        catchError(this.handleError.bind(this))
      );
  }

  getOrganizationsByType(type: string): Observable<OrganizationDto[]> {
    if (!type) {
      return throwError(() => ({ message: 'Organization type is required' }));
    }

    return this.http.get<OrganizationDto[]>(`${this.apiUrl}/by-type/${type}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        catchError(this.handleError.bind(this))
      );
  }

  getOrganizationsByProvince(province: string): Observable<OrganizationDto[]> {
    if (!province) {
      return throwError(() => ({ message: 'Province is required' }));
    }

    return this.http.get<OrganizationDto[]>(`${this.apiUrl}/by-province/${province}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        catchError(this.handleError.bind(this))
      );
  }

  createOrganization(organization: CreateOrganizationRequest): Observable<OrganizationDto> {
    // Check if user is authenticated
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ 
        message: 'You must be logged in to create an organization',
        status: 401 
      }));
    }

    // Client-side validation
    const validationError = this.validateCreateRequest(organization);
    if (validationError) {
      return throwError(() => ({ message: validationError, status: 400 }));
    }

    // Clean the request data
    const cleanedRequest = this.cleanCreateRequest(organization);

    return this.http.post<OrganizationDto>(this.apiUrl, cleanedRequest, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(this.handleError.bind(this))
      );
  }

  updateOrganization(id: string, organization: UpdateOrganizationRequest): Observable<OrganizationDto> {
    if (!id) {
      return throwError(() => ({ message: 'Organization ID is required' }));
    }

    // Check if user is authenticated
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ 
        message: 'You must be logged in to update an organization',
        status: 401 
      }));
    }

    // Client-side validation
    const validationError = this.validateUpdateRequest(organization);
    if (validationError) {
      return throwError(() => ({ message: validationError, status: 400 }));
    }

    // Clean the request data
    const cleanedRequest = this.cleanUpdateRequest(organization);

    return this.http.put<OrganizationDto>(`${this.apiUrl}/${id}`, cleanedRequest, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(this.handleError.bind(this))
      );
  }

  deactivateOrganization(id: string): Observable<void> {
    if (!id) {
      return throwError(() => ({ message: 'Organization ID is required' }));
    }

    // Check if user is authenticated
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ 
        message: 'You must be logged in to deactivate an organization',
        status: 401 
      }));
    }

    return this.http.delete<void>(`${this.apiUrl}/${id}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(this.handleError.bind(this))
      );
  }

  // Validation methods
  private validateCreateRequest(request: CreateOrganizationRequest): string | null {
    if (!request.name || request.name.trim().length === 0) {
      return 'Organization name is required';
    }
  
    if (request.name.trim().length > 200) { // Updated to 200
      return 'Organization name cannot exceed 200 characters';
    }
  
    if (!request.type || request.type.trim().length === 0) {
      return 'Organization type is required';
    }
  
    if (!this.isValidOrganizationType(request.type)) {
      return 'Invalid organization type';
    }
  
    // Add contact field validation
    if (!request.contactEmail || request.contactEmail.trim().length === 0) {
      return 'Contact email is required';
    }
  
    if (!request.contactPhone || request.contactPhone.trim().length === 0) {
      return 'Contact phone is required';
    }
  
    if (request.district && request.district.length > 100) {
      return 'District name cannot exceed 100 characters';
    }
  
    if (request.municipality && request.municipality.length > 100) {
      return 'Municipality name cannot exceed 100 characters';
    }
  
    if (request.registrationNumber && request.registrationNumber.length > 50) {
      return 'Registration number cannot exceed 50 characters';
    }
  
    return null;
  }

  private validateUpdateRequest(request: UpdateOrganizationRequest): string | null {
    if (!request.name || request.name.trim().length === 0) {
      return 'Organization name is required';
    }

    if (request.name.trim().length > 100) {
      return 'Organization name cannot exceed 100 characters';
    }

    if (request.district && request.district.length > 100) {
      return 'District name cannot exceed 100 characters';
    }

    if (request.municipality && request.municipality.length > 100) {
      return 'Municipality name cannot exceed 100 characters';
    }

    if (request.registrationNumber && request.registrationNumber.length > 50) {
      return 'Registration number cannot exceed 50 characters';
    }

    return null;
  }

  private cleanCreateRequest(request: CreateOrganizationRequest): CreateOrganizationRequest {
    return {
      name: request.name.trim(),
      type: request.type.trim(),
      province: request.province || undefined,
      district: request.district?.trim() || undefined,
      municipality: request.municipality?.trim() || undefined,
      registrationNumber: request.registrationNumber?.trim() || undefined,
      contactEmail: request.contactEmail.trim(),  // Add this
      contactPhone: request.contactPhone.trim()   // Add this
    };
  }

  private cleanUpdateRequest(request: UpdateOrganizationRequest): UpdateOrganizationRequest {
    return {
      name: request.name.trim(),
      province: request.province || undefined, // Keep as string
      district: request.district?.trim() || undefined,
      municipality: request.municipality?.trim() || undefined,
      registrationNumber: request.registrationNumber?.trim() || undefined,
      isActive: request.isActive
    };
  }

  private isValidOrganizationType(type: string): boolean {
    return Object.values(OrganizationType).includes(type as OrganizationType);
  }

  // Helper methods
  getProvinceOptions(): Array<{value: Province, label: string}> {
    return [
      { value: Province.EasternCape, label: 'Eastern Cape' },
      { value: Province.FreeState, label: 'Free State' },
      { value: Province.Gauteng, label: 'Gauteng' },
      { value: Province.KwaZuluNatal, label: 'KwaZulu-Natal' },
      { value: Province.Limpopo, label: 'Limpopo' },
      { value: Province.Mpumalanga, label: 'Mpumalanga' },
      { value: Province.NorthWest, label: 'North West' },
      { value: Province.NorthernCape, label: 'Northern Cape' },
      { value: Province.WesternCape, label: 'Western Cape' }
    ];
  }

  getOrganizationTypeOptions(): Array<{value: OrganizationType, label: string}> {
    return [
      { value: OrganizationType.NPO, label: 'Non-Profit Organization (NPO)' },
      { value: OrganizationType.Government, label: 'Government Department' },
      { value: OrganizationType.HealthcareFacility, label: 'Healthcare Facility' },
      { value: OrganizationType.EducationalInstitution, label: 'Educational Institution' },
      { value: OrganizationType.CommunityBasedOrganization, label: 'Community-Based Organization' },
      { value: OrganizationType.PrivateServiceProvider, label: 'Private Service Provider' }
    ];
  }

  getProvinceLabel(province: Province): string {
    const option = this.getProvinceOptions().find(p => p.value === province);
    return option?.label || province.toString();
  }

  getOrganizationTypeLabel(type: OrganizationType): string {
    const option = this.getOrganizationTypeOptions().find(t => t.value === type);
    return option?.label || type.toString();
  }

  // Check if organization name exists (for validation)
  checkOrganizationNameExists(name: string, excludeId?: string): Observable<boolean> {
    let params = new HttpParams().set('name', name.trim());
    if (excludeId) {
      params = params.set('excludeId', excludeId);
    }

    const options = {
      ...this.getHttpOptions(),
      params: params
    };

    return this.http.get<{ exists: boolean }>(`${this.apiUrl}/check-name`, options)
      .pipe(
        map(response => response.exists),
        timeout(this.defaultTimeout),
        catchError(() => throwError(() => ({ message: 'Failed to validate organization name' })))
      );
  }

  // Check if registration number exists (for validation)
  checkRegistrationNumberExists(registrationNumber: string, excludeId?: string): Observable<boolean> {
    let params = new HttpParams().set('registrationNumber', registrationNumber.trim());
    if (excludeId) {
      params = params.set('excludeId', excludeId);
    }

    const options = {
      ...this.getHttpOptions(),
      params: params
    };

    return this.http.get<{ exists: boolean }>(`${this.apiUrl}/check-registration`, options)
      .pipe(
        map(response => response.exists),
        timeout(this.defaultTimeout),
        catchError(() => throwError(() => ({ message: 'Failed to validate registration number' })))
      );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    console.error('Organization Service Error:', error);

    let errorMessage = 'An unexpected error occurred';
    let apiError: ApiError = {
      message: errorMessage,
      status: error.status,
      originalError: error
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
            // Model validation errors
            apiError.errors = error.error.errors;
            const errorMessages = Object.keys(error.error.errors)
              .map(key => error.error.errors[key].join(', '))
              .join('; ');
            errorMessage = `Validation error: ${errorMessages}`;
          } else {
            errorMessage = error.error?.message || 'Invalid request data';
          }
          break;
        case 401:
          errorMessage = 'You are not authorized to perform this action. Please log in again.';
          // Optionally redirect to login
          this.authService.logout();
          break;
        case 403:
          errorMessage = 'You do not have permission to perform this action.';
          break;
        case 404:
          errorMessage = 'The requested organization was not found.';
          break;
        case 409:
          errorMessage = error.error?.message || 'An organization with this information already exists.';
          break;
        case 422:
          errorMessage = error.error?.message || 'The provided data is invalid.';
          break;
        case 500:
          errorMessage = 'An internal server error occurred. Please try again later.';
          break;
        case 503:
          errorMessage = 'The service is temporarily unavailable. Please try again later.';
          break;
        default:
          if (error.error?.message) {
            errorMessage = error.error.message;
          } else {
            errorMessage = `Server error (${error.status}): ${error.statusText}`;
          }
      }
      
      apiError.message = errorMessage;
    }

    return throwError(() => apiError);
  }
}