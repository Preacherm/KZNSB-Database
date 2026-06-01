import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { FormBuilder, FormGroup } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';
import { 
  UserService, 
  UserDto, 
  UserSearchRequest,
  UserRole,
  PagedResult
} from '../../../service/user/user.service';
import { 
  OrganizationService, 
  OrganizationDto 
} from '../../../service/organization/organization.service';
import { AuthService } from '../../../service/auth.service';
import { PasswordResetModalService } from '../../../shared/password-reset-modal/password-reset-modal.service';

@Component({
  selector: 'app-users-list',
  templateUrl: './users-list.component.html',
  styleUrls: ['./users-list.component.scss']
})
export class UsersListComponent implements OnInit, OnDestroy {
  users: UserDto[] = [];
  loading = false;
  error = '';
  
  searchForm: FormGroup;
  
  // Pagination
  currentPage = 1;
  pageSize = 20;
  totalItems = 0;
  totalPages = 0;
  
  // Filter data
  userRoles = this.userService.getUserRoleOptions();
  organizations: OrganizationDto[] = [];
  selectedOrganizationId?: string;
  
  // View mode
  viewMode: 'grid' | 'table' = 'table';
  
  private destroy$ = new Subject<void>();
  
  constructor(
    private router: Router,
    private route: ActivatedRoute,
    private formBuilder: FormBuilder,
    private userService: UserService,
    private organizationService: OrganizationService,
    private authService: AuthService,
    private passwordResetModal: PasswordResetModalService
  ) {
    this.searchForm = this.createSearchForm();
  }

