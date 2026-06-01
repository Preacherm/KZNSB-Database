import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { 
  OrganizationService, 
  OrganizationDto, 
  Province, 
  OrganizationType 
} from '../../service/organization/organization.service';
import { AuthService } from '../../service/auth.service';
import { HasUnsavedChanges } from '../../core/guards/unsaved-changes.guard';

@Component({
  selector: 'app-organization-profile',
  templateUrl: './organization-profile.component.html',
  styleUrls: ['./organization-profile.component.scss']
})
export class OrganizationProfileComponent implements OnInit, HasUnsavedChanges {
  organization: OrganizationDto | null = null;
  loading = false;
  error = '';
  isEditMode = false;
  organizationForm: FormGroup;
  
  provinces = this.organizationService.getProvinceOptions();
  organizationTypes = this.organizationService.getOrganizationTypeOptions();
  
  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private formBuilder: FormBuilder,
    private organizationService: OrganizationService,
    private authService: AuthService
  ) {
    this.organizationForm = this.createForm();
  }

  ngOnInit() {
    const organizationId = this.route.snapshot.paramMap.get('id');
    if (organizationId) {
      this.loadOrganization(organizationId);
    }
  }

  private createForm(): FormGroup {
    return this.formBuilder.group({
      name: ['', [Validators.required, Validators.maxLength(100)]],
      type: ['', Validators.required],
      province: [''],
      district: ['', Validators.maxLength(100)],
      municipality: ['', Validators.maxLength(100)],
      registrationNumber: ['', Validators.maxLength(50)],
      isActive: [true]
    });
  }

  loadOrganization(id: string) {
    this.loading = true;
    this.error = '';

    this.organizationService.getOrganizationById(id).subscribe({
      next: (organization) => {
        this.organization = organization;
        this.populateForm(organization);
        this.loading = false;
      },
      error: (error) => {
        this.error = error.message || 'Failed to load organization';
        this.loading = false;
      }
    });
  }

  private populateForm(organization: OrganizationDto) {
    this.organizationForm.patchValue({
      name: organization.name,
      type: organization.type,
      province: organization.province,
      district: organization.district,
      municipality: organization.municipality,
      registrationNumber: organization.registrationNumber,
      isActive: organization.isActive
    });
  }

  toggleEditMode() {
    this.isEditMode = !this.isEditMode;
    if (!this.isEditMode && this.organization) {
      // Reset form when canceling edit
      this.populateForm(this.organization);
    }
  }

  onSubmit() {
    if (this.organizationForm.invalid || !this.organization) {
      return;
    }

    this.loading = true;
    this.error = '';

    const updateRequest = {
      name: this.organizationForm.value.name,
      province: this.organizationForm.value.province,
      district: this.organizationForm.value.district,
      municipality: this.organizationForm.value.municipality,
      registrationNumber: this.organizationForm.value.registrationNumber,
      isActive: this.organizationForm.value.isActive
    };

    this.organizationService.updateOrganization(this.organization.id, updateRequest).subscribe({
      next: (updatedOrganization) => {
        this.organization = updatedOrganization;
        this.isEditMode = false;
        this.loading = false;
        this.organizationForm.markAsPristine();
        this.showSuccessMessage('Organization updated successfully!');
      },
      error: (error) => {
        this.error = error.message || 'Failed to update organization';
        this.loading = false;
      }
    });
  }

  hasUnsavedChanges(): boolean {
    return this.organizationForm?.dirty && this.isEditMode;
  }

  deactivateOrganization() {
    if (!this.organization || !confirm('Are you sure you want to deactivate this organization?')) {
      return;
    }

    this.loading = true;
    this.organizationService.deactivateOrganization(this.organization.id).subscribe({
      next: () => {
        this.showSuccessMessage('Organization deactivated successfully!');
        this.router.navigate(['/organizations']);
      },
      error: (error) => {
        this.error = error.message || 'Failed to deactivate organization';
        this.loading = false;
      }
    });
  }

  private showSuccessMessage(message: string) {
    // You can implement a toast notification here
    console.log('Success:', message);
  }

  get f() {
    return this.organizationForm.controls;
  }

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
      month: 'long',
      day: 'numeric'
    });
  }

  canEdit(): boolean {
    // Check if user has permission to edit organizations
    return this.authService.hasAnyRole(['SuperAdmin', 'OrganizationAdmin']);
  }

  canDeactivate(): boolean {
    // Check if user has permission to deactivate organizations
    return this.authService.hasRole('SuperAdmin');
  }

  // Safe access helpers for template
  getOrganizationName(): string {
    return this.organization?.name || '';
  }

  getOrganizationInitial(): string {
    return this.organization?.name?.charAt(0)?.toUpperCase() || '';
  }

  isOrganizationActive(): boolean {
    return this.organization?.isActive || false;
  }

  getOrganizationProvince(): string {
    return this.organization?.province ? this.getProvinceLabel(this.organization.province) : '';
  }

  getOrganizationDistrict(): string {
    return this.organization?.district || '';
  }

  getOrganizationMunicipality(): string {
    return this.organization?.municipality || '';
  }

  getOrganizationRegistrationNumber(): string {
    return this.organization?.registrationNumber || '';
  }

  getUsersCount(): number {
    return this.organization?.users?.length || 0;
  }

  getServicesCount(): number {
    return this.organization?.services?.length || 0;
  }

  getOrganizationCreatedDate(): string {
    return this.organization?.createdAt ? this.formatDate(this.organization.createdAt) : '';
  }

  getOrganizationUpdatedDate(): string {
    return this.organization?.updatedAt ? this.formatDate(this.organization.updatedAt) : '';
  }

  getOrganizationId(): string {
    return this.organization?.id || '';
  }
}