import { Component, OnInit } from '@angular/core';
import { toggleAnimation } from 'src/app/shared/animations';
import { AppService } from '../service/app.service';
import { AuthService } from '../service/auth.service';
import { UserService, UserDto, UpdateUserRequest } from '../service/user/user.service';

@Component({
    templateUrl: './profile.html',
    animations: [toggleAnimation],
})
export class ProfileComponent implements OnInit {
    currentUser: any = null;
    userDetails: UserDto | null = null;
    loading = true;
    editing = false;
    saving = false;
    successMessage = '';
    errorMessage = '';

    editForm = {
        firstName: '',
        lastName: '',
    };

    constructor(
        private appSetting: AppService,
        private authService: AuthService,
        private userService: UserService
    ) {}

    ngOnInit() {
        this.currentUser = this.authService.currentUserValue;
        if (this.currentUser?.id) {
            this.loadUserDetails();
        }
    }

    loadUserDetails() {
        this.loading = true;
        this.userService.getUserById(this.currentUser.id).subscribe({
            next: (user) => {
                this.userDetails = user;
                this.editForm.firstName = user.firstName;
                this.editForm.lastName = user.lastName;
                this.loading = false;
            },
            error: (err) => {
                console.error('Error loading user details:', err);
                // Fallback to auth data
                this.userDetails = null;
                this.editForm.firstName = this.currentUser.firstName;
                this.editForm.lastName = this.currentUser.lastName;
                this.loading = false;
            }
        });
    }

    startEditing() {
        this.editing = true;
        this.successMessage = '';
        this.errorMessage = '';
    }

    cancelEditing() {
        this.editing = false;
        this.editForm.firstName = this.userDetails?.firstName || this.currentUser.firstName;
        this.editForm.lastName = this.userDetails?.lastName || this.currentUser.lastName;
        this.errorMessage = '';
    }

    saveProfile() {
        if (!this.editForm.firstName?.trim() || !this.editForm.lastName?.trim()) {
            this.errorMessage = 'First name and last name are required.';
            return;
        }

        this.saving = true;
        this.errorMessage = '';

        const request: UpdateUserRequest = {
            firstName: this.editForm.firstName.trim(),
            lastName: this.editForm.lastName.trim(),
            role: this.userDetails?.role || this.currentUser.role,
            organizationId: this.userDetails?.organizationId || this.currentUser.organizationId,
            isActive: this.userDetails?.isActive ?? true,
        };

        this.userService.updateUser(this.currentUser.id, request).subscribe({
            next: (updatedUser) => {
                this.userDetails = updatedUser;
                this.editing = false;
                this.saving = false;
                this.successMessage = 'Profile updated successfully.';

                // Update the stored auth user data
                const stored = this.authService.currentUserValue;
                if (stored) {
                    stored.firstName = updatedUser.firstName;
                    stored.lastName = updatedUser.lastName;
                    localStorage.setItem('currentUser', JSON.stringify(stored));
                }

                setTimeout(() => this.successMessage = '', 3000);
            },
            error: (err) => {
                console.error('Error updating profile:', err);
                this.errorMessage = err?.message || 'Failed to update profile. Please try again.';
                this.saving = false;
            }
        });
    }

    getRoleDisplayName(role: string): string {
        const roleNames: { [key: string]: string } = {
            SuperAdmin: 'Super Administrator',
            OrganizationAdmin: 'Admin User',
            SocialWorker: 'KZNSB Staff Member',
            ServiceCoordinator: 'Service Coordinator',
            CaseManager: 'Case Manager',
            Assessor: 'Assessor',
            Supervisor: 'Supervisor',
            Viewer: 'Viewer'
        };
        return roleNames[role] || role;
    }

    getInitials(): string {
        const first = this.userDetails?.firstName || this.currentUser?.firstName || '';
        const last = this.userDetails?.lastName || this.currentUser?.lastName || '';
        return (first.charAt(0) + last.charAt(0)).toUpperCase();
    }

    formatDate(dateStr: string | undefined): string {
        if (!dateStr) return 'N/A';
        const date = new Date(dateStr);
        return date.toLocaleDateString('en-ZA', { year: 'numeric', month: 'long', day: 'numeric' });
    }

    formatDateTime(dateStr: string | undefined): string {
        if (!dateStr) return 'Never';
        const date = new Date(dateStr);
        return date.toLocaleDateString('en-ZA', {
            year: 'numeric', month: 'short', day: 'numeric',
            hour: '2-digit', minute: '2-digit'
        });
    }
}
