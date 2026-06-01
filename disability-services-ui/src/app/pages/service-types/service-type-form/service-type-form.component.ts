import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import {
  ServiceTypeService,
  CreateServiceTypeDto,
  UpdateServiceTypeDto
} from '../../../service/service/service-type.service';
import { HasUnsavedChanges } from '../../../core/guards/unsaved-changes.guard';

@Component({
  selector: 'app-service-type-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './service-type-form.component.html',
  styleUrls: ['./service-type-form.component.css']
})
export class ServiceTypeFormComponent implements OnInit, HasUnsavedChanges {
  serviceTypeForm: FormGroup;
  loading = false;
  saving = false;
  private formSubmitted = false;
  error = '';
  isEditMode = false;
  serviceTypeId: string | null = null;

  constructor(
    private formBuilder: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private serviceTypeService: ServiceTypeService
  ) {
    this.serviceTypeForm = this.createForm();
  }

  ngOnInit() {
    this.serviceTypeId = this.route.snapshot.paramMap.get('id');
    if (this.serviceTypeId) {
      this.isEditMode = true;
      this.loadServiceType(this.serviceTypeId);
    }
  }

  private createForm(): FormGroup {
    return this.formBuilder.group({
      name: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', Validators.maxLength(1000)],
      icon: ['', Validators.maxLength(10)],
      color: ['', Validators.maxLength(20)],
      displayOrder: [0, [Validators.min(0)]],
      isActive: [true]
    });
  }

  loadServiceType(serviceTypeId: string) {
    this.loading = true;
    this.error = '';

    this.serviceTypeService.getServiceTypeById(serviceTypeId).subscribe({
      next: (serviceType) => {
        this.populateForm(serviceType);
        this.loading = false;
      },
      error: (error) => {
        this.error = error.message || 'Failed to load service type';
        this.loading = false;
        console.error('Error loading service type:', error);
      }
    });
  }

  populateForm(serviceType: any) {
    this.serviceTypeForm.patchValue({
      name: serviceType.name,
      description: serviceType.description || '',
      icon: serviceType.icon || '',
      color: serviceType.color || '',
      displayOrder: serviceType.displayOrder,
      isActive: serviceType.isActive
    });
  }

  onSubmit() {
    if (this.serviceTypeForm.invalid) {
      this.markFormGroupTouched(this.serviceTypeForm);
      return;
    }

    this.saving = true;
    this.error = '';

    const formValue = this.serviceTypeForm.value;

    if (this.isEditMode && this.serviceTypeId) {
      const updateRequest: UpdateServiceTypeDto = {
        name: formValue.name,
        description: formValue.description || undefined,
        icon: formValue.icon || undefined,
        color: formValue.color || undefined,
        displayOrder: formValue.displayOrder,
        isActive: formValue.isActive
      };

      this.serviceTypeService.updateServiceType(this.serviceTypeId, updateRequest).subscribe({
        next: () => {
          this.formSubmitted = true;
          this.router.navigate(['/services/types']);
        },
        error: (error) => {
          this.error = error.message || 'Failed to update service type';
          this.saving = false;
          console.error('Error updating service type:', error);
        }
      });
    } else {
      const createRequest: CreateServiceTypeDto = {
        name: formValue.name,
        description: formValue.description || undefined,
        icon: formValue.icon || undefined,
        color: formValue.color || undefined,
        displayOrder: formValue.displayOrder,
        isActive: formValue.isActive
      };

      this.serviceTypeService.createServiceType(createRequest).subscribe({
        next: () => {
          this.formSubmitted = true;
          this.router.navigate(['/services/types']);
        },
        error: (error) => {
          this.error = error.message || 'Failed to create service type';
          this.saving = false;
          console.error('Error creating service type:', error);
        }
      });
    }
  }

  hasUnsavedChanges(): boolean {
    return this.serviceTypeForm?.dirty && !this.formSubmitted;
  }

  onCancel() {
    this.router.navigate(['/services/types']);
  }

  private markFormGroupTouched(formGroup: FormGroup) {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }

  // Validation helpers
  isFieldInvalid(fieldName: string): boolean {
    const field = this.serviceTypeForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.serviceTypeForm.get(fieldName);
    if (field?.errors) {
      if (field.errors['required']) return 'This field is required';
      if (field.errors['maxLength']) return `Maximum ${field.errors['maxLength'].requiredLength} characters`;
      if (field.errors['min']) return `Minimum value is ${field.errors['min'].min}`;
    }
    return '';
  }
}