  ngOnInit() {
    // Check query parameters for organization filter
    this.route.queryParams.pipe(takeUntil(this.destroy$)).subscribe(params => {
      if (params['organizationId']) {
        this.selectedOrganizationId = params['organizationId'];
        this.searchForm.patchValue({ organizationId: this.selectedOrganizationId });
      }
    });

    this.loadOrganizations();
    this.loadUsers();
    this.setupSearchFormSubscription();
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private createSearchForm(): FormGroup {
    return this.formBuilder.group({
      searchTerm: [''],
      organizationId: [''],
      role: [''],
      isActive: ['']
    });
  }

  private setupSearchFormSubscription() {
    this.searchForm.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.currentPage = 1; // Reset to first page when search changes
        this.loadUsers();
      });
  }

  private loadOrganizations() {
    this.organizationService.getAllOrganizations()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (organizations) => {
          this.organizations = organizations;
        },
        error: (error) => {
          console.error('Failed to load organizations:', error);
        }
      });
  }

  loadUsers() {
    this.loading = true;
    this.error = '';

    const searchRequest: UserSearchRequest = {
      ...this.searchForm.value,
      page: this.currentPage,
      pageSize: this.pageSize
    };

    // Remove empty values
    Object.keys(searchRequest).forEach(key => {
      if (searchRequest[key as keyof UserSearchRequest] === '') {
        delete searchRequest[key as keyof UserSearchRequest];
      }
    });

    this.userService.searchUsers(searchRequest)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result: PagedResult<UserDto>) => {
          this.users = result.items;
          this.totalItems = result.totalCount;
          this.totalPages = result.totalPages;
          this.currentPage = result.page;
          this.loading = false;
        },
        error: (error) => {
          this.error = error.message || 'Failed to load users';
          this.loading = false;
        }
      });
  }

  onCreateUser() {
    if (this.selectedOrganizationId) {
      this.router.navigate(['/users/create'], { 
        queryParams: { organizationId: this.selectedOrganizationId } 
      });
    } else {
      this.router.navigate(['/users/create']);
    }
  }

  onViewUser(user: UserDto) {
    this.router.navigate(['/users', user.id]);
  }

  onEditUser(user: UserDto, event?: Event) {
    if (event) {
      event.stopPropagation();
    }
    this.router.navigate(['/users', user.id, 'edit']);
  }

  onDeactivateUser(user: UserDto, event: Event) {
    event.stopPropagation();
    
    if (!confirm(`Are you sure you want to deactivate "${user.firstName} ${user.lastName}"?`)) {
      return;
    }

    this.userService.deactivateUser(user.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.showSuccessMessage('User deactivated successfully!');
          this.loadUsers();
        },
        error: (error) => {
          this.error = error.message || 'Failed to deactivate user';
        }
      });
  }

  onActivateUser(user: UserDto, event: Event) {
    event.stopPropagation();
    
    if (!confirm(`Are you sure you want to activate "${user.firstName} ${user.lastName}"?`)) {
      return;
    }

    this.userService.activateUser(user.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.showSuccessMessage('User activated successfully!');
          this.loadUsers();
        },
        error: (error) => {
          this.error = error.message || 'Failed to activate user';
        }
      });
  }

  async onResetPassword(user: UserDto, event: Event) {
    event.stopPropagation();

    const userName = `${user.firstName} ${user.lastName}`;
    const password = await this.passwordResetModal.open({ userName });
    if (!password) {
      return;
    }

    this.userService.resetPassword(user.id, password)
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

  clearFilters() {
    this.searchForm.reset();
    this.currentPage = 1;
    this.loadUsers();
  }

  // Pagination methods
  onPageChange(page: number) {
    if (page >= 1 && page <= this.totalPages && page !== this.currentPage) {
      this.currentPage = page;
      this.loadUsers();
    }
  }

  getPaginationPages(): number[] {
    const pages: number[] = [];
    const maxPages = 5; // Show max 5 page numbers
    
    let startPage = Math.max(1, this.currentPage - Math.floor(maxPages / 2));
    let endPage = Math.min(this.totalPages, startPage + maxPages - 1);
    
    if (endPage - startPage + 1 < maxPages) {
      startPage = Math.max(1, endPage - maxPages + 1);
    }
    
    for (let i = startPage; i <= endPage; i++) {
      pages.push(i);
    }
    
    return pages;
  }

  // Helper methods
  getUserRoleLabel(role: string): string {
    const roleEnum = role as UserRole;
    return this.userService.getUserRoleLabel(roleEnum);
  }

  getOrganizationName(organizationId?: string): string {
    if (!organizationId) return 'No Organization';
    const org = this.organizations.find(o => o.id === organizationId);
    return org?.name || 'Unknown Organization';
  }

  formatDate(date: string): string {
    return new Date(date).toLocaleDateString('en-ZA', {
      year: 'numeric',
      month: 'short',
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

  private showSuccessMessage(message: string) {
    console.log('Success:', message);
    // You can implement toast notifications here
  }

  // Permission checks
  canCreateUser(): boolean {
    return this.authService.hasAnyRole(['SuperAdmin', 'OrganizationAdmin']);
  }

  canEditUser(user: UserDto): boolean {
    const currentUser = this.authService.getCurrentUser();
    if (!currentUser) return false;

    // SuperAdmin can edit anyone
    if (currentUser.role === 'SuperAdmin') return true;

    // OrganizationAdmin can edit users in their organization
    if (currentUser.role === 'OrganizationAdmin') {
      return currentUser.organizationId === user.organizationId;
    }

    // Users can edit themselves
    return currentUser.id === user.id;
  }

  canDeactivateUser(user: UserDto): boolean {
    const currentUser = this.authService.getCurrentUser();
    if (!currentUser) return false;

    // Can't deactivate yourself
    if (currentUser.id === user.id) return false;

    // SuperAdmin can deactivate anyone
    if (currentUser.role === 'SuperAdmin') return true;

    // OrganizationAdmin can deactivate users in their organization (except other admins)
    if (currentUser.role === 'OrganizationAdmin') {
      return currentUser.organizationId === user.organizationId && 
             user.role !== 'SuperAdmin' && 
             user.role !== 'OrganizationAdmin';
    }

    return false;
  }

  canResetPassword(user: UserDto): boolean {
    return this.canEditUser(user);
  }

  toggleViewMode() {
    this.viewMode = this.viewMode === 'grid' ? 'table' : 'grid';
  }

  getUserInitials(user: UserDto): string {
    return `${user.firstName.charAt(0)}${user.lastName.charAt(0)}`.toUpperCase();
  }

  getUserStatusColor(user: UserDto): string {
    if (!user.isActive) return 'bg-red-500';
    if (!user.emailConfirmed) return 'bg-yellow-500';
    return 'bg-green-500';
  }

  getUserStatusText(user: UserDto): string {
    if (!user.isActive) return 'Inactive';
    if (!user.emailConfirmed) return 'Pending';
    return 'Active';
  }

  getDisplayRange(): string {
    const start = (this.currentPage - 1) * this.pageSize + 1;
    const end = Math.min(this.currentPage * this.pageSize, this.totalItems);
    return `${start}-${end}`;
  }
}
