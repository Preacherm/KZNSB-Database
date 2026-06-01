import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import {
  ServiceReferralService,
  ServiceReferralDto,
  ReferralStatus,
  ReferralPriority,
  ReferralUrgency,
  CreateServiceReferralDto,
  UpdateServiceReferralDto
} from '../../../service/service/service-referral.service';
import { ServiceService, ServiceDto } from '../../../service/service/service.service';
import { CaseService, CaseDto } from '../../../service/case/case.service';
import { HasUnsavedChanges } from '../../../core/guards/unsaved-changes.guard';

@Component({
  selector: 'app-service-referral-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './service-referral-form.component.html',
  styleUrl: './service-referral-form.component.css'
})
export class ServiceReferralFormComponent implements OnInit, HasUnsavedChanges {
  referralForm: FormGroup;
  loading = false;
  saving = false;
  private formSubmitted = false;
  error = '';
  isEditMode = false;
  referralId: string | null = null;

  cases: CaseDto[] = [];
  services: ServiceDto[] = [];

  statuses: { value: ReferralStatus; label: string }[] = [];
  priorities: { value: ReferralPriority; label: string }[] = [];
  urgencies: { value: ReferralUrgency; label: string }[] = [];

  constructor(
    private formBuilder: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private referralService: ServiceReferralService,
    private serviceService: ServiceService,
    private caseService: CaseService
  ) {
    this.referralForm = this.createForm();
    this.statuses = this.referralService.getReferralStatuses();
    this.priorities = this.referralService.getReferralPriorities();
    this.urgencies = this.referralService.getReferralUrgencies();
  }

  ngOnInit() {
    this.loadServices();
    this.loadCases();

    // Check for query params (e.g., from service detail page)
    const serviceId = this.route.snapshot.queryParamMap.get('serviceId');
    const caseId = this.route.snapshot.queryParamMap.get('caseId');

    if (serviceId) {
      this.referralForm.patchValue({ serviceId });
    }
    if (caseId) {
      this.referralForm.patchValue({ caseId });
    }

    this.referralId = this.route.snapshot.paramMap.get('id');
    if (this.referralId) {
      this.isEditMode = true;
      this.loadReferral(this.referralId);
    }
  }

  private createForm(): FormGroup {
    return this.formBuilder.group({
      caseId: ['', Validators.required],
      serviceId: ['', Validators.required],
      receivingOrganizationId: [''],
      reason: ['', [Validators.required, Validators.maxLength(2000)]],
      priority: [ReferralPriority.Medium, Validators.required],
      urgency: [ReferralUrgency.Routine, Validators.required],
      status: [ReferralStatus.Pending],

      // Dates
      expectedStartDate: [''],
      actualStartDate: [''],
      completedDate: [''],

      // Follow-up
      followUpRequired: [false],
      followUpDate: [''],

      // Consent
      consentObtained: [false],
      consentDate: [''],

      // Additional
      notes: ['', Validators.maxLength(2000)],
      outcome: ['', Validators.maxLength(2000)]
    });
  }

  loadServices() {
    this.serviceService.searchServices({ page: 1, pageSize: 1000, isActive: true }).subscribe({
      next: (response) => {
        this.services = response.items;
      },
      error: (error) => {
        console.error('Error loading services:', error);
      }
    });
  }

  loadCases() {
    this.caseService.searchCases({ page: 1, pageSize: 1000 }).subscribe({
      next: (response) => {
        this.cases = response.items;
      },
      error: (error) => {
        console.error('Error loading cases:', error);
      }
    });
  }

  loadReferral(referralId: string) {
    this.loading = true;
    this.error = '';

    this.referralService.getReferralById(referralId).subscribe({
      next: (referral) => {
        this.populateForm(referral);
        this.loading = false;
      },
      error: (error) => {
        this.error = error.message || 'Failed to load service referral';
        this.loading = false;
        console.error('Error loading referral:', error);
      }
    });
  }

