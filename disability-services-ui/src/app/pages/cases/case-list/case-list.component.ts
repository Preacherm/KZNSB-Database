import { Component, OnInit, OnDestroy } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, takeUntil, debounceTime, distinctUntilChanged } from 'rxjs';
import {
  CaseService,
  CaseDto,
  CaseStatus,
  Priority,
  CaseSearchRequest,
  PagedResult
} from '../../../service/case/case.service';
import { AuthService } from '../../../service/auth.service';

@Component({
  selector: 'app-case-list',
  templateUrl: './case-list.component.html',
  styleUrls: ['./case-list.component.scss']
})
export class CaseListComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<string>();

  // =========================================================================
  // Component State
  // =========================================================================
  
  cases: CaseDto[] = [];
  totalCount = 0;
  loading = false;
  error: string | null = null;

  // Pagination
  currentPage = 1;
  pageSize = 20;
  totalPages = 0;

  // Search and filter
  searchTerm = '';
  selectedStatus: CaseStatus | '' = '';
  selectedPriority: Priority | '' = '';
  selectedWorkerId: string | null = null;
  personIdFilter: string | null = null;

  // UI state
  sortColumn: keyof CaseDto = 'openedDate';
  sortDirection: 'asc' | 'desc' = 'desc';
  viewMode: 'table' | 'grid' = 'table';
  showFilters = false;
  showDeleteCaseModal = false;
  casePendingDelete: CaseDto | null = null;

  // Current user
  currentUser: any;

  // Enum mappings for template
  CaseStatus = CaseStatus;
  Priority = Priority;

  // Dropdown options
  caseStatuses: { value: CaseStatus; label: string }[] = [];
  priorities: { value: Priority; label: string }[] = [];

  // =========================================================================
  // Constructor & Initialization
  // =========================================================================

  constructor(
    public caseService: CaseService,
    private authService: AuthService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.currentUser = this.authService.getCurrentUser();
    this.caseStatuses = this.caseService.getCaseStatuses();
    this.priorities = this.caseService.getPriorities();
  }

  ngOnInit(): void {
    // Check for query params (for filtering by person, status, etc.)
    this.route.queryParams.pipe(takeUntil(this.destroy$)).subscribe(params => {
      if (params['personId']) {
        this.personIdFilter = params['personId'];
      }
      if (params['status']) {
        this.selectedStatus = params['status'] as CaseStatus;
      }
      if (params['priority']) {
        this.selectedPriority = params['priority'] as Priority;
      }
      if (params['workerId']) {
        this.selectedWorkerId = params['workerId'];
      }
      // Reload cases after processing query params
      this.loadCases();
    });

    // Setup search debounce (300ms delay before searching)
    this.searchSubject.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      takeUntil(this.destroy$)
    ).subscribe(term => {
      this.searchTerm = term;
      this.currentPage = 1; // Reset to first page on search
      this.loadCases();
    });

    // Load initial data if no query params
    if (!this.route.snapshot.queryParams['personId']) {
      this.loadCases();
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  // =========================================================================
  // Data Loading
  // =========================================================================

  /**
   * Load cases from the service
   */
  private loadCases(): void {
    this.loading = true;
    this.error = null;

    // Build search request with filters
    const request: CaseSearchRequest = {
      searchTerm: this.searchTerm?.trim() || undefined,
      status: this.selectedStatus || undefined,
      priority: this.selectedPriority || undefined,
      workerId: this.selectedWorkerId || undefined,
      personId: this.personIdFilter || undefined,
      page: this.currentPage,
      pageSize: this.pageSize
    };

    this.caseService.searchCases(request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result: PagedResult<CaseDto>) => {
          this.cases = result.items;
          this.totalCount = result.totalCount;
          this.totalPages = Math.ceil(this.totalCount / this.pageSize);
          this.loading = false;
        },
        error: (error) => {
          this.error = error?.message || 'Failed to load cases';
          this.loading = false;
          console.error('Error loading cases:', error);
        }
      });
  }

  /**
   * Reload cases (useful for refresh button)
   */
  refreshCases(): void {
    this.currentPage = 1;
    this.loadCases();
  }

  // =========================================================================
  // Search & Filtering
  // =========================================================================

  /**
   * Handle search term changes (debounced)
   */
  onSearchChange(term: string): void {
    this.searchSubject.next(term);
  }

  /**
   * Handle status filter change
   */
  onStatusFilterChange(status: CaseStatus | ''): void {
    this.selectedStatus = status;
    this.currentPage = 1;
    this.loadCases();
  }

  /**
   * Handle priority filter change
   */
  onPriorityFilterChange(priority: Priority | ''): void {
    this.selectedPriority = priority;
    this.currentPage = 1;
    this.loadCases();
  }

  /**
   * Check if any filters are active
   */
  hasActiveFilters(): boolean {
    return !!(
      this.searchTerm.trim() ||
      this.selectedStatus ||
      this.selectedPriority ||
      this.selectedWorkerId ||
      this.personIdFilter
    );
  }

  /**
   * Clear all filters and reload
   */
  clearFilters(): void {
    this.searchTerm = '';
    this.selectedStatus = '';
    this.selectedPriority = '';
    this.selectedWorkerId = null;
    this.personIdFilter = null;
    this.currentPage = 1;
    this.sortColumn = 'openedDate';
    this.sortDirection = 'desc';
    this.loadCases();
  }

  /**
   * Toggle filters panel
   */
  toggleFilters(): void {
    this.showFilters = !this.showFilters;
  }

  // =========================================================================
  // Sorting
  // =========================================================================

  /**
   * Sort by a specific column
   * If already sorting by that column, toggle direction
   */
  sortBy(column: keyof CaseDto): void {
    if (this.sortColumn === column) {
      // Toggle sort direction
      this.sortDirection = this.sortDirection === 'asc' ? 'desc' : 'asc';
    } else {
      // Set new sort column
      this.sortColumn = column;
      this.sortDirection = 'desc';
    }
    this.applySorting();
  }

  /**
   * Apply sorting to displayed cases
   */
  private applySorting(): void {
    this.cases = [...this.cases].sort((a, b) => {
      let aValue: any = a[this.sortColumn];
      let bValue: any = b[this.sortColumn];

      // Handle null/undefined values
      if (aValue === null || aValue === undefined) aValue = '';
      if (bValue === null || bValue === undefined) bValue = '';

      // Convert dates for comparison
      if (aValue instanceof Date) aValue = aValue.getTime();
      if (bValue instanceof Date) bValue = bValue.getTime();

      // String comparison (case-insensitive)
      if (typeof aValue === 'string' && typeof bValue === 'string') {
        aValue = aValue.toLowerCase();
        bValue = bValue.toLowerCase();
      }

      // Compare values
      let comparison = 0;
      if (aValue > bValue) comparison = 1;
      if (aValue < bValue) comparison = -1;

      return this.sortDirection === 'asc' ? comparison : -comparison;
    });
  }

  // =========================================================================
  // Pagination
  // =========================================================================

  /**
   * Navigate to a specific page
   */
  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages) return;
    this.currentPage = page;
    this.loadCases();
    this.scrollToTop();
  }

  /**
   * Go to next page
   */
  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.goToPage(this.currentPage + 1);
    }
  }

  /**
   * Go to previous page
   */
  previousPage(): void {
    if (this.currentPage > 1) {
      this.goToPage(this.currentPage - 1);
    }
  }

  /**
   * Get array of page numbers for pagination display
   */
  getPageNumbers(): (number | string)[] {
    const pages: (number | string)[] = [];
    const maxPagesToShow = 5;
    let startPage = Math.max(1, this.currentPage - Math.floor(maxPagesToShow / 2));
    let endPage = Math.min(this.totalPages, startPage + maxPagesToShow - 1);

    // Adjust start page if we're near the end
    if (endPage - startPage + 1 < maxPagesToShow) {
      startPage = Math.max(1, endPage - maxPagesToShow + 1);
    }

    // Add first page if not shown
    if (startPage > 1) {
      pages.push(1);
      if (startPage > 2) {
        pages.push('...');
      }
    }

    // Add page numbers
    for (let i = startPage; i <= endPage; i++) {
      pages.push(i);
    }

    // Add last page if not shown
    if (endPage < this.totalPages) {
      if (endPage < this.totalPages - 1) {
        pages.push('...');
      }
      pages.push(this.totalPages);
    }

    return pages;
  }

  /**
   * Scroll to top (useful after pagination)
   */
  private scrollToTop(): void {
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  // =========================================================================
  // View Mode
  // =========================================================================

  /**
   * Change between table and grid views
   */
  setViewMode(mode: 'table' | 'grid'): void {
    this.viewMode = mode;
  }

  // =========================================================================
  // Navigation & Actions
  // =========================================================================

  /**
   * Navigate to case detail view
   */
  viewCase(caseId: string): void {
    this.router.navigate(['/cases', caseId]);
  }

  /**
   * Navigate to case edit form
   */
  editCase(caseId: string): void {
    this.router.navigate(['/cases', caseId, 'edit']);
  }

  /**
   * Navigate to create new case form
   */
  createNewCase(): void {
    this.router.navigate(['/cases', 'create']);
  }

  /**
   * Navigate to duplicate case
   */
  duplicateCase(caseId: string): void {
    this.router.navigate(['/cases', 'create'], {
      queryParams: { duplicateFromId: caseId }
    });
  }

  /**
   * Delete a case with confirmation
   */
  deleteCase(caseId: string): void {
    const caseToDelete = this.cases.find(c => c.id === caseId);
    if (!caseToDelete) return;

    this.casePendingDelete = caseToDelete;
    this.showDeleteCaseModal = true;
  }

  cancelDeleteCase(): void {
    this.showDeleteCaseModal = false;
    this.casePendingDelete = null;
  }

  confirmDeleteCase(): void {
    if (!this.casePendingDelete) return;

    this.caseService.deleteCase(this.casePendingDelete.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.cancelDeleteCase();
          this.loadCases();
        },
        error: (error) => {
          this.error = error?.message || 'Failed to delete case';
          console.error('Error deleting case:', error);
        }
      });
  }

  /**
   * Print cases
   */
  printCases(): void {
    window.print();
  }

  /**
   * Export cases to CSV
   */
  exportCases(): void {
    const csv = this.generateCasesCsv();
    this.downloadCsv(csv, 'cases-export.csv');
  }

  // =========================================================================
  // Data Export
  // =========================================================================

  /**
   * Generate CSV string from cases
   */
  private generateCasesCsv(): string {
    const headers = [
      'Case Number',
      'Person Name',
      'Title',
      'Status',
      'Priority',
      'Primary Staff Member',
      'Opened Date',
      'Closed Date',
      'Service Referrals',
      'Case Notes',
      'Documents'
    ];

    const rows = this.cases.map(c => [
      c.caseNumber,
      c.personFullName,
      c.title,
      this.caseService.formatEnumValue(c.status),
      c.priority,
      c.primaryWorkerName || 'Unassigned',
      this.formatDate(c.openedDate),
      c.closedDate ? this.formatDate(c.closedDate) : 'Open',
      c.serviceReferralsCount,
      c.activeCasesNotesCount,
      c.documentsCount
    ]);

    const csvContent = [
      headers.join(','),
      ...rows.map(row =>
        row.map(cell =>
          typeof cell === 'string' ? `"${cell.replace(/"/g, '""')}"` : cell
        ).join(',')
      )
    ].join('\n');

    return csvContent;
  }

  /**
   * Download CSV file
   */
  private downloadCsv(csv: string, filename: string): void {
    const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    const url = URL.createObjectURL(blob);

    link.setAttribute('href', url);
    link.setAttribute('download', filename);
    link.style.visibility = 'hidden';

    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);

    // Clean up the URL object
    URL.revokeObjectURL(url);
  }

  // =========================================================================
  // Permission Checks
  // =========================================================================

  /**
   * Check if current user has specific permissions
   */
  hasPermission(permission: string): boolean {
    if (!this.currentUser?.permissions) {
      return false;
    }
    return this.currentUser.permissions.includes(permission);
  }

  /**
   * Can create new cases
   */
  canCreateCase(): boolean {
    return this.hasPermission('cases:create');
  }

  /**
   * Can edit cases
   */
  canEditCase(): boolean {
    return this.hasPermission('cases:update');
  }

  /**
   * Can delete cases
   */
  canDeleteCase(): boolean {
    return this.hasPermission('cases:delete');
  }

  // =========================================================================
  // UI Helpers & Formatters
  // =========================================================================

  /**
   * Format date to readable string
   */
  formatDate(date: Date | string | undefined | null): string {
    if (!date) return 'N/A';
    try {
      return new Date(date).toLocaleDateString('en-ZA', {
        year: 'numeric',
        month: 'short',
        day: 'numeric'
      });
    } catch {
      return 'Invalid Date';
    }
  }

  /**
   * Get color class for status badge
   */
  getStatusClass(status: CaseStatus): string {
    return `status-${status.toLowerCase()}`;
  }

  /**
   * Get color class for priority badge
   */
  getPriorityClass(priority: Priority): string {
    return `priority-${priority.toLowerCase()}`;
  }

  /**
   * Get days since case was opened
   */
  getDaysSinceOpened(openedDate: Date | string): number {
    return this.caseService.getDaysSinceOpened(openedDate);
  }

  /**
   * Check if case is overdue
   */
  isOverdue(updatedDate: Date | string): boolean {
    return this.caseService.isOverdue(updatedDate, 7);
  }

  /**
   * Get empty state message
   */
  getEmptyMessage(): string {
    if (this.searchTerm.trim() || this.selectedStatus || this.selectedPriority) {
      return 'No cases match your search criteria.';
    }
    return 'No cases found. Create a new case to get started.';
  }

  // =========================================================================
  // Statistics (for dashboard widgets)
  // =========================================================================

  /**
   * Get count of open cases
   */
  getOpenCasesCount(): number {
    return this.cases.filter(c => c.status === CaseStatus.Open).length;
  }

  /**
   * Get count of in-progress cases
   */
  getInProgressCasesCount(): number {
    return this.cases.filter(c => c.status === CaseStatus.InProgress).length;
  }

  /**
   * Get count of overdue cases
   */
  getOverdueCasesCount(): number {
    return this.cases.filter(c => this.isOverdue(c.updatedAt)).length;
  }

  /**
   * Get count of high priority cases
   */
  getHighPriorityCount(): number {
    return this.cases.filter(c =>
      c.priority === Priority.High || c.priority === Priority.Urgent
    ).length;
  }

  /**
   * Get count of closed cases
   */
  getClosedCasesCount(): number {
    return this.cases.filter(c => c.status === CaseStatus.Closed).length;
  }

  // =========================================================================
  // Public Utility Methods
  // =========================================================================

  /**
   * Get Math object for template
   */
  get Math() {
    return Math;
  }

  /**
   * Check if data is still loading
   */
  isLoading(): boolean {
    return this.loading;
  }

  /**
   * Check if there are any errors
   */
  hasError(): boolean {
    return !!this.error;
  }

  onFilterChange(): void {
    this.currentPage = 1;
    this.loadCases();
  }
}
