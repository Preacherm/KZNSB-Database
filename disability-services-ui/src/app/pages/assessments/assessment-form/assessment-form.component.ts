import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CaseService, CaseDetailDto } from '../../../service/case/case.service';
import { AssessmentService } from '../../../service/assessment/assessment.service';
import { AuthService } from '../../../service/auth.service';
import { HasUnsavedChanges } from '../../../core/guards/unsaved-changes.guard';

@Component({
  selector: 'app-assessment-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  template: `
    <div class="panel max-w-4xl mx-auto">
      <div class="mb-6 flex items-start justify-between">
        <div>
          <h1 class="text-2xl font-bold">New Assessment</h1>
          <p class="text-sm text-gray-500" *ngIf="caseDetail">Case {{ caseDetail.caseNumber }} - {{ caseDetail.personFullName }}</p>
        </div>
        <a class="btn btn-outline-secondary" [routerLink]="caseId ? ['/cases', caseId] : ['/cases']">Back</a>
      </div>

      <div *ngIf="error" class="mb-4 rounded border border-danger/30 bg-danger/10 p-3 text-danger">{{ error }}</div>

      <form [formGroup]="form" (ngSubmit)="submit()" class="grid grid-cols-1 gap-4 md:grid-cols-2">
        <div>
          <label class="form-label">Assessment Type *</label>
          <select class="form-select" formControlName="assessmentType">
            <option value="">Select type</option>
            <option value="Functional">Functional</option>
            <option value="Visual">Visual</option>
            <option value="Mobility">Mobility</option>
            <option value="AssistiveDevice">Assistive Device</option>
            <option value="Social">Social</option>
            <option value="Other">Other</option>
          </select>
        </div>
        <div>
          <label class="form-label">Scheduled Date *</label>
          <input class="form-input" type="datetime-local" formControlName="scheduledDate" />
        </div>
        <div class="md:col-span-2">
          <label class="form-label">Purpose *</label>
          <input class="form-input" formControlName="purpose" placeholder="Reason for the assessment" />
        </div>
        <div>
          <label class="form-label">Location</label>
          <input class="form-input" formControlName="location" />
        </div>
        <div>
          <label class="form-label">Estimated Duration (minutes)</label>
          <input class="form-input" type="number" formControlName="estimatedDurationMinutes" />
        </div>
        <div class="md:col-span-2">
          <label class="form-label">Instructions</label>
          <textarea class="form-textarea" rows="3" formControlName="instructions"></textarea>
        </div>
        <div class="md:col-span-2">
          <label class="form-label">Notes</label>
          <textarea class="form-textarea" rows="3" formControlName="notes"></textarea>
        </div>
        <label class="md:col-span-2 flex items-center gap-2 text-sm">
          <input type="checkbox" formControlName="consentProvided" />
          Consent has been provided for this assessment
        </label>
        <div class="md:col-span-2 flex justify-end gap-3">
          <a class="btn btn-secondary" [routerLink]="caseId ? ['/cases', caseId] : ['/cases']">Cancel</a>
          <button class="btn btn-primary" type="submit" [disabled]="saving || form.invalid">Save Assessment</button>
        </div>
      </form>
    </div>
  `
})
export class AssessmentFormComponent implements OnInit, HasUnsavedChanges {
  form = this.fb.group({
    assessmentType: ['', Validators.required],
    scheduledDate: ['', Validators.required],
    purpose: ['', [Validators.required, Validators.maxLength(500)]],
    location: [''],
    estimatedDurationMinutes: [120, [Validators.required, Validators.min(30)]],
    instructions: [''],
    notes: [''],
    consentProvided: [false, Validators.requiredTrue]
  });
  caseId = '';
  caseDetail: CaseDetailDto | null = null;
  saving = false;
  saved = false;
  error = '';

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private caseService: CaseService,
    private assessmentService: AssessmentService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.caseId = this.route.snapshot.queryParamMap.get('caseId') || '';
    if (this.caseId) {
      this.caseService.getCaseById(this.caseId).subscribe({
        next: caseDetail => this.caseDetail = caseDetail,
        error: error => this.error = error?.message || 'Failed to load case'
      });
    }
  }

  submit(): void {
    if (!this.caseDetail || this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const currentUser = this.authService.getCurrentUser();
    if (!currentUser?.id) {
      this.error = 'Current user could not be identified.';
      return;
    }

    this.saving = true;
    const value = this.form.getRawValue();
    this.assessmentService.createAssessment({
      personId: this.caseDetail.personId,
      caseId: this.caseId,
      assessorId: currentUser.id,
      assessmentType: value.assessmentType || '',
      scheduledDate: new Date(value.scheduledDate || '').toISOString(),
      purpose: value.purpose || '',
      location: value.location || undefined,
      estimatedDurationMinutes: value.estimatedDurationMinutes || 120,
      instructions: value.instructions || undefined,
      notes: value.notes || undefined,
      consentProvided: !!value.consentProvided
    }).subscribe({
      next: () => {
        this.saved = true;
        this.router.navigate(['/cases', this.caseId], { queryParams: { tab: 'assessments' } });
      },
      error: error => {
        this.error = error?.message || 'Failed to save assessment';
        this.saving = false;
      }
    });
  }

  hasUnsavedChanges(): boolean {
    return !this.saved && this.form.dirty;
  }
}
