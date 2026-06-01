import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { TranslateService } from '@ngx-translate/core';
import { slideDownUp } from '../shared/animations';
import { AuthService } from '../service/auth.service';

interface MenuItem {
  label: string;
  route?: string;
  children?: MenuItem[];
  roles: string[];
  badge?: string;
  badgeColor?: string;
}

@Component({
    selector: 'sidebar',
    templateUrl: './sidebar.html',
    animations: [slideDownUp],
})
export class SidebarComponent implements OnInit {
    active = false;
    store: any;
    activeDropdown: string[] = [];
    parentDropdown: string = '';
    currentUser: any;
    
    // Define menu structure with role-based access
    menuItems: MenuItem[] = [
        // Dashboard Section
        {
            label: 'Dashboard',
            route: '/',
            roles: ['SuperAdmin'],
        },
        {
            label: 'Organization Dashboard',
            route: '/organization/dashboard',
            roles: ['OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor', 'Supervisor'],
        },

        // 1. Clients
        {
            label: 'Clients',
            roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Assessor'],
            children: [
                {
                    label: 'All Clients',
                    route: '/persons',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Assessor'],
                },
                {
                    label: 'Add New Client',
                    route: '/persons/register',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager'],
                }
            ]
        },

        // 2. Client assistance
        {
            label: 'Assist Client',
            roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor'],
            children: [
                {
                    label: 'Assist Client',
                    route: '/visits/new',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor'],
                },
                {
                    label: "Today's Assistance",
                    route: '/visits/today',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor'],
                },
                {
                    label: 'Assistance History',
                    route: '/visits',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor'],
                }
            ]
        },

        // 3. Services
        {
            label: 'Services',
            roles: ['SuperAdmin', 'OrganizationAdmin', 'ServiceCoordinator', 'SocialWorker', 'CaseManager', 'Assessor', 'Viewer'],
            children: [
                {
                    label: 'All Services',
                    route: '/services',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'ServiceCoordinator', 'SocialWorker', 'CaseManager', 'Assessor', 'Viewer'],
                },
                {
                    label: 'Create Service',
                    route: '/services/create',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'ServiceCoordinator'],
                },
                {
                    label: 'Service Referrals',
                    route: '/service-referrals',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'ServiceCoordinator', 'SocialWorker', 'CaseManager', 'Assessor', 'Viewer'],
                },
                {
                    label: 'Create Referral',
                    route: '/service-referrals/create',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'ServiceCoordinator', 'SocialWorker', 'CaseManager'],
                },
                {
                    label: 'Service Types',
                    route: '/services/types',
                    roles: ['SuperAdmin', 'OrganizationAdmin'],
                },
                {
                    label: 'Service Categories',
                    route: '/services/categories',
                    roles: ['SuperAdmin', 'OrganizationAdmin'],
                }
            ]
        },

        // 4. Cases
        {
            label: 'Cases',
            roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Supervisor'],
            children: [
                {
                    label: 'All Cases',
                    route: '/cases',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'Supervisor'],
                },
                {
                    label: 'My Cases',
                    route: '/cases/my-cases',
                    roles: ['SocialWorker', 'CaseManager'],
                },
                {
                    label: 'Create Case',
                    route: '/cases/create',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker'],
                },
                {
                    label: 'My Internal Referrals',
                    route: '/cases/internal-referrals',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor', 'Supervisor'],
                },
                {
                    label: 'Case Assignments',
                    route: '/cases/assignments',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'Supervisor'],
                }
            ]
        },

        // 5. Users
        {
            label: 'Users',
            roles: ['SuperAdmin', 'OrganizationAdmin'],
            children: [
                {
                    label: 'All Users',
                    route: '/users',
                    roles: ['SuperAdmin', 'OrganizationAdmin'],
                },
                {
                    label: 'Create User',
                    route: '/users/create',
                    roles: ['SuperAdmin', 'OrganizationAdmin'],
                }
            ]
        },

        {
            label: 'Organizations',
            roles: ['SuperAdmin'],
            children: [
                {
                    label: 'All Organizations',
                    route: '/organizations',
                    roles: ['SuperAdmin'],
                },
                {
                    label: 'Create Organization',
                    route: '/organizations/create',
                    roles: ['SuperAdmin'],
                }
            ]
        },

        // 6. Reports
        {
            label: 'Reports',
            roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor', 'Supervisor'],
            children: [
                {
                    label: 'Dashboard Reports',
                    route: '/reports',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor', 'Supervisor'],
                },
                {
                    label: 'Case Reports',
                    route: '/reports/cases',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Supervisor'],
                },
                {
                    label: 'Service Reports',
                    route: '/reports/services',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'ServiceCoordinator', 'Supervisor'],
                },
                {
                    label: 'Visit Reports',
                    route: '/reports/visits',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor', 'Supervisor'],
                },
                {
                    label: 'Performance Reports',
                    route: '/reports/performance',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'Supervisor'],
                },
                {
                    label: 'Location Reports',
                    route: '/reports/locations',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'Supervisor'],
                }
            ]
        },
        
    ];

    constructor(
        public translate: TranslateService,
        public storeData: Store<any>,
        public router: Router,
        public authService: AuthService  // Make authService public
    ) {
        this.initStore();
    }

    async initStore() {
        this.storeData
            .select((d) => d.index)
            .subscribe((d) => {
                this.store = d;
            });
    }

    ngOnInit() {
        this.currentUser = this.authService.getCurrentUser();
        this.setActiveDropdown();
    }

    setActiveDropdown() {
        const selector = document.querySelector('.sidebar ul a[routerLink="' + window.location.pathname + '"]');
        if (selector) {
            selector.classList.add('active');
            const ul: any = selector.closest('ul.sub-menu');
            if (ul) {
                let ele: any = ul.closest('li.menu').querySelectorAll('.nav-link') || [];
                if (ele.length) {
                    ele = ele[0];
                    setTimeout(() => {
                        ele.click();
                    });
                }
            }
        }
    }

    toggleMobileMenu() {
        if (window.innerWidth < 1024) {
            this.storeData.dispatch({ type: 'toggleSidebar' });
        }
    }

    toggleAccordion(name: string, parent?: string) {
        if (this.activeDropdown.includes(name)) {
            this.activeDropdown = this.activeDropdown.filter((d) => d !== name);
        } else {
            this.activeDropdown.push(name);
        }
    }

    // Check if user has permission to see menu item
    hasPermission(roles: string[]): boolean {
        if (!this.currentUser || !this.currentUser.role) {
            return false;
        }
        return roles.includes(this.currentUser.role);
    }

    // Get filtered menu items based on user role
    getFilteredMenuItems(): MenuItem[] {
        return this.menuItems.filter(item => this.hasPermission(item.roles));
    }

    // Get filtered children for a menu item
    getFilteredChildren(children: MenuItem[]): MenuItem[] {
        if (!children) return [];
        return children.filter(child => this.hasPermission(child.roles));
    }

    // Check if menu item has any accessible children
    hasAccessibleChildren(item: MenuItem): boolean {
        if (!item.children) return false;
        return this.getFilteredChildren(item.children).length > 0;
    }

    // Get menu item identifier for accordion
    getMenuItemId(item: MenuItem): string {
        return item.label.toLowerCase().replace(/\s+/g, '-');
    }

    // Check if current route matches menu item
    isActiveRoute(route: string): boolean {
        return this.router.url === route;
    }

    // Check if any child route is active
    isActiveParent(item: MenuItem): boolean {
        if (!item.children) return false;
        return item.children.some(child => child.route && this.router.url.startsWith(child.route));
    }

    // Get user role display name
    getRoleDisplayName(): string {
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
        return roleNames[this.currentUser?.role] || this.currentUser?.role || 'User';
    }

    // Get organization name for display
    getOrganizationName(): string {
        return this.currentUser?.organizationName || 'No Organization';
    }

    // Logout method
    logout(): void {
        this.authService.logout();
        this.toggleMobileMenu();
    }
}
