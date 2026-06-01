import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import {
  ServiceService,
  ServiceDto,
  CreateServiceDto,
  UpdateServiceDto
} from '../../../service/service/service.service';
import { ServiceTypeService, ServiceTypeDto } from '../../../service/service/service-type.service';
import { ServiceCategoryService, ServiceCategoryDto } from '../../../service/service/service-category.service';
import { OrganizationService, OrganizationDto } from '../../../service/organization/organization.service';
import { AuthService } from '../../../service/auth.service';
import { Subscription } from 'rxjs';
import { HasUnsavedChanges } from '../../../core/guards/unsaved-changes.guard';

@Component({
  selector: 'app-service-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './service-form.component.html',
  styleUrls: ['./service-form.component.css']
})
export class ServiceFormComponent implements OnInit, OnDestroy, HasUnsavedChanges {
  serviceForm: FormGroup;
  loading = false;
  saving = false;
  private formSubmitted = false;
  error = '';
  isEditMode = false;
  serviceId: string | null = null;

  serviceTypes: ServiceTypeDto[] = [];
  filteredCategories: ServiceCategoryDto[] = [];
  organizations: OrganizationDto[] = [];
  provinces = this.getProvinces();
  isSuperAdmin = false;

  private serviceTypeSubscription?: Subscription;

  constructor(
    private formBuilder: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private serviceService: ServiceService,
    private serviceTypeService: ServiceTypeService,
    private serviceCategoryService: ServiceCategoryService,
    private organizationService: OrganizationService,
    private authService: AuthService
  ) {
    this.serviceForm = this.createForm();
  }

  ngOnInit() {
    const currentUser = this.authService.getCurrentUser();
    this.isSuperAdmin = currentUser?.role === 'SuperAdmin';

    this.loadServiceTypes();
    this.loadOrganizations();
    this.setupServiceTypeListener();

    // Auto-select organization for non-SuperAdmin users
    if (!this.isSuperAdmin && currentUser?.organizationId) {
      this.serviceForm.patchValue({ providerOrganizationId: currentUser.organizationId });
      this.serviceForm.get('providerOrganizationId')?.disable();
    }

    this.serviceId = this.route.snapshot.paramMap.get('id');
    if (this.serviceId) {
      this.isEditMode = true;
      this.loadService(this.serviceId);
    }
  }

  ngOnDestroy() {
    this.serviceTypeSubscription?.unsubscribe();
  }

  private createForm(): FormGroup {
    return this.formBuilder.group({
      name: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', [Validators.maxLength(2000)]],
      serviceTypeId: [null, Validators.required],
      categoryId: [''],
      providerOrganizationId: ['', Validators.required],

      // Contact Information
      contactEmail: ['', [Validators.email, Validators.maxLength(100)]],
      contactPhone: ['', Validators.maxLength(20)],

      // Location
      province: [''],
      district: ['', Validators.maxLength(100)],
      location: ['', Validators.maxLength(500)],

      // Service Details
      cost: [null, [Validators.min(0)]],
      capacity: [null, [Validators.min(1)]],
      durationInWeeks: [null, [Validators.min(1)]],
      eligibilityCriteria: ['', Validators.maxLength(2000)],

      // Requirements
      requiresReferral: [false],
      requiresAssessment: [false],

      // Status
      isActive: [true]
    });
  }

  private setupServiceTypeListener() {
    this.serviceTypeSubscription = this.serviceForm.get('serviceTypeId')?.valueChanges.subscribe(serviceTypeId => {
      if (serviceTypeId) {
        this.serviceTypeService.getCategoriesByServiceType(serviceTypeId).subscribe({
          next: (categories) => {
            this.filteredCategories = categories;
            // If current categoryId is not in filtered list, clear it
            const currentCategoryId = this.serviceForm.get('categoryId')?.value;
            if (currentCategoryId && !categories.find(c => c.id === currentCategoryId)) {
              this.serviceForm.patchValue({ categoryId: '' });
            }
          },
          error: (error) => {
            console.error('Error loading categories for service type:', error);
            this.filteredCategories = [];
          }
        });
      } else {
        this.filteredCategories = [];
        this.serviceForm.patchValue({ categoryId: '' });
      }
    });
  }

  get hasCategories(): boolean {
    return this.filteredCategories.length > 0;
  }

  loadServiceTypes() {
    this.serviceTypeService.getAllServiceTypes().subscribe({
      next: (types) => {
        this.serviceTypes = types.filter(t => t.isActive);
      },
      error: (error) => {
        console.error('Error loading service types:', error);
      }
    });
  }

  loadOrganizations() {
    this.organizationService.getAllOrganizations().subscribe({
      next: (organizations) => {
        this.organizations = organizations;
      },
      error: (error) => {
        console.error('Error loading organizations:', error);
      }
    });
  }

