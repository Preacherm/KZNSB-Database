import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder, FormGroup } from '@angular/forms';
import { 
  OrganizationService, 
  OrganizationDto,
  Province, 
  OrganizationType 
} from '../../service/organization/organization.service';
import { AuthService } from '../../service/auth.service';

@Component({
  selector: 'app-organizations-list',
  templateUrl: './organizations-list.component.html',
  styleUrls: ['./organizations-list.component.scss']
})
export class OrganizationsListComponent implements OnInit {
  organizations: OrganizationDto[] = [];
  filteredOrganizations: OrganizationDto[] = [];
  loading = false;
  error = '';
  
  searchForm: FormGroup;
  
  provinces = this.organizationService.getProvinceOptions();
  organizationTypes = this.organizationService.getOrganizationTypeOptions();
  
  // Pagination
  currentPage = 1;
  itemsPerPage = 12;
  totalItems = 0;
  
  // View mode
  viewMode: 'grid' | 'list' = 'grid';
  
  // Add Math to component for template access
  Math = Math;
  
  constructor(
    private router: Router,
    private formBuilder: FormBuilder,
    private organizationService: OrganizationService,
    private authService: AuthService
  ) {
    this.searchForm = this.createSearchForm();
  }

  ngOnInit() {
    this.loadOrganizations();
    this.setupSearchFormSubscription();
  }

  private createSearchForm(): FormGroup {
    return this.formBuilder.group({
      searchTerm: [''],
      type: [''],
      province: [''],
      isActive: ['']
    });
  }

  private setupSearchFormSubscription() {
    this.searchForm.valueChanges.subscribe(() => {
      this.applyFilters();
    });
  }

  loadOrganizations() {
    this.loading = true;
    this.error = '';

    this.organizationService.getAllOrganizations().subscribe({
      next: (organizations) => {
        this.organizations = organizations;
        this.applyFilters();
        this.loading = false;
      },
      error: (error) => {
        this.error = error.message || 'Failed to load organizations';
        this.loading = false;
      }
    });
  }

  applyFilters() {
    let filtered = [...this.organizations];
    const filters = this.searchForm.value;

    // Search term filter
    if (filters.searchTerm) {
      const searchLower = filters.searchTerm.toLowerCase();
      filtered = filtered.filter(org => 
        org.name.toLowerCase().includes(searchLower) ||
        org.registrationNumber?.toLowerCase().includes(searchLower) ||
        org.district?.toLowerCase().includes(searchLower) ||
        org.municipality?.toLowerCase().includes(searchLower)
      );
    }

    // Type filter
    if (filters.type) {
      filtered = filtered.filter(org => org.type === filters.type);
    }

    // Province filter
    if (filters.province) {
      filtered = filtered.filter(org => org.province === filters.province);
    }

    // Active status filter
    if (filters.isActive !== '') {
      const isActive = filters.isActive === 'true';
      filtered = filtered.filter(org => org.isActive === isActive);
    }

    this.filteredOrganizations = filtered;
    this.totalItems = filtered.length;
    this.currentPage = 1; // Reset to first page
  }

  clearFilters() {
    this.searchForm.reset();
    this.applyFilters();
  }

  onCreateOrganization() {
    this.router.navigate(['/organizations/create']);
  }

  onViewOrganization(organization: OrganizationDto) {
    this.router.navigate(['/organizations', organization.id]);
  }

  onEditOrganization(organization: OrganizationDto, event: Event) {
    event.stopPropagation();
    this.router.navigate(['/organizations', organization.id]);
  }

  onDeactivateOrganization(organization: OrganizationDto, event: Event) {
    event.stopPropagation();
    
    if (!confirm(`Are you sure you want to deactivate "${organization.name}"?`)) {
      return;
    }

    this.organizationService.deactivateOrganization(organization.id).subscribe({
      next: () => {
        this.showSuccessMessage('Organization deactivated successfully!');
        this.loadOrganizations();
      },
      error: (error) => {
        this.error = error.message || 'Failed to deactivate organization';
      }
    });
  }

  // Pagination methods
  get paginatedOrganizations(): OrganizationDto[] {
    const startIndex = (this.currentPage - 1) * this.itemsPerPage;
    const endIndex = startIndex + this.itemsPerPage;
    return this.filteredOrganizations.slice(startIndex, endIndex);
  }

  get totalPages(): number {
    return Math.ceil(this.totalItems / this.itemsPerPage);
  }

  onPageChange(page: number) {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
    }
  }

  // Helper methods
  getProvinceLabel(province?: Province): string {
    if (!province) return '';
    return this.organizationService.getProvinceLabel(province);
  }

  getOrganizationTypeLabel(type: string): string {
    const typeEnum = type as OrganizationType;
    return this.organizationService.getOrganizationTypeLabel(typeEnum);
  }

  formatDate(date: string): string {
    return new Date(date).toLocaleDateString('en-ZA', {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    });
  }

  private showSuccessMessage(message: string) {
    // You can implement a toast notification here
    console.log('Success:', message);
  }

  canCreateOrganization(): boolean {
    return this.authService.hasAnyRole(['SuperAdmin', 'OrganizationAdmin']);
  }

  canEditOrganization(): boolean {
    return this.authService.hasAnyRole(['SuperAdmin', 'OrganizationAdmin']);
  }

  canDeactivateOrganization(): boolean {
    return this.authService.hasRole('SuperAdmin');
  }

  toggleViewMode() {
    this.viewMode = this.viewMode === 'grid' ? 'list' : 'grid';
  }

  getOrganizationInitial(name: string): string {
    return name.charAt(0).toUpperCase();
  }

  getOrganizationColorClass(type: string): string {
    const colorMap: { [key: string]: string } = {
      'NPO': 'bg-blue-500',
      'Government': 'bg-green-500',
      'HealthcareFacility': 'bg-red-500',
      'EducationalInstitution': 'bg-purple-500',
      'CommunityBasedOrganization': 'bg-orange-500',
      'PrivateServiceProvider': 'bg-gray-500'
    };
    return colorMap[type] || 'bg-gray-500';
  }
}