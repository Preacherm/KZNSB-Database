import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { map, catchError, retry, timeout, tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service';

// DTOs and Interfaces
export interface PersonDto {
  id: string;
  firstName: string;
  lastName: string;
  title?: string;
  fullName: string;
  idNumber?: string;
  dateOfBirth?: Date | null;
  age?: number;
  gender?: string;
  race?: string;
  phone?: string;
  email?: string;
  address?: string;
  province?: string;
  district?: string;
  municipality?: string;
  ward?: string;
  emergencyContact?: { [key: string]: string };
  highestQualification?: string;
  consentDataSharing: boolean;
  consentTimestamp?: Date | null;
  createdAt: Date;
  updatedAt: Date;
  assignedWorkerId?: string;
  assignedWorkerName?: string;
  disabilityProfiles: DisabilityProfileDto[];
  activeCases: CaseSummaryDto[];
  activeCasesCount: number;
}

export const DEFAULT_PERSON_DTO: PersonDto = {
  id: '',
  firstName: '',
  lastName: '',
  title: '',
  fullName: '',
  idNumber: '',
  dateOfBirth: null,
  age: 0,
  gender: '',
  race: '',
  phone: '',
  email: '',
  address: '',
  province: '',
  district: '',
  municipality: '',
  ward: '',
  emergencyContact: {},
  highestQualification: '',
  consentDataSharing: false,
  consentTimestamp: null,
  createdAt: new Date(),
  updatedAt: new Date(),
  assignedWorkerId: undefined,
  assignedWorkerName: undefined,
  disabilityProfiles: [],
  activeCases: [],
  activeCasesCount: 0
};

export interface PersonSummaryDto {
  id: string;
  fullName: string;
  title?: string;
  race?: string;
  province?: string;
  activeCasesCount: number;
  disabilityTypes: string[];
  highestQualification?: string;
  assignedWorkerName?: string;
  lastUpdated: Date;
}

export interface PersonLookupDto {
  id: string;
  fullName: string;
  title?: string;
  idNumber?: string;
  province?: string;
  race?: string;
}

export interface DisabilityProfileDto {
  id: string;
  personId: string;
  disabilityType: DisabilityType;
  severity: DisabilitySeverity;
  diagnosisDate?: Date;
  diagnosedBy?: string;
  description?: string;
  functionalLimitations?: string[];
  assistiveDevices?: string[];
  isPrimary: boolean;
  createdAt: Date;
  updatedAt: Date;
}

export interface CaseSummaryDto {
  id: string;
  caseNumber: string;
  title: string;
  status: string;
  priority: string;
  openedDate: Date;
  primaryWorker: string;
}

export interface CreatePersonRequest {
  firstName: string;
  lastName: string;
  title?: string;
  idNumber?: string;
  dateOfBirth?: Date;
  gender?: string;
  race?: string;
  phone?: string;
  email?: string;
  address?: string;
  province?: string;
  district?: string;
  municipality?: string;
  ward?: string;
  emergencyContact?: { [key: string]: string };
  highestQualification?: string;
  consentDataSharing: boolean;
  assignedWorkerId?: string;
  disabilityProfiles?: CreateDisabilityProfileRequest[];
}

export interface UpdatePersonRequest {
  firstName?: string;
  lastName?: string;
  title?: string;
  idNumber?: string;
  dateOfBirth?: Date;
  gender?: string;
  race?: string;
  phone?: string;
  email?: string;
  address?: string;
  province?: string;
  district?: string;
  municipality?: string;
  ward?: string;
  emergencyContact?: { [key: string]: string };
  highestQualification?: string;
  assignedWorkerId?: string;
  disabilityProfiles?: CreateDisabilityProfileRequest[];
}

export interface CreateDisabilityProfileRequest {
  disabilityType: DisabilityType;
  severity: DisabilitySeverity;
  diagnosisDate?: Date;
  diagnosedBy?: string;
  description?: string;
  functionalLimitations?: string[];
  assistiveDevices?: string[];
  isPrimary: boolean;
}

export interface PersonSearchRequest {
  searchTerm?: string;
  province?: string;
  disabilityType?: DisabilityType;
  hasActiveCases?: boolean;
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

export interface GrantConsentRequest {
  permissions: ConsentPermissionRequest[];
}

export interface ConsentPermissionRequest {
  userId?: string;
  organizationId?: string;
  permissionType: string;
  dataCategories: string[];
  expiryDate?: Date;
}

export interface RevokeConsentRequest {
  consentId: string;
  reason: string;
}

export enum DisabilityType {
  Blind = 'Blind',
  PartiallySighted = 'PartiallySighted',
  PartiallyBlind = 'PartiallyBlind',
  Deaf = 'Deaf',
  PhysicallyDisabled = 'PhysicallyDisabled',
  Autism = 'Autism',
  BlindAndDeaf = 'BlindAndDeaf',
  IntellectualImpairment = 'IntellectualImpairment',
  Other = 'Other'
}

export enum DisabilitySeverity {
  Mild = 'Mild',
  Moderate = 'Moderate',
  Severe = 'Severe',
  Profound = 'Profound'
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

export enum Race {
  Black = 'Black',
  White = 'White',
  Coloured = 'Coloured',
  Indian = 'Indian',
  Asian = 'Asian',
  Other = 'Other'
}

export enum Qualification {
  NoFormalEducation = 'NoFormalEducation',
  PreSchool = 'PreSchool',
  Grade7 = 'Grade7',
  Grade9 = 'Grade9',
  Grade11 = 'Grade11',
  NationalSeniorCertificate = 'NationalSeniorCertificate',
  HigherCertificate = 'HigherCertificate',
  NationalDiploma = 'NationalDiploma',
  AdvancedDiploma = 'AdvancedDiploma',
  BachelorsDegree = 'BachelorsDegree',
  HonoursDegree = 'HonoursDegree',
  MastersDegree = 'MastersDegree',
  Doctorate = 'Doctorate',
  Other = 'Other'
}

export interface ApiError {
  message: string;
  errors?: { [key: string]: string[] };
  status?: number;
}

export interface ClientImportResultDto {
  totalRows: number;
  importedCount: number;
  failedCount: number;
  errors: ClientImportRowErrorDto[];
}

export interface ClientImportRowErrorDto {
  rowNumber: number;
  idNumber?: string;
  name?: string;
  error: string;
}

@Injectable({
  providedIn: 'root'
})
export class PersonService {
  private readonly apiUrl = `${environment.apiUrl}/persons`;
  private readonly defaultTimeout = 30000;
  private readonly maxRetries = 2;

  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) {}

  private getHttpOptions() {
    return {
      headers: this.authService.getAuthHeaders()
    };
  }

  // Search persons with filters and pagination
  checkIdNumberExists(idNumber: string, excludePersonId?: string): Observable<{ exists: boolean }> {
    let url = `${this.apiUrl}/check-id-number/${idNumber}`;
    if (excludePersonId) {
      url += `?excludePersonId=${excludePersonId}`;
    }
    return this.http.get<{ exists: boolean }>(url, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      catchError(error => this.handleError(error, 'Error checking ID number'))
    );
  }

  searchPersons(request: PersonSearchRequest): Observable<PagedResult<PersonDto>> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({ 
        message: 'You must be logged in to search persons',
        status: 401 
      }));
    }

    let params = new HttpParams();
    
    if (request.searchTerm?.trim()) {
      params = params.set('searchTerm', request.searchTerm.trim());
    }
    if (request.province) {
      params = params.set('province', request.province);
    }
    if (request.disabilityType) {
      params = params.set('disabilityType', request.disabilityType);
    }
    if (request.hasActiveCases !== undefined) {
      params = params.set('hasActiveCases', request.hasActiveCases.toString());
    }
    
    const page = request.page || 1;
    const pageSize = request.pageSize || 20;
    params = params.set('page', page.toString());
    params = params.set('pageSize', pageSize.toString());

    return this.http.get<PagedResult<PersonDto>>(this.apiUrl, {
      ...this.getHttpOptions(),
      params: params
    }).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      catchError(error => this.handleError(error, 'Error searching persons'))
    );
  }

  // Get person by ID
  getPersonById(id: string): Observable<PersonDto> {
    if (!id?.trim()) {
      return throwError(() => ({ message: 'Person ID is required', status: 400 }));
    }

    return this.http.get<PersonDto>(`${this.apiUrl}/${id}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        retry(this.maxRetries),
        catchError(error => this.handleError(error, `Error fetching person ${id}`))
      );
  }

  // Create new person
  createPerson(request: CreatePersonRequest): Observable<PersonDto> {
    const validationError = this.validateCreateRequest(request);
    if (validationError) {
      return throwError(() => ({ message: validationError, status: 400 }));
    }

    const cleanedRequest = this.cleanCreateRequest(request);

    return this.http.post<PersonDto>(this.apiUrl, cleanedRequest, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(error => this.handleError(error, 'Error creating person'))
      );
  }

  downloadImportTemplate(): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/import-template`, {
      headers: this.authService.getAuthHeaders(),
      responseType: 'blob'
    }).pipe(
      timeout(this.defaultTimeout),
      catchError(error => this.handleError(error, 'Error downloading client import template'))
    );
  }

  importPersons(file: File): Observable<ClientImportResultDto> {
    if (!file) {
      return throwError(() => ({ message: 'Please choose an Excel file to import', status: 400 }));
    }

    const formData = new FormData();
    formData.append('file', file, file.name);

    return this.http.post<ClientImportResultDto>(`${this.apiUrl}/import`, formData, {
      headers: this.authService.getAuthHeaders().delete('Content-Type')
    }).pipe(
      timeout(120000),
      catchError(error => this.handleError(error, 'Error importing clients'))
    );
  }

  // Update person
  updatePerson(id: string, request: UpdatePersonRequest): Observable<PersonDto> {
    if (!id?.trim()) {
      return throwError(() => ({ message: 'Person ID is required', status: 400 }));
    }

    const validationError = this.validateUpdateRequest(request);
    if (validationError) {
      return throwError(() => ({ message: validationError, status: 400 }));
    }

    const cleanedRequest = this.cleanUpdateRequest(request);

    return this.http.put<PersonDto>(`${this.apiUrl}/${id}`, cleanedRequest, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(error => this.handleError(error, `Error updating person ${id}`))
      );
  }

  // Delete person (admin only)
  deletePerson(id: string): Observable<void> {
    if (!id?.trim()) {
      return throwError(() => ({ message: 'Person ID is required', status: 400 }));
    }

    return this.http.delete<void>(`${this.apiUrl}/${id}`, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(error => this.handleError(error, `Error deleting person ${id}`))
      );
  }

  // Grant data consent
  grantConsent(id: string, request: GrantConsentRequest): Observable<void> {
    if (!id?.trim()) {
      return throwError(() => ({ message: 'Person ID is required', status: 400 }));
    }

    return this.http.post<void>(`${this.apiUrl}/${id}/consent`, request, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(error => this.handleError(error, `Error granting consent for person ${id}`))
      );
  }

  // Revoke data consent
  revokeConsent(id: string, request: RevokeConsentRequest): Observable<void> {
    if (!id?.trim()) {
      return throwError(() => ({ message: 'Person ID is required', status: 400 }));
    }

    return this.http.post<void>(`${this.apiUrl}/${id}/revoke-consent`, request, this.getHttpOptions())
      .pipe(
        timeout(this.defaultTimeout),
        catchError(error => this.handleError(error, `Error revoking consent for person ${id}`))
      );
  }

  // Assign or reassign a person to a worker
  assignWorker(personId: string, workerId: string | null): Observable<PersonDto> {
    if (!personId?.trim()) {
      return throwError(() => ({ message: 'Person ID is required', status: 400 }));
    }

    return this.http.patch<PersonDto>(
      `${this.apiUrl}/${personId}/assign-worker`,
      { workerId },
      this.getHttpOptions()
    ).pipe(
      timeout(this.defaultTimeout),
      catchError(error => this.handleError(error, `Error assigning worker to person ${personId}`))
    );
  }

  // Lookup persons for autocomplete
  lookupPersons(term: string): Observable<PersonLookupDto[]> {
    if (!term?.trim() || term.length < 2) {
      return throwError(() => ({ message: 'Search term must be at least 2 characters', status: 400 }));
    }

    const params = new HttpParams().set('term', term.trim());

    return this.http.get<PersonLookupDto[]>(`${this.apiUrl}/lookup`, {
      ...this.getHttpOptions(),
      params: params
    }).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      catchError(error => this.handleError(error, 'Error looking up persons'))
    );
  }

  // Validation methods
  private validateCreateRequest(request: CreatePersonRequest): string | null {
    if (!request.firstName?.trim()) {
      return 'First name is required';
    }
    if (!request.lastName?.trim()) {
      return 'Last name is required';
    }
    if (request.firstName.trim().length > 50) {
      return 'First name cannot exceed 50 characters';
    }
    if (request.lastName.trim().length > 50) {
      return 'Last name cannot exceed 50 characters';
    }
    if (request.email && !this.isValidEmail(request.email)) {
      return 'Please enter a valid email address';
    }
    if (request.idNumber && !this.isValidSouthAfricanId(request.idNumber)) {
      return 'Please enter a valid South African ID number';
    }
    if (request.phone && !this.isValidPhoneNumber(request.phone)) {
      return 'Please enter a valid phone number';
    }
    return null;
  }

  private validateUpdateRequest(request: UpdatePersonRequest): string | null {
    return this.validateCreateRequest(request as CreatePersonRequest);
  }

  private cleanCreateRequest(request: CreatePersonRequest): CreatePersonRequest {
    return {
      ...request,
      firstName: this.capitalizeFirstLetter(request.firstName.trim()),
      lastName: this.capitalizeFirstLetter(request.lastName.trim()),
      title: request.title?.trim() || undefined,
      email: request.email?.trim().toLowerCase() || undefined,
      phone: request.phone?.trim() || undefined,
      address: request.address?.trim() || undefined,
      idNumber: request.idNumber?.trim() || undefined,
      race: request.race || undefined,
      highestQualification: request.highestQualification || undefined
    };
  }

  private cleanUpdateRequest(request: UpdatePersonRequest): UpdatePersonRequest {
    return this.cleanCreateRequest(request as CreatePersonRequest) as UpdatePersonRequest;
  }

  // Utility methods
  isValidEmail(email: string): boolean {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
  }

  isValidSouthAfricanId(idNumber: string): boolean {
    // South African ID validation (basic check)
    const idRegex = /^[0-9]{13}$/;
    return idRegex.test(idNumber);
  }

  isValidPhoneNumber(phone: string): boolean {
    // South African phone number validation
    const phoneRegex = /^(\+27|0)[0-9]{9}$/;
    return phoneRegex.test(phone.replace(/\s/g, ''));
  }

  private capitalizeFirstLetter(text: string): string {
    return text.charAt(0).toUpperCase() + text.slice(1).toLowerCase();
  }

  // Get enum options for dropdowns
  getDisabilityTypes(): { value: DisabilityType; label: string }[] {
    return Object.values(DisabilityType).map(type => ({
      value: type,
      label: this.getDisabilityTypeLabel(type)
    }));
  }

  getDisabilityTypeLabel(type: string): string {
    const labels: Record<string, string> = {
      [DisabilityType.Blind]: 'Blind',
      [DisabilityType.PartiallySighted]: 'Partially Sighted',
      [DisabilityType.PartiallyBlind]: 'Partially Blind',
      [DisabilityType.Deaf]: 'Deaf',
      [DisabilityType.PhysicallyDisabled]: 'Physically Disabled',
      [DisabilityType.Autism]: 'Autism',
      [DisabilityType.BlindAndDeaf]: 'Blind and Deaf',
      [DisabilityType.IntellectualImpairment]: 'Intellectual Impairment',
      [DisabilityType.Other]: 'Other',
      Physical: 'Physically Disabled',
      Hearing: 'Deaf',
      Intellectual: 'Intellectual Impairment'
    };
    return labels[type] || type;
  }

  getDisabilitySeverities(): { value: DisabilitySeverity; label: string }[] {
    return Object.values(DisabilitySeverity).map(severity => ({
      value: severity,
      label: severity
    }));
  }

  getProvinces(): { value: Province; label: string }[] {
    const labels: Record<Province, string> = {
      [Province.EasternCape]: 'Eastern Cape',
      [Province.FreeState]: 'Free State',
      [Province.Gauteng]: 'Gauteng',
      [Province.KwaZuluNatal]: 'KwaZulu-Natal',
      [Province.Limpopo]: 'Limpopo',
      [Province.Mpumalanga]: 'Mpumalanga',
      [Province.NorthWest]: 'North West',
      [Province.NorthernCape]: 'Northern Cape',
      [Province.WesternCape]: 'Western Cape'
    };
    return Object.values(Province).map(province => ({
      value: province,
      label: labels[province]
    }));
  }

  getRaces(): { value: Race; label: string }[] {
    return Object.values(Race).map(race => ({
      value: race,
      label: race
    }));
  }

  getQualifications(): { value: Qualification; label: string }[] {
    return [
      { value: Qualification.NoFormalEducation, label: 'No Formal Education' },
      { value: Qualification.PreSchool, label: 'Pre-School (Early Childhood Development)' },
      { value: Qualification.Grade7, label: 'Grade 7 (Completed Primary School)' },
      { value: Qualification.Grade9, label: 'Grade 9 (General Education Certificate)' },
      { value: Qualification.Grade9, label: 'Grade 10 (General Education Certificate)' },
      { value: Qualification.Grade11, label: 'Grade 11 (Incomplete National Senior Certificate)' },
      { value: Qualification.NationalSeniorCertificate, label: 'National Senior Certificate (Grade 12 / Matric) - NQF Level 4' },
      { value: Qualification.HigherCertificate, label: 'Higher Certificate - NQF Level 5' },
      { value: Qualification.NationalDiploma, label: 'National Diploma - NQF Level 6' },
      { value: Qualification.AdvancedDiploma, label: 'Advanced Diploma - NQF Level 6+' },
      { value: Qualification.BachelorsDegree, label: "Bachelor's Degree - NQF Level 7" },
      { value: Qualification.HonoursDegree, label: "Honours Degree - NQF Level 8" },
      { value: Qualification.MastersDegree, label: "Master's Degree - NQF Level 9" },
      { value: Qualification.Doctorate, label: 'Doctorate - NQF Level 10' },
      { value: Qualification.Other, label: 'Other (Foreign / Professional / Unspecified)' }
    ];
  }

  getTitles(): { value: string; label: string }[] {
    return [
      { value: 'Mr.', label: 'Mr.' },
      { value: 'Mrs.', label: 'Mrs.' },
      { value: 'Ms.', label: 'Ms.' },
      { value: 'Miss', label: 'Miss' },
      { value: 'Dr.', label: 'Dr.' },
      { value: 'Prof.', label: 'Prof.' },
      { value: 'Rev.', label: 'Rev.' },
      { value: 'Sir', label: 'Sir' },
      { value: 'Madam', label: 'Madam' }
    ];
  }

  getGenderOptions(): { value: string; label: string }[] {
    return [
      { value: 'Male', label: 'Male' },
      { value: 'Female', label: 'Female' },
      { value: 'Other', label: 'Other' },
      { value: 'PreferNotToSay', label: 'Prefer not to say' }
    ];
  }

  // Error handling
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
          errorMessage = 'The requested person was not found.';
          break;
        case 409:
          errorMessage = error.error?.message || 'A person with this information already exists.';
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
