import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { catchError, retry, timeout, tap, map } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth.service';

// ============================================================================
// DTOs and Interfaces
// ============================================================================

export interface ServiceCategoryDto {
  id: string;
  name: string;
  description?: string;
  parentCategoryId?: string;
  parentCategoryName?: string;
  serviceTypeId?: string;
  serviceTypeName?: string;
  icon?: string;
  color?: string;
  displayOrder: number;
  isActive: boolean;
  servicesCount?: number;
  subCategories?: ServiceCategoryDto[];
  createdAt: Date;
  updatedAt?: Date;
}

export interface ServiceCategoryHierarchyDto {
  id: string;
  name: string;
  description?: string;
  icon?: string;
  color?: string;
  displayOrder: number;
  servicesCount?: number;
  children?: ServiceCategoryHierarchyDto[];
}

export interface ServiceCategorySummaryDto {
  id: string;
  name: string;
  parentCategoryName?: string;
  servicesCount?: number;
}

export interface CreateServiceCategoryDto {
  name: string;
  description?: string;
  parentCategoryId?: string;
  serviceTypeId?: string | null;
  icon?: string;
  color?: string;
  displayOrder?: number;
  isActive?: boolean;
}

export interface UpdateServiceCategoryDto {
  name?: string;
  description?: string;
  parentCategoryId?: string;
  serviceTypeId?: string | null;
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

export type Guid = string;

// ============================================================================
// Service Category Service
// ============================================================================

@Injectable({
  providedIn: 'root'
})
export class ServiceCategoryService {
  private readonly apiUrl = `${environment.apiUrl}/service-categories`;
  private readonly defaultTimeout = 30000;
  private readonly maxRetries = 2;

  // BehaviorSubjects for state management
  private categoriesSubject = new BehaviorSubject<ServiceCategoryDto[]>([]);
  public categories$ = this.categoriesSubject.asObservable();

  private categoryHierarchySubject = new BehaviorSubject<ServiceCategoryHierarchyDto[]>([]);
  public categoryHierarchy$ = this.categoryHierarchySubject.asObservable();

  private currentCategorySubject = new BehaviorSubject<ServiceCategoryDto | null>(null);
  public currentCategory$ = this.currentCategorySubject.asObservable();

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
  // Category Retrieval
  // =========================================================================

