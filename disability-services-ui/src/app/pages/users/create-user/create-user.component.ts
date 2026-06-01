import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, Validators, AbstractControl } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { Subject, takeUntil, debounceTime, distinctUntilChanged } from 'rxjs';
import { 
  UserService, 
  CreateUserRequest,
  UserRole 
} from '../../../service/user/user.service';
import { 
  OrganizationService, 
  OrganizationDto 
} from '../../../service/organization/organization.service';
import { AuthService } from '../../../service/auth.service';
import { HasUnsavedChanges } from '../../../core/guards/unsaved-changes.guard';

interface PasswordStrength {
  score: number;
  feedback: string;
  color: string;
}

@Component({
  selector: 'app-create-user',
  templateUrl: './create-user.component.html',
  styleUrls: ['./create-user.component.scss']
})
export class CreateUserComponent implements OnInit, OnDestroy, HasUnsavedChanges {
  userForm: FormGroup;
  loading = false;
  error = '';
  private formSubmitted = false;
  success = '';
  generatedPassword = '';
  showPassword = false;
  passwordStrength: PasswordStrength = { score: 0, feedback: '', color: 'text-gray-500' };
  
  private destroy$ = new Subject<void>();
  
  // Form options
  userRoles = this.userService.getUserRoleOptions();
  organizations: OrganizationDto[] = [];
  filteredOrganizations: OrganizationDto[] = [];
  loadingOrganizations = false;
  
  // Current user context
  currentUser: any;
  
  constructor(
    private formBuilder: FormBuilder,
    private router: Router,
    private route: ActivatedRoute,
    private userService: UserService,
    private organizationService: OrganizationService,
    private authService: AuthService
  ) {
    this.userForm = this.createForm();
    this.currentUser = this.authService.getCurrentUser();
  }

  ngOnInit(): void {
    // Verify permissions
    if (!this.canCreateUser()) {
      this.error = 'You do not have permission to create users.';
      setTimeout(() => {
        this.router.navigate(['/users']);
      }, 2000);
      return;
    }

    this.loadOrganizations();
    this.setupFormSubscriptions();
    this.handleQueryParams();
    this.generatePassword();
    this.focusFirstInput();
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
        Validators.pattern(/^[a-zA-Z\s\-'\.]+$/)
      ]],
      lastName: ['', [
        Validators.required,
        Validators.maxLength(50),
        Validators.pattern(/^[a-zA-Z\s\-'\.]+$/)
      ]],
      idNumber: ['', [
        Validators.minLength(13),
        Validators.maxLength(13),
        Validators.pattern(/^\d{13}$/)
      ]],
      dateOfBirth: [''],
      gender: [''],
      email: ['', [
        Validators.required,
        Validators.email,
        Validators.maxLength(100)
      ]],
      password: ['', [
        Validators.required,
        Validators.minLength(8),
        this.passwordStrengthValidator.bind(this)
      ]],
      role: ['', Validators.required],
      organizationId: ['']
    });
  }

