import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CaseNoteService, NotePriority, NoteType } from '../../../service/case-note/case-note.service';
import { CaseService, CaseDetailDto } from '../../../service/case/case.service';
import { UserDto, UserService } from '../../../service/user/user.service';
import { HasUnsavedChanges } from '../../../core/guards/unsaved-changes.guard';

@Component({
  selector: 'app-case-note-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  template: `
    <div class="panel max-w-4xl mx-auto">
      <div class="mb-6 flex items-start justify-between">
        <div>
          <h1 class="text-2xl font-bold">{{ noteId ? 'Edit Case Note' : 'New Case Note' }}</h1>
          <p class="text-sm text-gray-500" *ngIf="caseDetail">Case {{ caseDetail.caseNumber }} - {{ caseDetail.personFullName }}</p>
        </div>
        <a class="btn btn-outline-secondary" [routerLink]="caseId ? ['/cases', caseId] : ['/cases']">Back</a>
      </div>

      <div *ngIf="error" class="mb-4 rounded border border-danger/30 bg-danger/10 p-3 text-danger">{{ error }}</div>

      <form [formGroup]="form" (ngSubmit)="submit()" class="grid grid-cols-1 gap-4 md:grid-cols-2">
        <div class="md:col-span-2">
          <label class="form-label">Title *</label>
          <input class="form-input" formControlName="title" />
        </div>
        <div>
          <label class="form-label">Note Type *</label>
          <select class="form-select" formControlName="noteType">
            <option *ngFor="let type of noteTypes" [value]="type">{{ type }}</option>
          </select>
        </div>
        <div>
          <label class="form-label">Priority *</label>
          <select class="form-select" formControlName="priority">
            <option *ngFor="let priority of priorities" [value]="priority">{{ priority }}</option>
          </select>
        </div>
        <div>
          <label class="form-label">Assigned To</label>
          <select class="form-select" formControlName="assignedToId">
            <option value="">No assignment</option>
            <option *ngFor="let user of users" [value]="user.id">{{ user.firstName }} {{ user.lastName }} - {{ user.role }}</option>
          </select>
        </div>
        <div>
          <label class="form-label">Follow-up Date</label>
          <input class="form-input" type="date" formControlName="followUpDate" />
        </div>
        <div class="md:col-span-2">
          <label class="form-label">Tags</label>
          <input class="form-input" formControlName="tags" placeholder="Comma separated, e.g. assistive-device, follow-up" />
        </div>
        <div class="md:col-span-2">
          <label class="form-label">Content *</label>
          <textarea class="form-textarea" rows="8" formControlName="content"></textarea>
        </div>
        <label class="flex items-center gap-2 text-sm">
          <input type="checkbox" formControlName="isConfidential" />
          Confidential note
        </label>
        <label class="flex items-center gap-2 text-sm">
          <input type="checkbox" formControlName="requiresApproval" />
          Request review / approval (optional)
        </label>
        <div class="md:col-span-2 flex justify-end gap-3">
          <a class="btn btn-secondary" [routerLink]="caseId ? ['/cases', caseId] : ['/cases']">Cancel</a>
          <button class="btn btn-primary" type="submit" [disabled]="saving || form.invalid">Save Note</button>
        </div>
      </form>
    </div>
  `
})
export class CaseNoteFormComponent implements OnInit, HasUnsavedChanges {
  form = this.fb.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    content: ['', Validators.required],
    noteType: [NoteType.Progress, Validators.required],
    priority: [NotePriority.Normal, Validators.required],
    tags: [''],
    followUpDate: [''],
    assignedToId: [''],
    isConfidential: [false],
    requiresApproval: [false]
  });
  noteTypes = Object.values(NoteType);
  priorities = Object.values(NotePriority);
  caseId = '';
  noteId = '';
  caseDetail: CaseDetailDto | null = null;
  users: UserDto[] = [];
  saving = false;
  saved = false;
  error = '';

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private caseNoteService: CaseNoteService,
    private caseService: CaseService,
    private userService: UserService
  ) {}

  ngOnInit(): void {
    this.caseId = this.route.snapshot.queryParamMap.get('caseId') || '';
    this.noteId = this.route.snapshot.paramMap.get('id') || '';
    this.loadUsers();
    if (this.caseId) this.loadCase();
    if (this.noteId) this.loadNote();
  }

  private loadUsers(): void {
    this.userService.searchUsers({ page: 1, pageSize: 100, isActive: true }).subscribe({
      next: result => this.users = result.items,
      error: () => this.users = []
    });
  }

  private loadCase(): void {
    this.caseService.getCaseById(this.caseId).subscribe({
      next: caseDetail => this.caseDetail = caseDetail,
      error: error => this.error = error?.message || 'Failed to load case'
    });
  }

  private loadNote(): void {
    this.caseNoteService.getCaseNoteById(this.noteId).subscribe({
      next: note => {
        this.caseId = note.caseId;
        this.loadCase();
        this.form.patchValue({
          title: note.title,
          content: note.content,
          noteType: note.noteType,
          priority: note.priority,
          tags: note.tags,
          followUpDate: note.followUpDate ? new Date(note.followUpDate).toISOString().split('T')[0] : '',
          assignedToId: note.assignedToId || '',
          isConfidential: note.isConfidential,
          requiresApproval: note.requiresApproval
        });
      },
      error: error => this.error = error?.message || 'Failed to load note'
    });
  }

  submit(): void {
    if (!this.caseId || this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving = true;
    const value = this.form.getRawValue();
    const payload = {
      title: value.title || '',
      content: value.content || '',
      type: value.noteType || NoteType.Progress,
      isConfidential: !!value.isConfidential,
      noteType: value.noteType || NoteType.Progress,
      priority: value.priority || NotePriority.Normal,
      tags: value.tags || '',
      followUpDate: value.followUpDate ? new Date(value.followUpDate) : null,
      assignedToId: value.assignedToId || null,
      requiresApproval: !!value.requiresApproval
    };

    const request$ = this.noteId
      ? this.caseNoteService.updateCaseNote(this.noteId, { ...payload, isFollowUpComplete: false })
      : this.caseNoteService.createCaseNote({ ...payload, caseId: this.caseId });

    request$.subscribe({
      next: note => {
        this.saved = true;
        this.router.navigate(['/case-notes', note.id]);
      },
      error: error => {
        this.error = error?.message || 'Failed to save note';
        this.saving = false;
      }
    });
  }

  hasUnsavedChanges(): boolean {
    return !this.saved && this.form.dirty;
  }
}
