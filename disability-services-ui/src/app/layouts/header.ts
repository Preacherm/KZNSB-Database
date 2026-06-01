import { Component } from '@angular/core';
import { toggleAnimation } from 'src/app/shared/animations';
import { OnDestroy, OnInit } from '@angular/core';
import { Subject, filter, takeUntil } from 'rxjs';
import { CaseWorkflowService, UserNotificationDto } from '../service/case/case-workflow.service';
import { Store } from '@ngrx/store';
import { Router, NavigationEnd } from '@angular/router';
import { AppService } from '../service/app.service';
import { DomSanitizer } from '@angular/platform-browser';
import { TranslateService } from '@ngx-translate/core';
import { AuthService } from '../service/auth.service'; // Add this import

@Component({
    selector: 'header',
    templateUrl: './header.html',
    animations: [toggleAnimation],
})
export class HeaderComponent implements OnInit, OnDestroy {
    private destroy$ = new Subject<void>();
    store: any;
    search = false;
    currentUser: any = null; // Add this property
    systemNotifications: UserNotificationDto[] = [];
    unreadNotificationCount = 0;
    
    notifications = [
        {
            id: 1,
            profile: 'user-profile.jpeg',
            message: '<strong class="text-sm mr-1">John Doe</strong>invite you to <strong>Prototyping</strong>',
            time: '45 min ago',
        },
        {
            id: 2,
            profile: 'profile-34.jpeg',
            message: '<strong class="text-sm mr-1">Adam Nolan</strong>mentioned you to <strong>UX Basics</strong>',
            time: '9h Ago',
        },
        {
            id: 3,
            profile: 'profile-16.jpeg',
            message: '<strong class="text-sm mr-1">Anna Morgan</strong>Upload a file',
            time: '9h Ago',
        },
    ];
    
    messages = [
        {
            id: 1,
            image: this.sanitizer.bypassSecurityTrustHtml(
                `<span class="grid place-content-center w-9 h-9 rounded-full bg-success-light dark:bg-success text-success dark:text-success-light"><svg xmlns="http://www.w3.org/2000/svg" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"></path></svg></span>`,
            ),
            title: 'Congratulations!',
            message: 'Your OS has been updated.',
            time: '1hr',
        },
        {
            id: 2,
            image: this.sanitizer.bypassSecurityTrustHtml(
                `<span class="grid place-content-center w-9 h-9 rounded-full bg-info-light dark:bg-info text-info dark:text-info-light"><svg xmlns="http://www.w3.org/2000/svg" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"></circle><line x1="12" y1="16" x2="12" y2="12"></line><line x1="12" y1="8" x2="12.01" y2="8"></line></svg></span>`,
            ),
            title: 'Did you know?',
            message: 'You can switch between artboards.',
            time: '2hr',
        },
        {
            id: 3,
            image: this.sanitizer.bypassSecurityTrustHtml(
                `<span class="grid place-content-center w-9 h-9 rounded-full bg-danger-light dark:bg-danger text-danger dark:text-danger-light"> <svg xmlns="http://www.w3.org/2000/svg" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"></line><line x1="6" y1="6" x2="18" y2="18"></line></svg></span>`,
            ),
            title: 'Something went wrong!',
            message: 'Send Reposrt',
            time: '2days',
        },
        {
            id: 4,
            image: this.sanitizer.bypassSecurityTrustHtml(
                `<span class="grid place-content-center w-9 h-9 rounded-full bg-warning-light dark:bg-warning text-warning dark:text-warning-light"><svg xmlns="http://www.w3.org/2000/svg" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round">    <circle cx="12" cy="12" r="10"></circle>    <line x1="12" y1="8" x2="12" y2="12"></line>    <line x1="12" y1="16" x2="12.01" y2="16"></line></svg></span>`,
            ),
            title: 'Warning',
            message: 'Your password strength is low.',
            time: '5days',
        },
    ];

    constructor(
        public translate: TranslateService,
        public storeData: Store<any>,
        public router: Router,
        private appSetting: AppService,
        private sanitizer: DomSanitizer,
        private authService: AuthService, // Add this dependency
        private caseWorkflowService: CaseWorkflowService
    ) {
        this.initStore();
        this.loadCurrentUser(); // Add this method call
    }

    async initStore() {
        this.storeData
            .select((d) => d.index)
            .subscribe((d) => {
                this.store = d;
            });
    }

    ngOnInit() {
        this.setActiveDropdown();
        this.loadSystemNotifications();
        this.router.events
            .pipe(
                filter((event): event is NavigationEnd => event instanceof NavigationEnd),
                takeUntil(this.destroy$)
            )
            .subscribe(() => {
                this.setActiveDropdown();
                this.loadSystemNotifications();
            });
    }

    ngOnDestroy() {
        this.destroy$.next();
        this.destroy$.complete();
    }

