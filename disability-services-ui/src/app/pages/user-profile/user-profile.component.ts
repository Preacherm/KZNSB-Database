import { Component, OnInit, OnDestroy } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { 
  UserService, 
  UserDto, 
  UserRole 
} from '../../service/user/user.service';
import { 
  OrganizationService, 
  OrganizationDto 
} from '../../service/organization/organization.service';
import { AuthService } from '../../service/auth.service';
import { PasswordResetModalService } from '../../shared/password-reset-modal/password-reset-modal.service';

@Component({
  selector: 'app-user-profile',
  templateUrl: './user-profile.component.html',
  styleUrls: ['./user-profile.component.scss']
})
export class UserProfileComponent implements OnInit, OnDestroy {
  user: UserDto | null = null;
  organization: OrganizationDto | null = null;
  loading = false;
  error = '';
  userId = '';
  
  private destroy$ = new Subject<void>();
  
  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private userService: UserService,
    private organizationService: OrganizationService,
    private authService: AuthService,
    private passwordResetModal: PasswordResetModalService
  ) {}

  ngOnInit(): void {
    this.userId = this.route.snapshot.paramMap.get('id') || '';
    if (!this.userId) {
      this.error = 'Invalid user ID';
      this.router.navigate(['/users']);
      return;
    }

    this.loadUser();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private loadUser(): void {
    this.loading = true;
    this.error = '';

    this.userService.getUserById(this.userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (user) => {
          this.user = user;
          this.loading = false;

          // Load organization details if user has one
          if (user.organizationId) {
            this.loadOrganization(user.organizationId);
          }

          // Check if current user can view this profile
          if (!this.canViewUser(user)) {
            this.error = 'You do not have permission to view this user profile.';
          }
        },
        error: (error) => {
          this.error = error.message || 'Failed to load user';
          this.loading = false;
        }
      });
  }

  private loadOrganization(organizationId: string): void {
    this.organizationService.getOrganizationById(organizationId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (organization) => {
          this.organization = organization;
        },
        error: (error) => {
          console.error('Failed to load organization:', error);
        }
      });
  }

  onEditUser(): void {
    if (this.user) {
      this.router.navigate(['/users', this.user.id, 'edit']);
    }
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

  private showSuccessMessage(message: string): void {
    console.log('Success:', message);
    // You can implement toast notifications here
  }

  // Permission checks
  canViewUser(user: UserDto): boolean {
    const currentUser = this.authService.getCurrentUser();
    if (!currentUser) return false;

    // SuperAdmin can view anyone
    if (currentUser.role === 'SuperAdmin') return true;

    // OrganizationAdmin can view users in their organization
    if (currentUser.role === 'OrganizationAdmin') {
      return currentUser.organizationId === user.organizationId;
    }

    // Users can view their own profile and colleagues in same organization
    if (currentUser.organizationId === user.organizationId) return true;

    // Users can always view their own profile
    return currentUser.id === user.id;
  }

  canEditUser(): boolean {
    if (!this.user) return false;
    
    const currentUser = this.authService.getCurrentUser();
    if (!currentUser) return false;

    // SuperAdmin can edit anyone
    if (currentUser.role === 'SuperAdmin') return true;

    // OrganizationAdmin can edit users in their organization
    if (currentUser.role === 'OrganizationAdmin') {
      return currentUser.organizationId === this.user.organizationId;
    }

    // Users can edit themselves
    return currentUser.id === this.user.id;
  }

  canToggleActivation(): boolean {
    if (!this.user) return false;
    
    const currentUser = this.authService.getCurrentUser();
    if (!currentUser) return false;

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
    return this.canEditUser();
  }

  // Helper methods
  getUserRoleLabel(role: string): string {
    const roleEnum = role as UserRole;
    return this.userService.getUserRoleLabel(roleEnum);
  }

  // Add this method that was referenced in the template
  getUserRoleDescription(role: string): string {
    const roleEnum = role as UserRole;
    return this.userService.getUserRoleDescription(roleEnum);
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

  getUserInitials(): string {
    if (!this.user) return '';
    return `${this.user.firstName.charAt(0)}${this.user.lastName.charAt(0)}`.toUpperCase();
  }

  getUserStatusColor(): string {
    if (!this.user) return 'bg-gray-500';
    if (!this.user.isActive) return 'bg-red-500';
    if (!this.user.emailConfirmed) return 'bg-yellow-500';
    return 'bg-green-500';
  }

  getUserStatusText(): string {
    if (!this.user) return 'Unknown';
    if (!this.user.isActive) return 'Inactive';
    if (!this.user.emailConfirmed) return 'Pending';
    return 'Active';
  }
}