  populateForm(referral: ServiceReferralDto) {
    this.referralForm.patchValue({
      caseId: referral.caseId || '',
      serviceId: referral.serviceId || '',
      receivingOrganizationId: referral.receivingOrganizationId || '',
      reason: referral.reason || '',
      priority: referral.priority,
      urgency: referral.urgency,
      status: referral.status,

      expectedStartDate: this.formatDateForInput(referral.expectedStartDate),
      actualStartDate: this.formatDateForInput(referral.actualStartDate),
      completedDate: this.formatDateForInput(referral.completedDate),

      followUpRequired: referral.followUpRequired || false,
      followUpDate: this.formatDateForInput(referral.followUpDate),

      consentObtained: referral.consentObtained || false,
      consentDate: this.formatDateForInput(referral.consentDate),

      notes: referral.notes || '',
      outcome: referral.outcome || ''
    });
  }

  onSubmit() {
    if (this.referralForm.invalid) {
      this.markFormGroupTouched(this.referralForm);
      return;
    }

    this.saving = true;
    this.error = '';

    const formValue = this.referralForm.value;

    if (this.isEditMode && this.referralId) {
      const updateRequest: UpdateServiceReferralDto = {
        priority: formValue.priority,
        urgency: formValue.urgency,
        status: formValue.status,
        appointmentDate: formValue.expectedStartDate || undefined,
        completionDate: formValue.completedDate || undefined,
        followUpDate: formValue.followUpDate || undefined,
        notes: formValue.notes || undefined,
        outcome: formValue.outcome || undefined
      };

      this.referralService.updateReferral(this.referralId, updateRequest).subscribe({
        next: (referral) => {
          this.formSubmitted = true;
          this.router.navigate(['/service-referrals', referral.id]);
        },
        error: (error) => {
          this.error = error.message || 'Failed to update service referral';
          this.saving = false;
          console.error('Error updating referral:', error);
        }
      });
    } else {
      const createRequest: CreateServiceReferralDto = {
        caseId: formValue.caseId,
        serviceId: formValue.serviceId,
        receivingOrganizationId: formValue.receivingOrganizationId || undefined,
        priority: formValue.priority,
        urgency: formValue.urgency,
        appointmentDate: formValue.expectedStartDate || undefined,
        referralReason: formValue.reason,
        notes: formValue.notes || undefined,
        followUpDate: formValue.followUpDate || undefined,
        consentProvided: formValue.consentObtained,
        consentDate: formValue.consentDate || undefined
      };

      this.referralService.createReferral(createRequest).subscribe({
        next: (referral) => {
          this.formSubmitted = true;
          this.router.navigate(['/service-referrals', referral.id]);
        },
        error: (error) => {
          this.error = error.message || 'Failed to create service referral';
          this.saving = false;
          console.error('Error creating referral:', error);
        }
      });
    }
  }

  hasUnsavedChanges(): boolean {
    return this.referralForm?.dirty && !this.formSubmitted;
  }

  onCancel() {
    if (this.isEditMode && this.referralId) {
      this.router.navigate(['/service-referrals', this.referralId]);
    } else {
      this.router.navigate(['/service-referrals']);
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
    const field = this.referralForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.referralForm.get(fieldName);
    if (field?.errors) {
      if (field.errors['required']) return 'This field is required';
      if (field.errors['maxLength']) return `Maximum ${field.errors['maxLength'].requiredLength} characters`;
    }
    return '';
  }

  // Utility methods
  private formatDateForInput(date: Date | string | undefined): string {
    if (!date) return '';
    const d = new Date(date);
    return d.toISOString().split('T')[0];
  }

  getServiceName(serviceId: string): string {
    const service = this.services.find(s => s.id === serviceId);
    return service ? service.name : '';
  }

  getCaseName(caseId: string): string {
    const caseItem = this.cases.find(c => c.id === caseId);
    return caseItem ? caseItem.caseNumber : '';
  }
}
