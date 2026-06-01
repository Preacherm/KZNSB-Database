import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CaseNoteDto, CaseNoteService } from '../../../service/case-note/case-note.service';
import { AuthService } from '../../../service/auth.service';

@Component({
  selector: 'app-case-note-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="panel max-w-5xl mx-auto" *ngIf="note">
      <div class="mb-6 flex flex-col gap-4 md:flex-row md:items-start md:justify-between">
        <div>
          <div class="mb-2 text-sm text-gray-500">
            <a [routerLink]="['/cases', note.caseId]" class="text-primary hover:underline">Case {{ note.caseNumber || 'Details' }}</a>
          </div>
          <h1 class="text-2xl font-bold">{{ note.title }}</h1>
          <p class="text-sm text-gray-500">
            {{ note.noteType }} | {{ note.priority }} | {{ note.createdAt | date:'dd MMM yyyy HH:mm' }}
          </p>
        </div>
        <div class="flex flex-wrap gap-2">
          <a class="btn btn-secondary" [routerLink]="['/case-notes', note.id, 'edit']">Edit</a>
          <button class="btn btn-success" *ngIf="canApprove() && note.requiresApproval && !note.isApproved" (click)="approve()">Approve</button>
          <button class="btn btn-danger" *ngIf="canApprove() && note.requiresApproval && !note.isApproved" (click)="openRejectModal()">Reject</button>
          <button class="btn btn-outline-primary" *ngIf="note.followUpDate && !note.isFollowUpComplete" (click)="completeFollowUp()">Complete Follow-up</button>
        </div>
      </div>

      <div *ngIf="message" class="mb-4 rounded bg-green-50 p-3 text-green-700">{{ message }}</div>
      <div *ngIf="error" class="mb-4 rounded border border-danger/30 bg-danger/10 p-3 text-danger">{{ error }}</div>

      <div class="mb-6 grid grid-cols-1 gap-3 md:grid-cols-3">
        <div class="rounded border p-3"><div class="text-xs text-gray-500">Author</div><div>{{ note.author?.firstName }} {{ note.author?.lastName }}</div></div>
        <div class="rounded border p-3"><div class="text-xs text-gray-500">Approval</div><div>{{ note.isApproved ? 'Approved' : (note.requiresApproval ? 'Pending' : 'Not required') }}</div></div>
        <div class="rounded border p-3"><div class="text-xs text-gray-500">Follow-up</div><div>{{ note.followUpDate ? (note.followUpDate | date:'dd MMM yyyy') : 'None' }}</div></div>
      </div>

      <div class="prose max-w-none whitespace-pre-wrap rounded border bg-white p-4 dark:bg-gray-900">{{ note.content }}</div>

      <div class="mt-8">
        <h2 class="mb-3 text-lg font-semibold">Comments</h2>
        <div *ngIf="note.comments.length === 0" class="mb-3 text-sm text-gray-500">No comments yet.</div>
        <div *ngFor="let comment of note.comments" class="mb-3 rounded border p-3">
          <div class="mb-1 text-sm text-gray-500">{{ comment.authorName }} | {{ comment.createdAt | date:'dd MMM yyyy HH:mm' }}</div>
          <div class="whitespace-pre-wrap">{{ comment.content }}</div>
        </div>
        <textarea class="form-textarea mb-3" rows="3" [(ngModel)]="commentText" placeholder="Add a comment"></textarea>
        <button class="btn btn-primary" (click)="addComment()" [disabled]="!commentText.trim()">Add Comment</button>
      </div>
    </div>

    <div class="fixed inset-0 z-50 flex items-center justify-center bg-black/50 px-4" *ngIf="showRejectModal">
      <div class="w-full max-w-lg rounded-lg bg-white p-6 shadow-xl dark:bg-gray-900">
        <div class="mb-4 flex items-start justify-between gap-4">
          <div>
            <h2 class="text-xl font-semibold">Reject Approval Note</h2>
            <p class="mt-1 text-sm text-gray-500">Add a reason so the author knows what needs to change.</p>
          </div>
          <button class="btn-close" type="button" (click)="closeRejectModal()" aria-label="Close"></button>
        </div>

        <div *ngIf="rejectError" class="mb-4 rounded border border-danger/30 bg-danger/10 p-3 text-sm text-danger">
          {{ rejectError }}
        </div>

        <label class="mb-2 block text-sm font-medium">Reason for rejection</label>
        <textarea
          class="form-textarea"
          rows="4"
          [(ngModel)]="rejectionReason"
          (ngModelChange)="rejectError = ''"
          placeholder="Explain why this note is being rejected"></textarea>

        <div class="mt-5 flex justify-end gap-2">
          <button class="btn btn-secondary" type="button" (click)="closeRejectModal()" [disabled]="isRejecting">Cancel</button>
          <button class="btn btn-danger" type="button" (click)="confirmReject()" [disabled]="isRejecting">
            {{ isRejecting ? 'Rejecting...' : 'Reject Note' }}
          </button>
        </div>
      </div>
    </div>
  `
})
export class CaseNoteDetailComponent implements OnInit {
  note: CaseNoteDto | null = null;
  commentText = '';
  message = '';
  error = '';
  showRejectModal = false;
  rejectionReason = '';
  rejectError = '';
  isRejecting = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private caseNoteService: CaseNoteService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.loadNote();
  }

  loadNote(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) return;
    this.caseNoteService.getCaseNoteById(id).subscribe({
      next: note => this.note = note,
      error: error => this.error = error?.message || 'Failed to load note'
    });
  }

  canApprove(): boolean {
    return this.authService.hasAnyRole(['SuperAdmin', 'OrganizationAdmin', 'Supervisor', 'SocialWorker']);
  }

  approve(): void {
    if (!this.note) return;
    this.caseNoteService.approveCaseNote(this.note.id).subscribe({
      next: () => { this.message = 'Note approved.'; this.loadNote(); },
      error: error => this.error = error?.message || 'Failed to approve note'
    });
  }

  openRejectModal(): void {
    if (!this.note) return;
    this.error = '';
    this.message = '';
    this.rejectionReason = '';
    this.rejectError = '';
    this.showRejectModal = true;
  }

  closeRejectModal(): void {
    if (this.isRejecting) return;
    this.showRejectModal = false;
    this.rejectionReason = '';
    this.rejectError = '';
  }

  confirmReject(): void {
    if (!this.note || this.isRejecting) return;

    const reason = this.rejectionReason.trim();
    if (!reason) {
      this.rejectError = 'Please add a reason for rejecting this note.';
      return;
    }

    this.isRejecting = true;
    this.caseNoteService.rejectCaseNote(this.note.id, reason).subscribe({
      next: () => {
        this.isRejecting = false;
        this.showRejectModal = false;
        this.rejectionReason = '';
        this.message = 'Note rejected.';
        this.loadNote();
      },
      error: error => {
        this.isRejecting = false;
        this.rejectError = error?.message || 'Failed to reject note';
      }
    });
  }

  completeFollowUp(): void {
    if (!this.note) return;
    this.caseNoteService.completeFollowUp(this.note.id).subscribe({
      next: () => { this.message = 'Follow-up completed.'; this.loadNote(); },
      error: error => this.error = error?.message || 'Failed to complete follow-up'
    });
  }

  addComment(): void {
    if (!this.note || !this.commentText.trim()) return;
    this.caseNoteService.addComment(this.note.id, { content: this.commentText.trim() }).subscribe({
      next: () => {
        this.commentText = '';
        this.loadNote();
      },
      error: error => this.error = error?.message || 'Failed to add comment'
    });
  }
}