  loadService(serviceId: string) {
    this.loading = true;
    this.error = '';

    this.serviceService.getServiceById(serviceId).subscribe({
      next: (service) => {
        this.populateForm(service);
        this.loading = false;
      },
      error: (error) => {
        this.error = error.message || 'Failed to load service';
        this.loading = false;
        console.error('Error loading service:', error);
      }
    });
  }

  populateForm(service: ServiceDto) {
    // Parse duration string to extract weeks number
    let durationInWeeks: number | null = null;
    if (service.duration) {
      const match = service.duration.match(/(\d+)/);
      if (match) {
        durationInWeeks = parseInt(match[1], 10);
      }
    }

    // Load categories for the service type first (if editing)
    if (service.serviceTypeId) {
      this.serviceTypeService.getCategoriesByServiceType(service.serviceTypeId).subscribe({
        next: (categories) => {
          this.filteredCategories = categories;
        }
      });
    }

    this.serviceForm.patchValue({
      name: service.name,
      description: service.description || '',
      serviceTypeId: service.serviceTypeId || null,
      categoryId: service.categoryId || '',
      providerOrganizationId: service.providerOrganizationId,
      contactEmail: service.contactInfo?.email || '',
      contactPhone: service.contactInfo?.phone || '',
      province: service.province || '',
      district: service.district || '',
      location: service.location || '',
      cost: service.cost,
      capacity: service.capacity,
      durationInWeeks: durationInWeeks,
      eligibilityCriteria: '',
      requiresReferral: false,
      requiresAssessment: false,
      isActive: service.isActive
    });
  }

  onSubmit() {
    if (this.serviceForm.invalid) {
      this.markFormGroupTouched(this.serviceForm);
      return;
    }

    this.saving = true;
    this.error = '';

    const formValue = this.serviceForm.getRawValue();

    if (this.isEditMode && this.serviceId) {
      const updateRequest: UpdateServiceDto = {
        name: formValue.name,
        description: formValue.description,
        serviceTypeId: formValue.serviceTypeId || undefined,
        categoryId: formValue.categoryId || undefined,
        cost: formValue.cost,
        duration: formValue.durationInWeeks ? `${formValue.durationInWeeks} weeks` : undefined,
        location: formValue.location || undefined,
        province: formValue.province || undefined,
        district: formValue.district || undefined,
        municipality: formValue.municipality || undefined,
        contactInfo: [formValue.contactPhone, formValue.contactEmail].filter(Boolean).join(', ') || undefined,
        capacity: formValue.capacity,
        isActive: formValue.isActive
      };

      this.serviceService.updateService(this.serviceId, updateRequest).subscribe({
        next: (service) => {
          this.formSubmitted = true;
          this.router.navigate(['/services', service.id]);
        },
        error: (error) => {
          this.error = error.message || 'Failed to update service';
          this.saving = false;
          console.error('Error updating service:', error);
        }
      });
    } else {
      const createRequest: any = {
        name: formValue.name,
        description: formValue.description,
        serviceTypeId: formValue.serviceTypeId || undefined,
        categoryId: formValue.categoryId || undefined,
        organizationId: formValue.providerOrganizationId,
        cost: formValue.cost,
        duration: formValue.durationInWeeks ? `${formValue.durationInWeeks} weeks` : undefined,
        location: formValue.location || undefined,
        contactInfo: [formValue.contactPhone, formValue.contactEmail].filter(Boolean).join(', ') || undefined,
        capacity: formValue.capacity,
        isActive: formValue.isActive
      };

      this.serviceService.createService(createRequest).subscribe({
        next: (service) => {
          this.formSubmitted = true;
          this.router.navigate(['/services', service.id]);
        },
        error: (error) => {
          this.error = error.message || 'Failed to create service';
          this.saving = false;
          console.error('Error creating service:', error);
        }
      });
    }
  }

  hasUnsavedChanges(): boolean {
    return this.serviceForm?.dirty && !this.formSubmitted;
  }

  onCancel() {
    if (this.isEditMode && this.serviceId) {
      this.router.navigate(['/services', this.serviceId]);
    } else {
      this.router.navigate(['/services']);
    }
  }

  private markFormGroupTouched(formGroup: FormGroup) {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }

  // Validation helpers
  isFieldInvalid(fieldName: string): boolean {
    const field = this.serviceForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.serviceForm.get(fieldName);
    if (field?.errors) {
      if (field.errors['required']) return 'This field is required';
      if (field.errors['email']) return 'Invalid email format';
      if (field.errors['maxLength']) return `Maximum ${field.errors['maxLength'].requiredLength} characters`;
      if (field.errors['min']) return `Minimum value is ${field.errors['min'].min}`;
    }
    return '';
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
}
