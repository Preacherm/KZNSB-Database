import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { TranslateService } from '@ngx-translate/core';
import { toggleAnimation } from 'src/app/shared/animations';
import { AppService } from 'src/app/service/app.service';
import { AuthService, LoginRequest } from 'src/app/service/auth.service';

@Component({
    templateUrl: './cover-login.html',
    animations: [toggleAnimation],
})
export class CoverLoginComponent implements OnInit {
    store: any;
    currYear: number = new Date().getFullYear();
    loginForm: FormGroup;
    loading = false;
    submitted = false;
    error = '';
    showPassword = false;
    returnUrl: string = '/';

    constructor(
        public router: Router,
        public storeData: Store<any>,
        private route: ActivatedRoute,
        private appSetting: AppService,
        private formBuilder: FormBuilder,
        private authService: AuthService,
        public translate: TranslateService,
    ) {
        this.initStore();
        
        // Initialize the form
        this.loginForm = this.formBuilder.group({
            email: ['', [Validators.required, Validators.email]],
            password: ['', Validators.required],
            rememberMe: [false]
        });

        // Redirect if already logged in
        if (this.authService.isAuthenticated()) {
            this.router.navigate(['/']);
        }
    }

    ngOnInit() {
        // Get return URL from route parameters or local storage
        this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || 
                        localStorage.getItem('returnUrl') || 
                        '/';
        
        // Clear the stored return URL from localStorage
        localStorage.removeItem('returnUrl');
        

        // Only clear auth if explicitly logging out
        const shouldLogout = this.route.snapshot.queryParams['logout'];
        if (shouldLogout) {
            this.authService.logout();
        }
    }

    async initStore() {
        this.storeData
            .select((d) => d.index)
            .subscribe((d) => {
                this.store = d;
            });
    }

    // Convenience getter for easy access to form fields
    get f() { 
        return this.loginForm.controls; 
    }

    togglePasswordVisibility() {
        this.showPassword = !this.showPassword;
    }

    onSubmit() {
        this.submitted = true;
        this.error = '';

        // Stop if form is invalid
        if (this.loginForm.invalid) {
            return;
        }

        this.loading = true;

        const loginRequest: LoginRequest = {
            email: this.f['email'].value,
            password: this.f['password'].value
        };

        this.authService.login(loginRequest).subscribe({
            next: (response) => {
                
                // Show success message (optional)
                this.showSuccessMessage(`Welcome back, ${response.user.firstName}!`);
                
                // Navigate based on user role
                this.navigateBasedOnRole(response.user.role);
            },
            error: (error) => {
                this.error = error.message || 'Login failed. Please check your credentials.';
                this.loading = false;
            },
            complete: () => {
                this.loading = false;
            }
        });
    }

    private navigateBasedOnRole(role: string) {
        // Navigate to different dashboards based on user role
        switch (role.toLowerCase()) {
            case 'superadmin':
                this.router.navigate(['/']);
                break;
            case 'organizationadmin':
                this.router.navigate(['/organization/dashboard']);
                break;
            case 'socialworker':
                this.router.navigate(['/cases/my-cases']);
                break;
            case 'casemanager':
                this.router.navigate(['/cases/dashboard']);
                break;
            case 'servicecoordinator':
                this.router.navigate(['/services/dashboard']);
                break;
            case 'assessor':
                this.router.navigate(['/assessments/dashboard']);
                break;
            default:
                this.router.navigate(['/dashboard']);
        }
    }

    private showSuccessMessage(message: string) {
        // TODO: implement toast notification
    }

    changeLanguage(item: any) {
        this.translate.use(item.code);
        this.appSetting.toggleLanguage(item);
        if (this.store.locale?.toLowerCase() === 'ae') {
            this.storeData.dispatch({ type: 'toggleRTL', payload: 'rtl' });
        } else {
            this.storeData.dispatch({ type: 'toggleRTL', payload: 'ltr' });
        }
        window.location.reload();
    }

}