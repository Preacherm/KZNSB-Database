import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

export type PasswordResetModalMode = 'form' | 'result';

@Component({
  selector: 'app-password-reset-modal',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div *ngIf="visible" class="fixed inset-0 z-[999] flex items-center justify-center overflow-auto bg-black/60 px-4 py-8"
         (click)="onBackdropClick($event)">
      <div class="w-full max-w-lg overflow-hidden rounded-lg bg-white shadow-xl dark:bg-[#0e1726]">
        <div class="flex items-center gap-3 bg-[#fbfbfb] px-5 py-4 dark:bg-[#121c2c]">
          <div class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-amber-100 text-amber-600 dark:bg-amber-900/30">
            <svg class="h-5 w-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                    d="M15 7a2 2 0 012 2m4 0a6 6 0 01-7.743 5.743L11 17H9v2H7v2H3v-4.586l6.257-6.257A6 6 0 1121 9z"/>
            </svg>
          </div>
          <div>
            <h3 class="text-lg font-semibold text-gray-900 dark:text-white">
              {{ mode === 'result' ? 'Password Reset Complete' : 'Reset Password' }}
            </h3>
            <p class="text-sm text-gray-500 dark:text-gray-400">{{ userName }}</p>
          </div>
        </div>

        <div class="space-y-4 px-5 py-4">
          <ng-container *ngIf="mode === 'form'; else resultTemplate">
            <p class="text-sm text-gray-600 dark:text-gray-400">
              Choose whether to enter a password now or use a system-generated password.
            </p>

            <div class="grid grid-cols-1 gap-3 sm:grid-cols-2">
              <button type="button"
                      class="rounded border px-4 py-3 text-left transition"
                      [ngClass]="passwordMode === 'generated' ? 'border-primary bg-primary/10 text-primary' : 'border-gray-200 hover:border-primary dark:border-gray-700'"
                      (click)="setPasswordMode('generated')">
                <span class="block font-semibold">Generate Password</span>
                <span class="text-xs text-gray-500 dark:text-gray-400">Create a secure temporary password</span>
              </button>
              <button type="button"
                      class="rounded border px-4 py-3 text-left transition"
                      [ngClass]="passwordMode === 'manual' ? 'border-primary bg-primary/10 text-primary' : 'border-gray-200 hover:border-primary dark:border-gray-700'"
                      (click)="setPasswordMode('manual')">
                <span class="block font-semibold">Enter Password</span>
                <span class="text-xs text-gray-500 dark:text-gray-400">Set a password of your choice</span>
              </button>
            </div>

            <div>
              <label for="resetPasswordValue" class="mb-1 block text-sm font-medium text-gray-700 dark:text-gray-300">
                New Password
              </label>
              <div class="flex gap-2">
                <input id="resetPasswordValue"
                       name="resetPasswordValue"
                       class="form-input flex-1"
                       [type]="showPassword ? 'text' : 'password'"
                       [(ngModel)]="password"
                       [readonly]="passwordMode === 'generated'"
                       (ngModelChange)="validatePassword()"
                       autocomplete="new-password" />
                <button type="button" class="btn btn-outline-secondary" (click)="showPassword = !showPassword">
                  {{ showPassword ? 'Hide' : 'Show' }}
                </button>
              </div>
              <p class="mt-1 text-xs"
                 [ngClass]="passwordError ? 'text-red-500' : 'text-gray-500 dark:text-gray-400'">
                {{ passwordError || 'Use at least 8 characters with uppercase, lowercase, number, and special character.' }}
              </p>
            </div>

            <div class="flex flex-wrap items-center gap-2">
              <button type="button"
                      class="btn btn-outline-warning"
                      (click)="generatePassword()">
                Generate New
              </button>
              <button type="button"
                      class="btn btn-outline-secondary"
                      (click)="copyPassword()"
                      [disabled]="!password">
                {{ copied ? 'Copied' : 'Copy' }}
              </button>
            </div>
          </ng-container>

          <ng-template #resultTemplate>
            <p class="text-sm text-gray-600 dark:text-gray-400">
              {{ message || 'Password reset successfully.' }}
            </p>
            <div class="rounded border border-amber-200 bg-amber-50 p-3 dark:border-amber-900/40 dark:bg-amber-900/20">
              <label class="mb-1 block text-xs font-semibold uppercase text-amber-700 dark:text-amber-300">
                New Password
              </label>
              <div class="flex gap-2">
                <input class="form-input flex-1 font-mono" [value]="password" readonly />
                <button type="button" class="btn btn-outline-secondary" (click)="copyPassword()">
                  {{ copied ? 'Copied' : 'Copy' }}
                </button>
              </div>
            </div>
          </ng-template>
        </div>

        <div class="flex items-center justify-end gap-3 px-5 pb-5">
          <button type="button"
                  *ngIf="mode === 'form'"
                  class="btn btn-outline-secondary"
                  (click)="onCancel()">
            Cancel
          </button>
          <button type="button"
                  *ngIf="mode === 'form'"
                  class="btn btn-warning"
                  [disabled]="!!passwordError"
                  (click)="onConfirm()">
            Reset Password
          </button>
          <button type="button"
                  *ngIf="mode === 'result'"
                  class="btn btn-primary"
                  (click)="onCancel()">
            Done
          </button>
        </div>
      </div>
    </div>
  `
})
export class PasswordResetModalComponent implements OnInit {
  @Input() visible = false;
  @Input() mode: PasswordResetModalMode = 'form';
  @Input() userName = '';
  @Input() password = '';
  @Input() message = '';

  @Output() confirmed = new EventEmitter<string>();
  @Output() cancelled = new EventEmitter<void>();

  passwordMode: 'generated' | 'manual' = 'generated';
  showPassword = true;
  copied = false;
  passwordError = '';

  ngOnInit(): void {
    if (this.mode === 'form' && !this.password) {
      this.generatePassword();
    }

    this.validatePassword();
  }

  setPasswordMode(mode: 'generated' | 'manual'): void {
    this.passwordMode = mode;
    this.copied = false;

    if (mode === 'generated') {
      this.generatePassword();
    } else {
      this.password = '';
      this.showPassword = false;
      this.validatePassword();
    }
  }

  generatePassword(): void {
    const lowercase = 'abcdefghijklmnopqrstuvwxyz';
    const uppercase = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ';
    const numbers = '0123456789';
    const symbols = '@$!%*?&';
    const allChars = lowercase + uppercase + numbers + symbols;
    const chars = [
      this.pick(lowercase),
      this.pick(uppercase),
      this.pick(numbers),
      this.pick(symbols)
    ];

    while (chars.length < 12) {
      chars.push(this.pick(allChars));
    }

    this.password = this.shuffle(chars).join('');
    this.passwordMode = 'generated';
    this.showPassword = true;
    this.copied = false;
    this.validatePassword();
  }

  validatePassword(): void {
    this.copied = false;
    const value = this.password?.trim() || '';

    if (!value) {
      this.passwordError = 'Password is required.';
      return;
    }

    if (!/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z\d]).{8,}$/.test(value)) {
      this.passwordError = 'Password must include uppercase, lowercase, number, and special character.';
      return;
    }

    this.passwordError = '';
  }

  async copyPassword(): Promise<void> {
    if (!this.password) return;

    try {
      await navigator.clipboard.writeText(this.password);
      this.copied = true;
    } catch {
      this.copied = false;
    }
  }

  onConfirm(): void {
    this.validatePassword();
    if (this.passwordError) return;

    this.confirmed.emit(this.password.trim());
  }

  onCancel(): void {
    this.cancelled.emit();
  }

  onBackdropClick(event: MouseEvent): void {
    if (event.target === event.currentTarget) {
      this.cancelled.emit();
    }
  }

  private pick(chars: string): string {
    return chars.charAt(Math.floor(Math.random() * chars.length));
  }

  private shuffle(chars: string[]): string[] {
    return chars
      .map(value => ({ value, sort: Math.random() }))
      .sort((a, b) => a.sort - b.sort)
      .map(item => item.value);
  }
}