    loadSystemNotifications() {
        if (!this.authService.currentUserValue) {
            this.systemNotifications = [];
            this.unreadNotificationCount = 0;
            return;
        }

        this.caseWorkflowService.getNotifications()
            .pipe(takeUntil(this.destroy$))
            .subscribe({
                next: notifications => {
                    this.systemNotifications = notifications;
                    this.unreadNotificationCount = notifications.filter(item => !item.isRead).length;
                },
                error: () => {
                    this.systemNotifications = [];
                    this.unreadNotificationCount = 0;
                }
            });
    }

    openSystemNotification(notification: UserNotificationDto) {
        const navigateToCase = () => {
            if (notification.caseId) {
                this.router.navigate(['/cases', notification.caseId]);
            } else {
                this.router.navigate(['/cases/internal-referrals']);
            }
        };

        if (notification.isRead) {
            navigateToCase();
            return;
        }

        this.caseWorkflowService.markNotificationRead(notification.id)
            .pipe(takeUntil(this.destroy$))
            .subscribe({
                next: () => {
                    notification.isRead = true;
                    notification.readAt = new Date().toISOString();
                    this.unreadNotificationCount = Math.max(0, this.unreadNotificationCount - 1);
                    navigateToCase();
                },
                error: () => navigateToCase()
            });
    }

    markSystemNotificationRead(notification: UserNotificationDto, event: Event) {
        event.stopPropagation();
        if (notification.isRead) return;

        this.caseWorkflowService.markNotificationRead(notification.id)
            .pipe(takeUntil(this.destroy$))
            .subscribe({
                next: () => {
                    notification.isRead = true;
                    notification.readAt = new Date().toISOString();
                    this.unreadNotificationCount = Math.max(0, this.unreadNotificationCount - 1);
                }
            });
    }

    getNotificationAge(createdAt: string): string {
        const created = new Date(createdAt).getTime();
        const diffMinutes = Math.max(0, Math.floor((Date.now() - created) / 60000));
        if (diffMinutes < 1) return 'now';
        if (diffMinutes < 60) return `${diffMinutes}m`;
        const diffHours = Math.floor(diffMinutes / 60);
        if (diffHours < 24) return `${diffHours}h`;
        return `${Math.floor(diffHours / 24)}d`;
    }

    // Add this method to load current user
    loadCurrentUser() {
        // this.currentUser = this.authService.getCurrentUser();
        this.currentUser = this.authService.currentUserValue;
    console.log('Logged in user:', this.currentUser);
        // If you want to subscribe to user changes
        this.authService.currentUser.pipe(takeUntil(this.destroy$)).subscribe(user => {
            this.currentUser = user;
            this.loadSystemNotifications();
        });
    }

    // Add this method to get user display name
    getUserDisplayName(): string {
        if (!this.currentUser) return 'Guest User';
        
        if (this.currentUser.firstName && this.currentUser.lastName) {
            return `${this.currentUser.firstName} ${this.currentUser.lastName}`;
        }
        
        return this.currentUser.firstName || this.currentUser.email || 'User';
    }

    // Add this method to get user role display
    getUserRoleDisplay(): string {
        if (!this.currentUser || !this.currentUser.role) return '';
        
        const roleMapping: { [key: string]: string } = {
            'superadmin': 'Super Admin',
            'organizationadmin': 'Admin User',
            'socialworker': 'KZNSB Staff Member',
            'casemanager': 'Case Manager',
            'servicecoordinator': 'Service Coordinator',
            'assessor': 'Assessor',
            'viewer': 'Viewer'
        };
        
        return roleMapping[this.currentUser.role.toLowerCase()] || this.currentUser.role;
    }

    // Add this method to get user avatar
    getUserAvatar(): string {
        if (this.currentUser && this.currentUser.avatar) {
            return this.currentUser.avatar;
        }
        return '/assets/images/user-profile.jpeg'; // Default avatar
    }

    // Add this method to handle logout
    logout() {
        this.authService.logout();
        this.router.navigate(['/auth/cover-login']);
    }

    setActiveDropdown() {
        const selector = document.querySelector('ul.horizontal-menu a[routerLink="' + window.location.pathname + '"]');
        if (selector) {
            selector.classList.add('active');
            const all: any = document.querySelectorAll('ul.horizontal-menu .nav-link.active');
            for (let i = 0; i < all.length; i++) {
                all[0]?.classList.remove('active');
            }
            const ul: any = selector.closest('ul.sub-menu');
            if (ul) {
                let ele: any = ul.closest('li.menu').querySelectorAll('.nav-link');
                if (ele) {
                    ele = ele[0];
                    setTimeout(() => {
                        ele?.classList.add('active');
                    });
                }
            }
        }
    }

    removeNotification(value: number) {
        this.notifications = this.notifications.filter((d) => d.id !== value);
    }

    removeMessage(value: number) {
        this.messages = this.messages.filter((d) => d.id !== value);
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
