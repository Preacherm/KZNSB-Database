import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { 
  OrganizationService, 
  CreateOrganizationRequest,
  Province, 
  OrganizationType 
} from '../../service/organization/organization.service';
import { AuthService } from '../../service/auth.service';
import { HasUnsavedChanges } from '../../core/guards/unsaved-changes.guard';

@Component({
  selector: 'app-create-organization',
  templateUrl: './create-organization.component.html',
  styleUrls: ['./create-organization.component.scss']
})
export class CreateOrganizationComponent implements OnInit, OnDestroy, HasUnsavedChanges {
  organizationForm: FormGroup;
  loading = false;
  private formSubmitted = false;
  error = '';
  
  private destroy$ = new Subject<void>();
  
  // Form options
  provinces = this.organizationService.getProvinceOptions();
  organizationTypes = this.organizationService.getOrganizationTypeOptions();
  
  constructor(
    private formBuilder: FormBuilder,
    private router: Router,
    private organizationService: OrganizationService,
    private authService: AuthService
  ) {
    this.organizationForm = this.createForm();
  }

  ngOnInit(): void {
    // Check if user has permission to create organizations
    if (!this.canCreateOrganization()) {
      this.error = 'You do not have permission to create organizations.';
      setTimeout(() => {
        this.router.navigate(['/organizations']);
      }, 2000);
      return;
    }

    // Focus on the first input field after view initialization
    setTimeout(() => {
      const firstInput = document.getElementById('name');
      firstInput?.focus();
    }, 100);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private createForm(): FormGroup {
    return this.formBuilder.group({
      name: ['', [
        Validators.required, 
        Validators.maxLength(200), // Updated to 200 to match database
        Validators.pattern(/^[a-zA-Z0-9\s\-&().,]+$/)
      ]],
      type: ['', Validators.required],
      province: [''],
      district: ['', [
        Validators.maxLength(100),
        Validators.pattern(/^[a-zA-Z\s\-']*$/)
      ]],
      municipality: ['', [
        Validators.maxLength(100),
        Validators.pattern(/^[a-zA-Z\s\-']*$/)
      ]],
      registrationNumber: ['', [
        Validators.maxLength(50),
        Validators.pattern(/^[a-zA-Z0-9\-/]*$/)
      ]],
      // Add contact fields
      contactEmail: ['', [
        Validators.required,
        Validators.email,
        Validators.maxLength(100)
      ]],
      contactPhone: ['', [
        Validators.required,
        Validators.maxLength(15),
        Validators.pattern(/^[\+]?[0-9\-\(\)\s]+$/) // Phone number pattern
      ]]
    });
  }

  onSubmit(): void {
    if (this.organizationForm.invalid) {
      this.markFormGroupTouched();
      this.scrollToFirstError();
      return;
    }
  
    this.loading = true;
    this.error = '';
  
    const formValue = this.organizationForm.value;
    const createRequest: CreateOrganizationRequest = {
      name: formValue.name?.trim(),
      type: formValue.type,
      province: formValue.province?.trim() || undefined,
      district: formValue.district?.trim() || undefined,
      municipality: formValue.municipality?.trim() || undefined,
      registrationNumber: formValue.registrationNumber?.trim() || undefined,
      contactEmail: formValue.contactEmail?.trim(),  // Add this
      contactPhone: formValue.contactPhone?.trim()   // Add this
    };
  
    this.organizationService.createOrganization(createRequest)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (organization) => {
          this.showSuccessMessage('Organization created successfully!');
          this.formSubmitted = true;
          this.router.navigate(['/organizations']);
        },
        error: (error) => {
          this.handleError(error);
          this.loading = false;
        }
      });
  }

  hasUnsavedChanges(): boolean {
    return this.organizationForm?.dirty && !this.formSubmitted;
  }

  onCancel(): void {
    // Check if form has unsaved changes
    if (this.organizationForm.dirty) {
      const confirmLeave = confirm('You have unsaved changes. Are you sure you want to leave?');
      if (!confirmLeave) {
        return;
      }
    }
    this.router.navigate(['/organizations']);
  }

  onFieldChange(fieldName: string): void {
    // Clear field-specific errors when user starts typing
    const field = this.organizationForm.get(fieldName);
    if (field && field.invalid && field.touched) {
      field.markAsUntouched();
    }
    
    // Clear general error message when user makes changes
    if (this.error) {
      this.error = '';
    }
  }

  private markFormGroupTouched(): void {
    Object.keys(this.organizationForm.controls).forEach(key => {
      const control = this.organizationForm.get(key);
      control?.markAsTouched();
    });
  }

  private scrollToFirstError(): void {
    setTimeout(() => {
      const firstErrorElement = document.querySelector('.border-red-500, .text-red-500');
      if (firstErrorElement) {
        firstErrorElement.scrollIntoView({ 
          behavior: 'smooth', 
          block: 'center' 
        });
      }
    }, 100);
  }

  private handleError(error: any): void {
    console.error('Organization creation error:', error);
    
    if (error.status === 409) {
      this.error = 'An organization with this registration number already exists.';
    } else if (error.status === 403) {
      this.error = 'You do not have permission to create organizations.';
    } else if (error.status === 400) {
      // Handle validation errors from the backend
      if (error.error?.errors) {
        const validationErrors = error.error.errors;
        const errorMessages = Object.keys(validationErrors)
          .map(key => `${key}: ${validationErrors[key].join(', ')}`)
          .join('; ');
        this.error = errorMessages;
      } else {
        this.error = error.error?.message || 'Invalid data provided.';
      }
    } else {
      this.error = error.message || 'Failed to create organization. Please try again.';
    }
  }

  private showSuccessMessage(message: string): void {
    // For now, just log - you can implement toast notifications later
    console.log('Success:', message);
    
    // You could also show a temporary success message in the UI
    // or integrate with a notification service like ngx-toastr
  }

  // Form field getters for template
  get f() {
    return this.organizationForm.controls;
  }

  // Permission check
  canCreateOrganization(): boolean {
    return this.authService.hasAnyRole(['SuperAdmin', 'OrganizationAdmin']);
  }

  // Helper methods for template
  getCharacterCount(fieldName: string): number {
    const value = this.organizationForm.get(fieldName)?.value;
    return value ? value.length : 0;
  }

  getMaxLength(fieldName: string): number {
    const maxLengths: { [key: string]: number } = {
      name: 200, // Updated to 200
      district: 100,
      municipality: 100,
      registrationNumber: 50,
      contactEmail: 100,    // Add this
      contactPhone: 15      // Add this
    };
    
    return maxLengths[fieldName] || 100;
  }

  // Validation helper methods
  isFieldInvalid(fieldName: string): boolean {
    const field = this.organizationForm.get(fieldName);
    return !!(field && field.invalid && field.touched);
  }

  getFieldError(fieldName: string): string {
    const field = this.organizationForm.get(fieldName);
    if (field && field.errors && field.touched) {
      if (field.errors['required']) {
        return `${this.getFieldDisplayName(fieldName)} is required`;
      }
      if (field.errors['maxlength']) {
        return `${this.getFieldDisplayName(fieldName)} cannot exceed ${field.errors['maxlength'].requiredLength} characters`;
      }
      if (field.errors['pattern']) {
        return `${this.getFieldDisplayName(fieldName)} contains invalid characters`;
      }
    }
    return '';
  }

  private getFieldDisplayName(fieldName: string): string {
    const displayNames: { [key: string]: string } = {
      name: 'Organization name',
      type: 'Organization type',
      province: 'Province',
      district: 'District',
      municipality: 'Municipality',
      registrationNumber: 'Registration number',
      contactEmail: 'Contact email',    // Add this
      contactPhone: 'Contact phone'     // Add this
    };
    
    return displayNames[fieldName] || fieldName;
  }

  // Organization type description helper
  getTypeDescription(typeValue: string): string {
    const descriptions: { [key: string]: string } = {
      'NPO': 'Non-profit organizations providing disability services',
      'Government': 'Government departments and agencies',
      'HealthcareFacility': 'Hospitals, clinics, and healthcare providers',
      'EducationalInstitution': 'Schools, universities, and training centers',
      'CommunityBasedOrganization': 'Community-based disability organizations',
      'PrivateServiceProvider': 'Private companies providing disability services'
    };
    
    return descriptions[typeValue] || '';
  }
}