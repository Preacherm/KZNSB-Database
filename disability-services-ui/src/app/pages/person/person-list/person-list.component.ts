import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { saveAs } from 'file-saver';
import { Subject,
         debounceTime,
         distinctUntilChanged,
         takeUntil } from 'rxjs';
import { PersonService,
        PersonDto,
        PersonSearchRequest,
        PagedResult,
        Province,
        DisabilityType,
        ClientImportResultDto } from '../../../service/person/person.service';
import { AuthService } from '../../../service/auth.service';

interface TableColumn {
  key: string;
  label: string;
  sortable?: boolean;
  type?: 'text' | 'number' | 'date' | 'badge' | 'actions';
  pipe?: string;
}

interface HeaderAction {
  label: string;
  icon: string;
  action: () => void;
  permissions?: string[];
  class?: string;
}

@Component({
  selector: 'app-person-list',
  templateUrl: './person-list.component.html',
  styleUrls: ['./person-list.component.scss']
})
export class PersonListComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  
  // Component state
  persons: PersonDto[] = [];
  loading = false;
  importing = false;
  error: string | null = null;
  importError: string | null = null;
  importResult: ClientImportResultDto | null = null;
  
// Pagination - Initialize with default values instead of null
pagination: PagedResult<PersonDto> = {
  items: [],
  totalCount: 0,
  page: 1,
  pageSize: 20,
  totalPages: 0
};
  
  // Search and filters
  searchTerm = '';
  selectedProvince: Province | null = null;
  selectedDisabilityType: DisabilityType | null = null;
  hasActiveCasesFilter: boolean | null = null;
  
  // Table configuration
  tableColumns: TableColumn[] = [
    { key: 'fullName', label: 'Name', sortable: true },
    { key: 'idNumber', label: 'ID Number' },
    { key: 'age', label: 'Age', type: 'number' },
    { key: 'province', label: 'Province' },
    { key: 'disabilityTypes', label: 'Disability Types', type: 'badge' },
    { key: 'activeCasesCount', label: 'Active Cases', type: 'number' },
    { key: 'updatedAt', label: 'Last Updated', type: 'date', pipe: 'date' },
    { key: 'actions', label: 'Actions', type: 'actions' }
  ];

  headerActions: HeaderAction[] = [
    {
      label: 'Register Person',
      icon: 'add',
      action: () => this.navigateToCreate(),
      permissions: ['persons:create'],
      class: 'btn btn-primary'
    }
  ];

  // Dropdown options
  provinceOptions = this.personService.getProvinces();
  disabilityTypeOptions = this.personService.getDisabilityTypes();
  
  // Current user
  currentUser: any;

  constructor(
    private personService: PersonService,
    private authService: AuthService,
    private router: Router
  ) {
    this.currentUser = this.authService.getCurrentUser();
  }

  ngOnInit(): void {
    this.loadPersons();
    this.setupSearchDebounce();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private setupSearchDebounce(): void {
    // Implement search debouncing if using reactive forms
    // This would be implemented with FormControl and debounceTime
  }

  // Data loading
  loadPersons(): void {
    this.loading = true;
    this.error = null;

    const request: PersonSearchRequest = {
      searchTerm: this.searchTerm || undefined,
      province: this.selectedProvince ?? undefined,
      disabilityType: this.selectedDisabilityType ?? undefined,
      hasActiveCases: this.hasActiveCasesFilter ?? undefined,
      page: this.pagination?.page || 1,
      pageSize: 20
    };

    this.personService.searchPersons(request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result) => {
          this.persons = result.items;
          this.pagination = result;
          this.loading = false;
        },
        error: (error) => {
          this.error = error.message;
          this.loading = false;
          console.error('Error loading persons:', error);
        }
      });
  }

  // Search and filter handlers
  onSearchChange(term: string): void {
    this.searchTerm = term;
    this.resetPagination();
    this.loadPersons();
  }

  onProvinceChange(province: Province | null): void {
    this.selectedProvince = province;
    this.resetPagination();
    this.loadPersons();
  }

  onDisabilityTypeChange(disabilityType: DisabilityType | null): void {
    this.selectedDisabilityType = disabilityType;
    this.resetPagination();
    this.loadPersons();
  }

  onActiveCasesFilterChange(hasActiveCases: boolean | null): void {
    this.hasActiveCasesFilter = hasActiveCases;
    this.resetPagination();
    this.loadPersons();
  }

  clearFilters(): void {
    this.searchTerm = '';
    this.selectedProvince = null;
    this.selectedDisabilityType = null;
    this.hasActiveCasesFilter = null;
    this.resetPagination();
    this.loadPersons();
  }

  // Pagination
  onPageChange(page: number): void {
    if (this.pagination) {
      this.pagination.page = page;
      this.loadPersons();
    }
  }

  onPageSizeChange(pageSize: number): void {
    if (this.pagination) {
      this.pagination.pageSize = pageSize;
      this.resetPagination();
      this.loadPersons();
    }
  }

  private resetPagination(): void {
    if (this.pagination) {
      this.pagination.page = 1;
    }
  }

  // Navigation
  navigateToCreate(): void {
    this.router.navigate(['/persons/register']);
  }

  navigateToDetail(person: PersonDto): void {
    this.router.navigate(['/persons', person.id]);
  }

  navigateToEdit(person: PersonDto): void {
    this.router.navigate(['/persons/register', person.id]);
  }

  downloadImportTemplate(): void {
    this.importError = null;

    this.personService.downloadImportTemplate()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (blob) => saveAs(blob, 'client-import-template.xlsx'),
        error: (error) => {
          this.importError = error.message || 'Could not download the client import template.';
        }
      });
  }

  triggerImport(fileInput: HTMLInputElement): void {
    this.importError = null;
    fileInput.click();
  }

  onImportFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    input.value = '';

    if (!file) return;

    if (!file.name.toLowerCase().endsWith('.xlsx')) {
      this.importError = 'Please choose a .xlsx Excel file.';
      return;
    }

    this.importing = true;
    this.importError = null;
    this.importResult = null;

    this.personService.importPersons(file)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result) => {
          this.importResult = result;
          this.importing = false;
          this.resetPagination();
          this.loadPersons();
        },
        error: (error) => {
          this.importError = error.message || 'Could not import clients from the Excel file.';
          this.importing = false;
        }
      });
  }

  // Actions
  onPersonSelect(person: PersonDto): void {
    this.navigateToDetail(person);
  }

  createCase(person: PersonDto): void {
    this.router.navigate(['/cases/create'], { 
      queryParams: { personId: person.id } 
    });
  }

  viewCases(person: PersonDto): void {
    this.router.navigate(['/cases'], { 
      queryParams: { personId: person.id } 
    });
  }

  // Permission checks
  hasPermission(permissions: string[]): boolean {
    if (!this.currentUser || !this.currentUser.role) {
      return false;
    }
    // Implement your permission logic here
    return true; // Simplified for now
  }

  canEdit(person: PersonDto): boolean {
    // Add your business logic for edit permissions
    return this.hasPermission(['persons:edit']);
  }

  canDelete(person: PersonDto): boolean {
    // Add your business logic for delete permissions
    return this.hasPermission(['persons:delete']) && 
           ['SuperAdmin', 'OrganizationAdmin'].includes(this.currentUser?.role);
  }

  canCreateCase(person: PersonDto): boolean {
    return this.hasPermission(['cases:create']);
  }

  // Utility methods
  private provinceLabelMap: Record<string, string> = Object.fromEntries(
    this.provinceOptions.map(p => [p.value, p.label])
  );

  getProvinceLabel(province: string | undefined): string {
    if (!province) return '';
    return this.provinceLabelMap[province] || province;
  }

  getDisabilityTypesDisplay(person: PersonDto): string[] {
    return person.disabilityProfiles.map(profile => this.personService.getDisabilityTypeLabel(profile.disabilityType));
  }

  getStatusBadgeClass(activeCasesCount: number): string {
    if (activeCasesCount === 0) {
      return 'badge-secondary';
    } else if (activeCasesCount <= 2) {
      return 'badge-primary';
    } else {
      return 'badge-warning';
    }
  }

  formatDate(date: Date | string): string {
    if (!date) return '';
    const d = new Date(date);
    return d.toLocaleDateString();
  }

  // Export functionality
  exportToCSV(): void {
    // Implement CSV export
    console.log('Exporting to CSV...');
  }

  exportToPDF(): void {
    // Implement PDF export
    console.log('Exporting to PDF...');
  }

  // Bulk actions
  selectedPersons: string[] = [];

  togglePersonSelection(personId: string): void {
    const index = this.selectedPersons.indexOf(personId);
    if (index > -1) {
      this.selectedPersons.splice(index, 1);
    } else {
      this.selectedPersons.push(personId);
    }
  }

  isPersonSelected(personId: string): boolean {
    return this.selectedPersons.includes(personId);
  }

  selectAllPersons(): void {
    this.selectedPersons = this.persons.map(p => p.id);
  }

  clearSelection(): void {
    this.selectedPersons = [];
  }

  bulkAssignCases(): void {
    if (this.selectedPersons.length === 0) return;
    // Implement bulk case assignment
    console.log('Bulk assigning cases for:', this.selectedPersons);
  }

  bulkExport(): void {
    if (this.selectedPersons.length === 0) return;
    // Implement bulk export
    console.log('Bulk exporting persons:', this.selectedPersons);
  }

  // Track by function for ngFor performance
  trackByPersonId(index: number, person: PersonDto): string {
    return person.id;
  }

  // Pagination helper
  getPaginationPages(): number[] {
    if (!this.pagination) return [];
    
    const totalPages = this.pagination.totalPages;
    const currentPage = this.pagination.page;
    const pages: number[] = [];
    
    // Show max 5 pages around current page
    const startPage = Math.max(1, currentPage - 2);
    const endPage = Math.min(totalPages, currentPage + 2);
    
    for (let i = startPage; i <= endPage; i++) {
      pages.push(i);
    }
    
    return pages;
  }

  // Utility property for template
  get Math() {
    return Math;
  }
}