  private setupFormSubscriptions(): void {
    const currentUser = this.authService.getCurrentUser();
    this.userRoles = this.userService.getAvailableRolesForUser(currentUser?.role as UserRole);

    // ID number change subscription - auto-populate DOB and Gender
    this.userForm.get('idNumber')?.valueChanges
      .pipe(
        takeUntil(this.destroy$),
        debounceTime(300),
        distinctUntilChanged()
      )
      .subscribe(idNumber => {
        if (idNumber) {
          const cleaned = idNumber.replace(/\s/g, '');
          if (cleaned !== idNumber) {
            this.userForm.get('idNumber')?.setValue(cleaned, { emitEvent: false });
            idNumber = cleaned;
          }
        }
        this.parseIdNumber(idNumber);
      });

    // Role change subscription
    this.userForm.get('role')?.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(role => {
        this.updateOrganizationRequirement(role);
        this.updateAvailableOrganizations(role);
      });

    // Password strength monitoring
    this.userForm.get('password')?.valueChanges
      .pipe(
        takeUntil(this.destroy$),
        debounceTime(300),
        distinctUntilChanged()
      )
      .subscribe(password => {
        this.updatePasswordStrength(password);
      });

    // Clear errors on form changes
    this.userForm.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.clearMessages();
      });
  }

  private loadOrganizations(): void {
    this.loadingOrganizations = true;
    
    this.organizationService.getAllOrganizations()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (organizations) => {
          this.organizations = organizations.filter(org => org.isActive);
          this.updateAvailableOrganizations(this.userForm.get('role')?.value);
          this.loadingOrganizations = false;
        },
        error: (error) => {
          console.error('Failed to load organizations:', error);
          this.error = 'Failed to load organizations';
          this.loadingOrganizations = false;
        }
      });
  }

  private handleQueryParams(): void {
    this.route.queryParams.pipe(takeUntil(this.destroy$)).subscribe(params => {
      if (params['organizationId']) {
        this.userForm.patchValue({ organizationId: params['organizationId'] });
      }
    });
  }

  private updateOrganizationRequirement(selectedRole: string): void {
    const organizationControl = this.userForm.get('organizationId');
    
    if (!organizationControl) return;

    if (selectedRole === 'SuperAdmin') {
      organizationControl.clearValidators();
      organizationControl.setValue('');
    } else {
      organizationControl.setValidators([Validators.required]);
    }
    
    organizationControl.updateValueAndValidity();
  }

  private updateAvailableOrganizations(selectedRole: string): void {
    if (selectedRole === 'SuperAdmin') {
      this.filteredOrganizations = [];
      return;
    }
    
    if (this.currentUser?.role === 'SuperAdmin') {
      this.filteredOrganizations = this.organizations;
    } else if (this.currentUser?.role === 'OrganizationAdmin' && this.currentUser.organizationId) {
      this.filteredOrganizations = this.organizations.filter(org => 
        org.id === this.currentUser.organizationId
      );
      // Auto-select if only one option
      if (this.filteredOrganizations.length === 1) {
        this.userForm.get('organizationId')?.setValue(this.filteredOrganizations[0].id);
      }
    } else {
      this.filteredOrganizations = this.organizations;
    }
  }

  private focusFirstInput(): void {
    setTimeout(() => {
      const firstInput = document.getElementById('firstName');
      firstInput?.focus();
    }, 100);
  }

  // SA ID Number Parsing
  private parseIdNumber(idNumber: string): void {
    if (!idNumber || idNumber.length !== 13 || !/^\d{13}$/.test(idNumber)) {
      return;
    }

    // Extract date of birth: YYMMDD
    const yy = parseInt(idNumber.substring(0, 2), 10);
    const mm = idNumber.substring(2, 4);
    const dd = idNumber.substring(4, 6);

    // Determine century: if yy > current 2-digit year, assume 1900s, else 2000s
    const currentYear = new Date().getFullYear() % 100;
    const century = yy > currentYear ? '19' : '20';
    const fullYear = century + idNumber.substring(0, 2);

    const dateStr = `${fullYear}-${mm}-${dd}`;
    const parsedDate = new Date(dateStr);

    if (!isNaN(parsedDate.getTime())) {
      this.userForm.get('dateOfBirth')?.setValue(dateStr);
    }

    // Extract gender: 7th digit (index 6), 0-4 = Female, 5-9 = Male
    const genderDigit = parseInt(idNumber.charAt(6), 10);
    const gender = genderDigit >= 5 ? 'Male' : 'Female';
    this.userForm.get('gender')?.setValue(gender);
  }

  // Password Management
  generatePassword(): void {
    this.generatedPassword = this.userService.generateSecurePassword();
    this.userForm.get('password')?.setValue(this.generatedPassword);
    this.updatePasswordStrength(this.generatedPassword);
  }

  togglePasswordVisibility(): void {
    this.showPassword = !this.showPassword;
  }

  copyPasswordToClipboard(): void {
    if (this.generatedPassword) {
      navigator.clipboard.writeText(this.generatedPassword).then(() => {
        this.showSuccessMessage('Password copied to clipboard!');
      }).catch(() => {
        console.error('Failed to copy password to clipboard');
      });
    }
  }

  private updatePasswordStrength(password: string): void {
    const strength = this.userService.getPasswordStrength(password);
    this.passwordStrength = {
      score: strength.score,
      feedback: strength.feedback,
      color: this.getPasswordStrengthColor(strength.score)
    };
  }

  private getPasswordStrengthColor(score: number): string {
    if (score < 30) return 'text-red-500';
    if (score < 60) return 'text-yellow-500';
    if (score < 80) return 'text-blue-500';
    return 'text-green-500';
  }

  // Form Submission
  onSubmit(): void {
    if (this.userForm.invalid) {
      this.markFormGroupTouched();
      this.scrollToFirstError();
      return;
    }

    this.loading = true;
    this.error = '';
    this.success = '';

    const formValue = this.userForm.value;
    const createRequest: CreateUserRequest = {
      firstName: formValue.firstName?.trim(),
      lastName: formValue.lastName?.trim(),
      idNumber: formValue.idNumber?.replace(/\s/g, '') || undefined,
      dateOfBirth: formValue.dateOfBirth || undefined,
      gender: formValue.gender || undefined,
      email: formValue.email?.trim().toLowerCase(),
      password: formValue.password?.trim(),
      role: formValue.role,
      organizationId: formValue.organizationId || undefined
    };

    this.userService.createUser(createRequest)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response) => {
          this.success = `User created successfully! ${response.user.firstName} ${response.user.lastName} will receive login credentials via email.`;
          this.showSuccessMessage('User created successfully!');
          this.formSubmitted = true;

          // Navigate after showing success message
          setTimeout(() => {
            this.router.navigate(['/users']);
          }, 2000);
        },
        error: (error) => {
          this.handleError(error);
          this.loading = false;
        }
      });
  }

  onCancel(): void {
    if (this.userForm.dirty) {
      const confirmLeave = confirm('You have unsaved changes. Are you sure you want to leave?');
      if (!confirmLeave) {
        return;
      }
    }
    this.router.navigate(['/users']);
  }

  // Form Validation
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

  // Custom Validators
  private passwordStrengthValidator(control: AbstractControl): { [key: string]: any } | null {
    if (!control.value) return null;
    
    const strength = this.userService.getPasswordStrength(control.value);
    return strength.score < 60 ? { 'weakPassword': { value: control.value } } : null;
  }

  // Error Handling
  private handleError(error: any): void {
    console.error('User creation error:', error);
    
    if (error.status === 409) {
      this.error = 'A user with this email address already exists.';
    } else if (error.status === 403) {
      this.error = 'You do not have permission to create users.';
    } else if (error.status === 400) {
      if (error.errors) {
        const validationErrors = error.errors;
        const errorMessages = Object.keys(validationErrors)
          .map(key => `${key}: ${validationErrors[key].join(', ')}`)
          .join('; ');
        this.error = errorMessages;
      } else {
        this.error = error.message || 'Invalid data provided.';
      }
    } else {
      this.error = error.message || 'Failed to create user. Please try again.';
    }
  }

  // Field Management
  onFieldChange(fieldName: string): void {
    const field = this.userForm.get(fieldName);
    if (field && field.invalid && field.touched) {
      field.markAsUntouched();
    }
    this.clearMessages();
  }

  private clearMessages(): void {
    if (this.error) this.error = '';
    if (this.success) this.success = '';
  }

  private showSuccessMessage(message: string): void {
    console.log('Success:', message);
    // You can implement toast notifications here
  }

  hasUnsavedChanges(): boolean {
    return this.userForm?.dirty && !this.formSubmitted;
  }

  // Template Helper Methods
  get f() {
    return this.userForm.controls;
  }

  canCreateUser(): boolean {
    return this.authService.hasAnyRole(['SuperAdmin', 'OrganizationAdmin']);
  }

  getCharacterCount(fieldName: string): number {
    const value = this.userForm.get(fieldName)?.value;
    return value ? value.length : 0;
  }

  getMaxLength(fieldName: string): number {
    const maxLengths: { [key: string]: number } = {
      firstName: 50,
      lastName: 50,
      email: 100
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
      if (field.errors['email']) {
        return 'Please enter a valid email address';
      }
      if (field.errors['minlength']) {
        return `${this.getFieldDisplayName(fieldName)} must be at least ${field.errors['minlength'].requiredLength} characters`;
      }
      if (field.errors['maxlength']) {
        return `${this.getFieldDisplayName(fieldName)} cannot exceed ${field.errors['maxlength'].requiredLength} characters`;
      }
      if (field.errors['pattern']) {
        if (fieldName === 'password') {
          return 'Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character';
        }
        return `${this.getFieldDisplayName(fieldName)} contains invalid characters`;
      }
      if (field.errors['weakPassword']) {
        return 'Password is too weak. Please choose a stronger password';
      }
    }
    return '';
  }

  private getFieldDisplayName(fieldName: string): string {
    const displayNames: { [key: string]: string } = {
      firstName: 'First name',
      lastName: 'Last name',
      idNumber: 'ID number',
      dateOfBirth: 'Date of birth',
      gender: 'Gender',
      email: 'Email address',
      password: 'Password',
      role: 'User role',
      organizationId: 'Organization'
    };
    return displayNames[fieldName] || fieldName;
  }

  getRoleDescription(roleValue: string): string {
    const role = this.userRoles.find(r => r.value === roleValue);
    return role?.description || '';
  }

  isOrganizationRequired(): boolean {
    const selectedRole = this.userForm.get('role')?.value;
    return selectedRole && selectedRole !== 'SuperAdmin';
  }

  getPasswordStrengthBarWidth(): string {
    return `${this.passwordStrength.score}%`;
  }

  getPasswordStrengthBarColor(): string {
    if (this.passwordStrength.score < 30) return 'bg-red-500';
    if (this.passwordStrength.score < 60) return 'bg-yellow-500';
    if (this.passwordStrength.score < 80) return 'bg-blue-500';
    return 'bg-green-500';
  }

  getPasswordRequirements(): Array<{message: string, met: boolean}> {
    const password = this.userForm.get('password')?.value || '';
    
    return [
      { message: 'At least 8 characters', met: password.length >= 8 },
      { message: 'One uppercase letter', met: /[A-Z]/.test(password) },
      { message: 'One lowercase letter', met: /[a-z]/.test(password) },
      { message: 'One number', met: /\d/.test(password) },
      { message: 'One special character', met: /[@$!%*?&]/.test(password) }
    ];
  }

  // Organization Management
  getOrganizationDisplayName(org: OrganizationDto): string {
    return `${org.name} (${org.type})`;
  }

  isFormValid(): boolean {
    return this.userForm.valid;
  }

  getFormStatusSummary(): string {
    const errors = Object.keys(this.userForm.controls)
      .filter(key => this.userForm.get(key)?.invalid)
      .map(key => this.getFieldDisplayName(key));
    
    if (errors.length === 0) return 'Form is valid';
    return `Please complete: ${errors.join(', ')}`;
  }
}
