import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CaseDocumentService } from '../../../service/case-document/case-document.service';
import { CaseService, CaseDetailDto } from '../../../service/case/case.service';
import { HasUnsavedChanges } from '../../../core/guards/unsaved-changes.guard';

@Component({
  selector: 'app-document-upload',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  template: `
    <div class="document-upload-page">
      <div class="document-upload-shell">
        <div class="upload-header">
          <div>
            <a class="breadcrumb-link" [routerLink]="caseId ? ['/cases', caseId] : ['/cases']">Cases</a>
            <span class="breadcrumb-separator">/</span>
            <span class="breadcrumb-current">Upload document</span>
            <h1>Upload Case Document</h1>
            <p *ngIf="caseDetail">Case {{ caseDetail.caseNumber }} - {{ caseDetail.personFullName }}</p>
          </div>
          <a class="btn btn-outline-secondary" [routerLink]="caseId ? ['/cases', caseId] : ['/cases']">Back</a>
        </div>

        <div *ngIf="error" class="upload-error">{{ error }}</div>

        <form [formGroup]="form" (ngSubmit)="submit()" class="upload-form">
          <section class="form-section">
            <h2>Document Details</h2>
            <div class="form-grid">
              <div>
                <label class="form-label">Document Name *</label>
                <input class="form-input" formControlName="documentName" />
              </div>
              <div>
                <label class="form-label">Document Type *</label>
                <select class="form-select" formControlName="documentType">
                  <option value="">Select type</option>
                  <option *ngFor="let type of documentTypes" [value]="type.value">{{ type.label }}</option>
                </select>
              </div>
              <div>
                <label class="form-label">Category *</label>
                <select class="form-select" formControlName="category">
                  <option value="">Select category</option>
                  <option *ngFor="let category of categories" [value]="category.value">{{ category.label }}</option>
                </select>
              </div>
              <div>
                <label class="form-label">Expiry Date</label>
                <input class="form-input" type="date" formControlName="expiryDate" />
              </div>
              <div class="wide">
                <label class="form-label">Description</label>
                <textarea class="form-textarea" rows="4" formControlName="description"></textarea>
              </div>
            </div>
          </section>

          <section class="form-section">
            <h2>File</h2>
            <label class="file-drop">
              <input type="file" (change)="onFileSelected($event)" />
              <span class="file-title">{{ selectedFile?.name || 'Choose a document to upload' }}</span>
              <span class="file-meta" *ngIf="!selectedFile">PDF, Word, image, or spreadsheet files</span>
              <span class="file-meta" *ngIf="selectedFile">{{ formatFileSize(selectedFile.size) }}</span>
            </label>

            <label class="confidential-row">
              <input type="checkbox" formControlName="isConfidential" />
              <span>Confidential document</span>
            </label>
          </section>

          <div class="actions-row">
            <a class="btn btn-secondary" [routerLink]="caseId ? ['/cases', caseId] : ['/cases']">Cancel</a>
            <button class="btn btn-primary" type="submit" [disabled]="saving || form.invalid || !selectedFile">
              {{ saving ? 'Uploading...' : 'Upload Document' }}
            </button>
          </div>
        </form>
      </div>
    </div>
  `,
  styles: [`
    .document-upload-page {
      min-height: calc(100vh - 90px);
      background: #f7f8fb;
      padding: 24px;
    }

    .document-upload-shell {
      max-width: 1180px;
      margin: 0 auto;
      background: #fff;
      border: 1px solid #e5e7eb;
      border-radius: 8px;
      box-shadow: 0 1px 3px rgba(15, 23, 42, 0.08);
      padding: 24px;
    }

    .upload-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      gap: 16px;
      border-bottom: 1px solid #e5e7eb;
      padding-bottom: 18px;
      margin-bottom: 20px;
    }

    .upload-header h1 {
      margin: 8px 0 4px;
      color: #0f172a;
      font-size: 26px;
      font-weight: 700;
      line-height: 1.2;
    }

    .upload-header p {
      margin: 0;
      color: #64748b;
      font-size: 14px;
    }

    .breadcrumb-link {
      color: #2563eb;
      font-size: 13px;
      text-decoration: none;
    }

    .breadcrumb-link:hover { text-decoration: underline; }
    .breadcrumb-separator { color: #cbd5e1; margin: 0 6px; }
    .breadcrumb-current { color: #64748b; font-size: 13px; }

    .upload-error {
      margin-bottom: 18px;
      border: 1px solid #fecaca;
      border-radius: 6px;
      background: #fef2f2;
      color: #b91c1c;
      padding: 12px 14px;
      font-size: 14px;
    }

    .upload-form {
      display: grid;
      gap: 18px;
    }

    .form-section {
      border: 1px solid #e5e7eb;
      border-radius: 8px;
      background: #fff;
      padding: 18px;
    }

    .form-section h2 {
      margin: 0 0 14px;
      color: #111827;
      font-size: 16px;
      font-weight: 700;
    }

    .form-grid {
      display: grid;
      grid-template-columns: repeat(2, minmax(0, 1fr));
      gap: 16px;
    }

    .wide { grid-column: 1 / -1; }

    .file-drop {
      display: flex;
      flex-direction: column;
      justify-content: center;
      min-height: 112px;
      border: 1px dashed #94a3b8;
      border-radius: 8px;
      background: #f8fafc;
      padding: 18px;
      cursor: pointer;
      transition: border-color 0.2s, background 0.2s;
    }

    .file-drop:hover {
      border-color: #7c3aed;
      background: #faf7ff;
    }

    .file-drop input { display: none; }

    .file-title {
      color: #111827;
      font-size: 15px;
      font-weight: 700;
    }

    .file-meta {
      margin-top: 4px;
      color: #64748b;
      font-size: 13px;
    }

    .confidential-row {
      display: inline-flex;
      align-items: center;
      gap: 8px;
      margin-top: 14px;
      color: #334155;
      font-size: 14px;
    }

    .actions-row {
      display: flex;
      justify-content: flex-end;
      gap: 12px;
      border-top: 1px solid #e5e7eb;
      padding-top: 18px;
    }

    @media (max-width: 720px) {
      .document-upload-page { padding: 12px; }
      .document-upload-shell { padding: 16px; }
      .upload-header { flex-direction: column; }
      .form-grid { grid-template-columns: 1fr; }
      .actions-row { flex-direction: column-reverse; }
      .actions-row .btn { width: 100%; }
    }
  `]
})
export class DocumentUploadComponent implements OnInit, HasUnsavedChanges {
  form = this.fb.group({
    documentName: ['', [Validators.required, Validators.maxLength(200)]],
    documentType: ['', Validators.required],
    category: ['', Validators.required],
    expiryDate: [''],
    description: [''],
    isConfidential: [false]
  });
  caseId = '';
  caseDetail: CaseDetailDto | null = null;
  selectedFile: File | null = null;
  documentTypes = this.caseDocumentService.getDocumentTypes();
  categories = this.caseDocumentService.getDocumentCategories();
  saving = false;
  saved = false;
  error = '';

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private caseService: CaseService,
    private caseDocumentService: CaseDocumentService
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

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedFile = input.files?.[0] || null;
    if (this.selectedFile && !this.form.get('documentName')?.value) {
      this.form.patchValue({ documentName: this.selectedFile.name });
    }
  }

  submit(): void {
    if (!this.caseId || this.form.invalid || !this.selectedFile) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving = true;
    this.error = '';
    const value = this.form.getRawValue();
    this.caseDocumentService.createCaseDocument({
      caseId: this.caseId,
      documentName: value.documentName || this.selectedFile.name,
      documentType: Number(value.documentType || 99),
      description: value.description || undefined,
      expiryDate: value.expiryDate ? new Date(value.expiryDate) : undefined,
      isConfidential: !!value.isConfidential,
      category: Number(value.category || 99)
    }).subscribe({
      next: document => {
        this.caseDocumentService.uploadDocument(document.id, this.selectedFile!).subscribe({
          next: () => {
            this.saved = true;
            this.router.navigate(['/cases', this.caseId], { queryParams: { tab: 'documents' } });
          },
          error: error => {
            this.error = this.getErrorMessage(error, 'Document record was created, but file upload failed.');
            this.saving = false;
          }
        });
      },
      error: error => {
        this.error = this.getErrorMessage(error, 'Failed to create document');
        this.saving = false;
      }
    });
  }

  hasUnsavedChanges(): boolean {
    return !this.saved && (this.form.dirty || !!this.selectedFile);
  }

  formatFileSize(bytes: number): string {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${Math.round(bytes / 1024)} KB`;
    return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
  }

  private getErrorMessage(error: any, fallback: string): string {
    const validationErrors = error?.error?.errors;
    if (validationErrors && typeof validationErrors === 'object') {
      return Object.values(validationErrors).flat().join(' ');
    }

    if (typeof error?.error === 'string') return error.error;
    return error?.error?.message || fallback;
  }
}
