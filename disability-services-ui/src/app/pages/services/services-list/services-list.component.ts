import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import {
  ServiceService,
  ServiceDto,
  ServiceSearchDto
} from '../../../service/service/service.service';
import { ServiceCategoryService, ServiceCategoryDto } from '../../../service/service/service-category.service';
import { ServiceTypeService, ServiceTypeDto } from '../../../service/service/service-type.service';
import { AuthService } from '../../../service/auth.service';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

@Component({
  selector: 'app-services-list',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './services-list.component.html',
  styleUrl: './services-list.component.css'
})
export class ServicesListComponent implements OnInit {
  services: ServiceDto[] = [];
  filteredServices: ServiceDto[] = [];
  categories: ServiceCategoryDto[] = [];
  serviceTypes: ServiceTypeDto[] = [];
  loading = false;
  error = '';

  searchForm: FormGroup;

  provinces = this.getProvinces();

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
    private serviceService: ServiceService,
    private serviceCategoryService: ServiceCategoryService,
    private serviceTypeService: ServiceTypeService,
    private authService: AuthService
  ) {
    this.searchForm = this.createSearchForm();
  }

  ngOnInit() {
    this.loadServiceTypes();
    this.loadCategories();
    this.loadServices();
    this.setupSearchFormSubscription();
  }

  private createSearchForm(): FormGroup {
    return this.formBuilder.group({
      searchTerm: [''],
      serviceTypeId: [''],
      categoryId: [''],
      province: [''],
      isActive: [''],
      hasCapacity: ['']
    });
  }

  private setupSearchFormSubscription() {
    this.searchForm.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged()
      )
      .subscribe(() => {
        this.currentPage = 1;
        this.applyFilters();
      });
  }

  loadServiceTypes() {
    this.serviceTypeService.getAllServiceTypes().subscribe({
      next: (types) => {
        this.serviceTypes = types;
      },
      error: (error) => {
        console.error('Error loading service types:', error);
      }
    });
  }

  loadCategories() {
    this.serviceCategoryService.getAllCategories().subscribe({
      next: (categories) => {
        this.categories = categories;
      },
      error: (error) => {
        console.error('Error loading categories:', error);
      }
    });
  }

  loadServices() {
    this.loading = true;
    this.error = '';

    const searchRequest: ServiceSearchDto = {
      page: 1,
      pageSize: 1000 // Load all for client-side filtering
    };

    this.serviceService.searchServices(searchRequest).subscribe({
      next: (response) => {
        this.services = response.items;
        this.applyFilters();
        this.loading = false;
      },
      error: (error) => {
        this.error = error.message || 'Failed to load services';
        this.loading = false;
        console.error('Error loading services:', error);
      }
    });
  }

  applyFilters() {
    const formValue = this.searchForm.value;

    this.filteredServices = this.services.filter(service => {
      // Search term filter
      if (formValue.searchTerm) {
        const searchLower = formValue.searchTerm.toLowerCase();
        const matchesSearch =
          service.name?.toLowerCase().includes(searchLower) ||
          service.description?.toLowerCase().includes(searchLower) ||
          service.providerOrganizationName?.toLowerCase().includes(searchLower) ||
          service.location?.toLowerCase().includes(searchLower);

        if (!matchesSearch) return false;
      }

      // Service type filter
      if (formValue.serviceTypeId && service.serviceTypeId !== formValue.serviceTypeId) {
        return false;
      }

      // Category filter
      if (formValue.categoryId && service.categoryId !== formValue.categoryId) {
        return false;
      }

      // Province filter
      if (formValue.province && service.province !== formValue.province) {
        return false;
      }

      // Active status filter
      if (formValue.isActive !== '' && formValue.isActive !== null) {
        const isActive = formValue.isActive === 'true';
        if (service.isActive !== isActive) {
          return false;
        }
      }

      // Has capacity filter
      if (formValue.hasCapacity === 'true') {
        const hasCapacity = this.hasAvailableCapacity(service);
        if (!hasCapacity) return false;
      }

      if (formValue.hasCapacity === 'full' && !this.isFull(service)) {
        return false;
      }

      return true;
    });

    this.totalItems = this.filteredServices.length;
  }

  get totalPages(): number {
    return Math.ceil(this.totalItems / this.itemsPerPage);
  }

  get paginatedServices(): ServiceDto[] {
    const startIndex = (this.currentPage - 1) * this.itemsPerPage;
    const endIndex = startIndex + this.itemsPerPage;
    return this.filteredServices.slice(startIndex, endIndex);
  }

  get activeServicesCount(): number {
    return this.services.filter(service => service.isActive).length;
  }

  get inactiveServicesCount(): number {
    return this.services.filter(service => !service.isActive).length;
  }

  get servicesWithCapacityCount(): number {
    return this.services.filter(service => this.hasAvailableCapacity(service)).length;
  }

  get fullServicesCount(): number {
    return this.services.filter(service => this.isFull(service)).length;
  }

  get waitingListTotal(): number {
    return this.services.reduce((sum, service) => sum + (service.currentWaitingList || 0), 0);
  }

  onPageChange(page: number) {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
    }
  }

  toggleViewMode() {
    this.viewMode = this.viewMode === 'grid' ? 'list' : 'grid';
  }

  clearFilters() {
    this.searchForm.reset({
      searchTerm: '',
      serviceTypeId: '',
      categoryId: '',
      province: '',
      isActive: '',
      hasCapacity: ''
    });
  }

  // Navigation methods
  onViewService(service: ServiceDto, event?: Event) {
    event?.stopPropagation();
    this.router.navigate(['/services', service.id]);
  }

  onCreateService() {
    this.router.navigate(['/services/create']);
  }

  onProvideService(service: ServiceDto, event: Event) {
    event.stopPropagation();
    this.router.navigate(['/service-referrals/create'], { queryParams: { serviceId: service.id } });
  }

  onEditService(service: ServiceDto, event: Event) {
    event.stopPropagation();
    this.router.navigate(['/services', service.id, 'edit']);
  }

  onDeleteService(service: ServiceDto, event: Event) {
    event.stopPropagation();

    if (confirm(`Are you sure you want to delete the service "${service.name}"?`)) {
      this.serviceService.deleteService(service.id).subscribe({
        next: () => {
          this.loadServices();
        },
        error: (error) => {
          alert(error.message || 'Failed to delete service');
        }
      });
    }
  }

  // Permission checks
  canCreateService(): boolean {
    const user = this.authService.getCurrentUser();
    return user?.role === 'SuperAdmin' || user?.role === 'OrganizationAdmin';
  }

  canEditService(): boolean {
    const user = this.authService.getCurrentUser();
    return user?.role === 'SuperAdmin' || user?.role === 'OrganizationAdmin';
  }

  canDeleteService(): boolean {
    const user = this.authService.getCurrentUser();
    return user?.role === 'SuperAdmin';
  }

  // Utility methods
  getServiceTypeName(serviceTypeId?: string): string {
    if (!serviceTypeId) return 'Unknown';
    const type = this.serviceTypes.find(t => t.id === serviceTypeId);
    return type?.name || 'Unknown';
  }

  getServiceInitial(name: string): string {
    return name ? name.charAt(0).toUpperCase() : '?';
  }

  getServiceColorClass(serviceTypeId?: string): string {
    if (!serviceTypeId) return 'bg-gray-500';
    const type = this.serviceTypes.find(t => t.id === serviceTypeId);
    if (type?.color) {
      return ''; // color will be applied via [style.background-color]
    }
    // Default color cycle based on index
    const defaultColors = ['bg-blue-500', 'bg-green-500', 'bg-purple-500', 'bg-red-500', 'bg-yellow-500', 'bg-pink-500'];
    const index = this.serviceTypes.findIndex(t => t.id === serviceTypeId);
    return defaultColors[index % defaultColors.length] || 'bg-gray-500';
  }

  getServiceColor(serviceTypeId?: string): string | null {
    if (!serviceTypeId) return null;
    const type = this.serviceTypes.find(t => t.id === serviceTypeId);
    return type?.color || null;
  }

  getServiceAccentStyle(service: ServiceDto): { [key: string]: string } | null {
    const color = this.getServiceColor(service.serviceTypeId);
    return color ? { 'background-color': color } : null;
  }

  getCategoryName(categoryId?: string): string {
    if (!categoryId) return 'Uncategorized';
    const category = this.categories.find(c => c.id === categoryId);
    return category?.name || 'Unknown';
  }

  getProvinceLabel(province: string): string {
    const provinceMap: { [key: string]: string } = {
      'EC': 'Eastern Cape',
      'FS': 'Free State',
      'GP': 'Gauteng',
      'KZN': 'KwaZulu-Natal',
      'LP': 'Limpopo',
      'MP': 'Mpumalanga',
      'NC': 'Northern Cape',
      'NW': 'North West',
      'WC': 'Western Cape'
    };
    return provinceMap[province] || province;
  }

  getProvinces(): { value: string; label: string }[] {
    return [
      { value: 'EC', label: 'Eastern Cape' },
      { value: 'FS', label: 'Free State' },
      { value: 'GP', label: 'Gauteng' },
      { value: 'KZN', label: 'KwaZulu-Natal' },
      { value: 'LP', label: 'Limpopo' },
      { value: 'MP', label: 'Mpumalanga' },
      { value: 'NC', label: 'Northern Cape' },
      { value: 'NW', label: 'North West' },
      { value: 'WC', label: 'Western Cape' }
    ];
  }

  getCapacityStatus(service: ServiceDto): string {
    if (!service.capacity) return 'No capacity limit';
    const available = service.capacity - (service.currentWaitingList || 0);
    if (available <= 0) return 'Full';
    return `${available} spots available`;
  }

  getCapacityPercentage(service: ServiceDto): number {
    if (!service.capacity) return 100;
    const waiting = service.currentWaitingList || 0;
    return Math.min(100, Math.round((waiting / service.capacity) * 100));
  }

  getCapacityBarClass(service: ServiceDto): string {
    if (!service.capacity) return 'bg-green-500';
    const percentage = this.getCapacityPercentage(service);

    if (percentage >= 100) return 'bg-red-500';
    if (percentage >= 75) return 'bg-orange-500';
    if (percentage >= 50) return 'bg-amber-500';
    return 'bg-green-500';
  }

  private hasAvailableCapacity(service: ServiceDto): boolean {
    if (!service.capacity) return true;
    return (service.currentWaitingList || 0) < service.capacity;
  }

  private isFull(service: ServiceDto): boolean {
    if (!service.capacity) return false;
    return (service.currentWaitingList || 0) >= service.capacity;
  }

  getCapacityColorClass(service: ServiceDto): string {
    if (!service.capacity) return 'text-gray-500';
    const available = service.capacity - (service.currentWaitingList || 0);
    const percentage = (available / service.capacity) * 100;

    if (percentage <= 0) return 'text-red-500';
    if (percentage <= 25) return 'text-orange-500';
    if (percentage <= 50) return 'text-yellow-500';
    return 'text-green-500';
  }

  formatCost(service: ServiceDto): string {
    if (service.cost === undefined || service.cost === null) return 'Not captured';
    return service.cost === 0 ? 'Free' : `R${service.cost}`;
  }

  getServiceLocation(service: ServiceDto): string {
    const parts = [
      service.municipality,
      service.district,
      service.province ? this.getProvinceLabel(service.province) : ''
    ].filter(Boolean);

    if (parts.length > 0) return parts.join(', ');
    return service.location || 'Not captured';
  }

  formatDate(date: Date | string): string {
    if (!date) return '';
    const d = new Date(date);
    return d.toLocaleDateString('en-ZA', { year: 'numeric', month: 'short', day: 'numeric' });
  }
}
