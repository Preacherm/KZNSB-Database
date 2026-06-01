import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { 
  UserService, 
  UserDto,
  UpdateUserRequest,
  UserRole 
} from '../../../service/user/user.service';
import { 
  OrganizationService, 
  OrganizationDto 
} from '../../../service/organization/organization.service';
import { AuthService } from '../../../service/auth.service';
import { HasUnsavedChanges } from '../../../core/guards/unsaved-changes.guard';
import { PasswordResetModalService } from '../../../shared/password-reset-modal/password-reset-modal.service';

@Component({
  selector: 'app-edit-user',
  templateUrl: './edit-user.component.html',
  styleUrls: ['./edit-user.component.scss']
})
export class EditUserComponent implements OnInit, OnDestroy, HasUnsavedChanges {
  user: UserDto | null = null;
  userForm: FormGroup;
  loading = false;
  error = '';
  private formSubmitted = false;
  userId = '';
  
  private destroy$ = new Subject<void>();
  
  // Form options
  userRoles = this.userService.getUserRoleOptions();
  organizations: OrganizationDto[] = [];
  filteredOrganizations: OrganizationDto[] = [];
  
  constructor(
    private formBuilder: FormBuilder,
    private router: Router,
    private route: ActivatedRoute,
    private userService: UserService,
    private organizationService: OrganizationService,
    private authService: AuthService,
    private passwordResetModal: PasswordResetModalService
  ) {
    this.userForm = this.createForm();
  }

  ngOnInit(): void {
    this.userId = this.route.snapshot.paramMap.get('id') || '';
    if (!this.userId) {
      this.error = 'Invalid user ID';
      this.router.navigate(['/users']);
      return;
    }

    this.loadOrganizations();
    this.loadUser();
    this.setupFormSubscriptions();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private createForm(): FormGroup {
    return this.formBuilder.group({
      firstName: ['', [
        Validators.required, 
        Validators.maxLength(50),
        Validators.pattern(/^[a-zA-Z\s\-']+$/)
      ]],
      lastName: ['', [
        Validators.required, 
        Validators.maxLength(50),
        Validators.pattern(/^[a-zA-Z\s\-']+$/)
      ]],
      role: ['', Validators.required],
      organizationId: [''],
      isActive: [true]
    });
  }

  private setupFormSubscriptions(): void {
    const currentUser = this.authService.getCurrentUser();
    this.userRoles = this.userService.getAvailableRolesForUser(currentUser?.role as UserRole);

    // Monitor role changes to update available organizations
    this.userForm.get('role')?.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(role => {
        this.updateAvailableOrganizations(role);
      });
  }

  private loadUser(): void {
    this.loading = true;
    this.error = '';

    this.userService.getUserById(this.userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (user) => {
          this.user = user;
          this.populateForm(user);
          this.loading = false;

          // Check if current user can edit this user
          if (!this.canEditUser(user)) {
            this.error = 'You do not have permission to edit this user.';
            setTimeout(() => {
              this.router.navigate(['/users']);
            }, 2000);
          }
        },
        error: (error) => {
          this.error = error.message || 'Failed to load user';
          this.loading = false;
        }
      });
  }

  private loadOrganizations(): void {
    this.organizationService.getAllOrganizations()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (organizations) => {
          this.organizations = organizations.filter(org => org.isActive);
          this.updateAvailableOrganizations(this.userForm.get('role')?.value);
        },
        error: (error) => {
          console.error('Failed to load organizations:', error);
        }
      });
  }

  private populateForm(user: UserDto): void {
    this.userForm.patchValue({
      firstName: user.firstName,
      lastName: user.lastName,
      role: user.role,
      organizationId: user.organizationId,
      isActive: user.isActive
    });

    this.updateAvailableOrganizations(user.role);
  }

  private updateAvailableOrganizations(selectedRole: string): void {
    const currentUser = this.authService.getCurrentUser();
    
    if (selectedRole === 'SuperAdmin') {
      // SuperAdmin doesn't need an organization
      this.filteredOrganizations = [];
      this.userForm.get('organizationId')?.setValue('');
      this.userForm.get('organizationId')?.clearValidators();
    } else {
      // All other roles need an organization
      this.userForm.get('organizationId')?.setValidators([Validators.required]);
      
      if (currentUser?.role === 'SuperAdmin') {
        // SuperAdmin can assign to any organization
        this.filteredOrganizations = this.organizations;
      } else if (currentUser?.role === 'OrganizationAdmin' && currentUser.organizationId) {
        // OrganizationAdmin can only assign to their organization
        this.filteredOrganizations = this.organizations.filter(org => 
          org.id === currentUser.organizationId
        );
      } else {
        this.filteredOrganizations = this.organizations;
      }
    }
    
    this.userForm.get('organizationId')?.updateValueAndValidity();
  }

  onSubmit(): void {
    if (this.userForm.invalid || !this.user) {
      this.markFormGroupTouched();
      this.scrollToFirstError();
      return;
    }

    this.loading = true;
    this.error = '';

    const formValue = this.userForm.value;
    const updateRequest: UpdateUserRequest = {
      firstName: formValue.firstName?.trim(),
      lastName: formValue.lastName?.trim(),
      role: formValue.role,
      organizationId: formValue.organizationId || undefined,
      isActive: formValue.isActive
    };

    this.userService.updateUser(this.userId, updateRequest)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (updatedUser) => {
          this.user = updatedUser;
          this.showSuccessMessage('User updated successfully!');
          this.formSubmitted = true;
          this.router.navigate(['/users', this.userId]);
        },
        error: (error) => {
          this.handleError(error);
          this.loading = false;
        }
      });
  }