  /**
   * Get all service categories
   */
  getAllCategories(): Observable<ServiceCategoryDto[]> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view service categories',
        status: 401
      }));
    }

    return this.http.get<ServiceCategoryDto[]>(this.apiUrl, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      tap(categories => this.categoriesSubject.next(categories)),
      catchError(error => this.handleError(error, 'Error retrieving service categories'))
    );
  }

  /**
   * Get category by ID
   */
  getCategoryById(id: string): Observable<ServiceCategoryDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view category details',
        status: 401
      }));
    }

    return this.http.get<ServiceCategoryDto>(`${this.apiUrl}/${id}`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      tap(category => this.currentCategorySubject.next(category)),
      catchError(error => this.handleError(error, 'Error retrieving category'))
    );
  }

  /**
   * Get categories by parent category ID
   */
  getCategoriesByParent(parentId?: string): Observable<ServiceCategoryDto[]> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view categories',
        status: 401
      }));
    }

    const url = parentId
      ? `${this.apiUrl}/parent/${parentId}`
      : `${this.apiUrl}/parent/root`;

    return this.http.get<ServiceCategoryDto[]>(url, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      catchError(error => this.handleError(error, 'Error retrieving categories by parent'))
    );
  }

  /**
   * Get category hierarchy (tree structure)
   */
  getCategoryHierarchy(): Observable<ServiceCategoryHierarchyDto[]> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to view category hierarchy',
        status: 401
      }));
    }

    return this.http.get<ServiceCategoryHierarchyDto[]>(`${this.apiUrl}/hierarchy`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      retry(this.maxRetries),
      tap(hierarchy => this.categoryHierarchySubject.next(hierarchy)),
      catchError(error => this.handleError(error, 'Error retrieving category hierarchy'))
    );
  }

  // =========================================================================
  // Category Management
  // =========================================================================

  /**
   * Create a new service category
   */
  createCategory(request: CreateServiceCategoryDto): Observable<ServiceCategoryDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to create a category',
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

    return this.http.post<ServiceCategoryDto>(this.apiUrl, cleanedRequest, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      tap(category => {
        const currentCategories = this.categoriesSubject.value;
        this.categoriesSubject.next([...currentCategories, category]);
      }),
      catchError(error => this.handleError(error, 'Error creating category'))
    );
  }

  /**
   * Update an existing category
   */
  updateCategory(id: string, request: UpdateServiceCategoryDto): Observable<ServiceCategoryDto> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to update a category',
        status: 401
      }));
    }

    if (!id?.trim()) {
      return throwError(() => ({
        message: 'Category ID is required',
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

    return this.http.put<ServiceCategoryDto>(`${this.apiUrl}/${id}`, cleanedRequest, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      tap(updatedCategory => {
        const currentCategories = this.categoriesSubject.value;
        const index = currentCategories.findIndex(c => c.id === id);
        if (index !== -1) {
          currentCategories[index] = updatedCategory;
          this.categoriesSubject.next([...currentCategories]);
        }
        if (this.currentCategorySubject.value?.id === id) {
          this.currentCategorySubject.next(updatedCategory);
        }
      }),
      catchError(error => this.handleError(error, 'Error updating category'))
    );
  }

  /**
   * Delete a category
   */
  deleteCategory(id: string): Observable<void> {
    if (!this.authService.isAuthenticated()) {
      return throwError(() => ({
        message: 'You must be logged in to delete a category',
        status: 401
      }));
    }

    return this.http.delete<void>(`${this.apiUrl}/${id}`, this.getHttpOptions()).pipe(
      timeout(this.defaultTimeout),
      tap(() => {
        const currentCategories = this.categoriesSubject.value;
        this.categoriesSubject.next(currentCategories.filter(c => c.id !== id));
        if (this.currentCategorySubject.value?.id === id) {
          this.currentCategorySubject.next(null);
        }
      }),
      catchError(error => this.handleError(error, 'Error deleting category'))
    );
  }

  // =========================================================================
  // Utility Methods
  // =========================================================================

  /**
   * Get category summary for dropdowns
   */
  getCategorySummaries(): Observable<ServiceCategorySummaryDto[]> {
    return this.getAllCategories().pipe(
      tap(categories => categories.map(cat => ({
        id: cat.id,
        name: cat.name,
        parentCategoryName: cat.parentCategoryName,
        servicesCount: cat.servicesCount
      }) as ServiceCategorySummaryDto))
    );
  }

  /**
   * Clear current category
   */
  clearCurrentCategory(): void {
    this.currentCategorySubject.next(null);
  }

  /**
   * Clear all categories cache
   */
  clearCategoriesCache(): void {
    this.categoriesSubject.next([]);
    this.categoryHierarchySubject.next([]);
  }

  // =========================================================================
  // Validation Methods
  // =========================================================================

  private validateCreateRequest(request: CreateServiceCategoryDto): string | null {
    if (!request.name?.trim()) {
      return 'Category name is required';
    }
    if (request.name.trim().length > 200) {
      return 'Category name cannot exceed 200 characters';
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

  private validateUpdateRequest(request: UpdateServiceCategoryDto): string | null {
    if (request.name !== undefined && request.name !== null) {
      if (!request.name.trim()) {
        return 'Category name cannot be empty';
      }
      if (request.name.trim().length > 200) {
        return 'Category name cannot exceed 200 characters';
      }
    }
    if (request.description !== undefined && request.description !== null) {
      if (request.description.length > 1000) {
        return 'Description cannot exceed 1000 characters';
      }
    }
    if (request.icon !== undefined && request.icon !== null) {
      if (request.icon.length > 10) {
        return 'Icon cannot exceed 10 characters';
      }
    }
    if (request.color !== undefined && request.color !== null) {
      if (request.color.length > 20) {
        return 'Color cannot exceed 20 characters';
      }
    }
    if (request.displayOrder !== undefined && request.displayOrder !== null) {
      if (request.displayOrder < 0) {
        return 'Display order cannot be negative';
      }
    }
    return null;
  }

  private cleanCreateRequest(request: CreateServiceCategoryDto): CreateServiceCategoryDto {
    return {
      name: request.name.trim(),
      description: request.description?.trim() || undefined,
      parentCategoryId: request.parentCategoryId?.trim() || undefined,
      serviceTypeId: request.serviceTypeId?.trim() || null,
      icon: request.icon?.trim() || undefined,
      color: request.color?.trim() || undefined,
      displayOrder: request.displayOrder ?? 0,
      isActive: request.isActive ?? true
    };
  }

  private cleanUpdateRequest(request: UpdateServiceCategoryDto): UpdateServiceCategoryDto {
    const cleaned: UpdateServiceCategoryDto = {};

    if (request.name !== undefined) {
      cleaned.name = request.name?.trim() || undefined;
    }
    if (request.description !== undefined) {
      cleaned.description = request.description?.trim() || undefined;
    }
    if (request.parentCategoryId !== undefined) {
      cleaned.parentCategoryId = request.parentCategoryId?.trim() || undefined;
    }
    if (request.serviceTypeId !== undefined) {
      cleaned.serviceTypeId = request.serviceTypeId?.trim() || null;
    }
    if (request.icon !== undefined) {
      cleaned.icon = request.icon?.trim() || undefined;
    }
    if (request.color !== undefined) {
      cleaned.color = request.color?.trim() || undefined;
    }
    if (request.displayOrder !== undefined) {
      cleaned.displayOrder = request.displayOrder;
    }
    if (request.isActive !== undefined) {
      cleaned.isActive = request.isActive;
    }

    return cleaned;
  }

  // =========================================================================
  // Helper Methods
  // =========================================================================

  /**
   * Get active categories only
   */
  getActiveCategories(): Observable<ServiceCategoryDto[]> {
    return this.getAllCategories().pipe(
      map(categories => categories.filter(c => c.isActive))
    );
  }

  /**
   * Get root categories (no parent)
   */
  getRootCategories(): Observable<ServiceCategoryDto[]> {
    return this.getCategoriesByParent();
  }

  /**
   * Get category status badge class for UI
   */
  getCategoryStatusBadgeClass(isActive: boolean): string {
    return isActive
      ? 'bg-green-100 text-green-800 dark:bg-green-900/20 dark:text-green-400'
      : 'bg-gray-100 text-gray-800 dark:bg-gray-900/20 dark:text-gray-400';
  }

  /**
   * Format category name for display
   */
  formatCategoryName(category: ServiceCategoryDto): string {
    return category.icon
      ? `${category.icon} ${category.name}`
      : category.name;
  }

  /**
   * Check if category can be deleted
   */
  canDeleteCategory(category: ServiceCategoryDto): boolean {
    return (category.servicesCount ?? 0) === 0 &&
           (!category.subCategories || category.subCategories.length === 0);
  }

  /**
   * Get suggested icons for categories
   */
  getSuggestedIcons(): { icon: string; label: string }[] {
    return [
      { icon: '📁', label: 'Folder' },
      { icon: '🏥', label: 'Medical' },
      { icon: '🏫', label: 'Education' },
      { icon: '🏠', label: 'Housing' },
      { icon: '💼', label: 'Employment' },
      { icon: '🚗', label: 'Transportation' },
      { icon: '🍽️', label: 'Food' },
      { icon: '⚖️', label: 'Legal' },
      { icon: '💰', label: 'Financial' },
      { icon: '🎯', label: 'Goal' },
      { icon: '🛡️', label: 'Protection' },
      { icon: '🤝', label: 'Support' },
      { icon: '📋', label: 'Documentation' },
      { icon: '🔧', label: 'Tools/Equipment' },
      { icon: '♿', label: 'Accessibility' }
    ];
  }

  /**
   * Get suggested colors for categories
   */
  getSuggestedColors(): { color: string; label: string }[] {
    return [
      { color: '#3B82F6', label: 'Blue' },
      { color: '#10B981', label: 'Green' },
      { color: '#F59E0B', label: 'Orange' },
      { color: '#EF4444', label: 'Red' },
      { color: '#8B5CF6', label: 'Purple' },
      { color: '#EC4899', label: 'Pink' },
      { color: '#6366F1', label: 'Indigo' },
      { color: '#14B8A6', label: 'Teal' },
      { color: '#F97316', label: 'Orange-Red' },
      { color: '#84CC16', label: 'Lime' }
    ];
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
          errorMessage = 'The requested category was not found.';
          break;
        case 409:
          errorMessage = error.error?.message || 'A category with this name already exists.';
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