  hasUnsavedChanges(): boolean {
    return this.userForm?.dirty && !this.formSubmitted;
  }

  onCancel(): void {
    if (this.userForm.dirty) {
      const confirmLeave = confirm('You have unsaved changes. Are you sure you want to leave?');
      if (!confirmLeave) {
        return;
      }
    }
    this.router.navigate(['/users', this.userId]);
  }

  async onResetPassword(): Promise<void> {
    if (!this.user) return;

    const userName = `${this.user.firstName} ${this.user.lastName}`;
    const password = await this.passwordResetModal.open({ userName });
    if (!password) {
      return;
    }

    this.userService.resetPassword(this.userId, password)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: async (result) => {
          await this.passwordResetModal.showResult({
            userName,
            password: result.temporaryPassword || password,
            message: result.message
          });
        },
        error: (error) => {
          this.error = error.message || 'Failed to reset password';
        }
      });
  }

  onToggleActivation(): void {
    if (!this.user) return;

    const action = this.user.isActive ? 'deactivate' : 'activate';
    if (!confirm(`Are you sure you want to ${action} "${this.user.firstName} ${this.user.lastName}"?`)) {
      return;
    }

    const operation = this.user.isActive 
      ? this.userService.deactivateUser(this.userId)
      : this.userService.activateUser(this.userId);

    operation.pipe(takeUntil(this.destroy$)).subscribe({
      next: () => {
        this.showSuccessMessage(`User ${action}d successfully!`);
        this.loadUser(); // Reload to get updated status
      },
      error: (error) => {
        this.error = error.message || `Failed to ${action} user`;
      }
    });
  }

  onFieldChange(fieldName: string): void {
    const field = this.userForm.get(fieldName);
    if (field && field.invalid && field.touched) {
      field.markAsUntouched();
    }
    
    if (this.error) {
      this.error = '';
    }
  }

  private markFormGroupTouched(): void {
    Object.keys(this.userForm.controls).forEach(key => {
      const control = this.userForm.get(key);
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
    console.error('User update error:', error);
    
    if (error.status === 403) {
      this.error = 'You do not have permission to update this user.';
    } else if (error.status === 404) {
      this.error = 'User not found.';
    } else if (error.status === 400) {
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
      this.error = error.message || 'Failed to update user. Please try again.';
    }
  }

  private showSuccessMessage(message: string): void {
    console.log('Success:', message);
  }

  // Form field getters for template
  get f() {
    return this.userForm.controls;
  }

  // Permission checks
  canEditUser(user: UserDto): boolean {
    const currentUser = this.authService.getCurrentUser();
    if (!currentUser) return false;

    // SuperAdmin can edit anyone
    if (currentUser.role === 'SuperAdmin') return true;

    // OrganizationAdmin can edit users in their organization
    if (currentUser.role === 'OrganizationAdmin') {
      return currentUser.organizationId === user.organizationId;
    }

    // Users can edit themselves (limited fields)
    return currentUser.id === user.id;
  }

  canChangeRole(): boolean {
    const currentUser = this.authService.getCurrentUser();
    if (!currentUser || !this.user) return false;

    // Users cannot change their own role
    if (currentUser.id === this.user.id) return false;

    // SuperAdmin can change anyone's role
    if (currentUser.role === 'SuperAdmin') return true;

    // OrganizationAdmin can change roles for users in their organization (except other admins)
    if (currentUser.role === 'OrganizationAdmin') {
      return currentUser.organizationId === this.user.organizationId && 
             this.user.role !== 'SuperAdmin' && 
             this.user.role !== 'OrganizationAdmin';
    }

    return false;
  }

  canToggleActivation(): boolean {
    const currentUser = this.authService.getCurrentUser();
    if (!currentUser || !this.user) return false;

    // Can't deactivate yourself
    if (currentUser.id === this.user.id) return false;

    // SuperAdmin can toggle anyone
    if (currentUser.role === 'SuperAdmin') return true;

    // OrganizationAdmin can toggle users in their organization (except other admins)
    if (currentUser.role === 'OrganizationAdmin') {
      return currentUser.organizationId === this.user.organizationId && 
             this.user.role !== 'SuperAdmin' && 
             this.user.role !== 'OrganizationAdmin';
    }

    return false;
  }

  canResetPassword(): boolean {
    return this.canEditUser(this.user!);
  }

  // Helper methods
  getCharacterCount(fieldName: string): number {
    const value = this.userForm.get(fieldName)?.value;
    return value ? value.length : 0;
  }

  getMaxLength(fieldName: string): number {
    const maxLengths: { [key: string]: number } = {
      firstName: 50,
      lastName: 50
    };
    
    return maxLengths[fieldName] || 100;
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.userForm.get(fieldName);
    return !!(field && field.invalid && field.touched);
  }

  getFieldError(fieldName: string): string {
    const field = this.userForm.get(fieldName);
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
      firstName: 'First name',
      lastName: 'Last name',
      role: 'User role',
      organizationId: 'Organization'
    };
    
    return displayNames[fieldName] || fieldName;
  }

  getUserRoleLabel(role: string): string {
    const roleEnum = role as UserRole;
    return this.userService.getUserRoleLabel(roleEnum);
  }

  getRoleDescription(roleValue: string): string {
    const role = this.userRoles.find(r => r.value === roleValue);
    return role?.description || '';
  }

  isOrganizationRequired(): boolean {
    const selectedRole = this.userForm.get('role')?.value;
    return selectedRole && selectedRole !== 'UserRole.SuperAdmin';
  }

  getOrganizationName(organizationId?: string): string {
    if (!organizationId) return 'No Organization';
    const org = this.organizations.find(o => o.id === organizationId);
    return org?.name || 'Unknown Organization';
  }

  formatDate(date: string): string {
    return new Date(date).toLocaleDateString('en-ZA', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }

  formatDateTime(date?: string): string {
    if (!date) return 'Never';
    return new Date(date).toLocaleDateString('en-ZA', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }
}
