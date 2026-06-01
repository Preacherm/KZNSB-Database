import { Routes } from '@angular/router';

// ============================================================================
// DASHBOARD IMPORTS
// ============================================================================
import { IndexComponent } from './index';
import { AnalyticsComponent } from './analytics';
import { FinanceComponent } from './finance';
import { CryptoComponent } from './crypto';

// ============================================================================
// LAYOUT IMPORTS
// ============================================================================
import { AppLayout } from './layouts/app-layout';
import { AuthLayout } from './layouts/auth-layout';

// ============================================================================
// WIDGET & UI IMPORTS
// ============================================================================
import { WidgetsComponent } from './widgets';
import { TablesComponent } from './tables';
import { FontIconsComponent } from './font-icons';
import { ChartsComponent } from './charts';
import { DragndropComponent } from './dragndrop';

// ============================================================================
// PAGE IMPORTS
// ============================================================================
import { KnowledgeBaseComponent } from './pages/knowledge-base';
import { FaqComponent } from './pages/faq';

// ============================================================================
// ORGANIZATION IMPORTS
// ============================================================================
import { OrganizationsListComponent } from './pages/organization-list/organizations-list.component';
import { CreateOrganizationComponent } from './pages/create-organization/create-organization.component';
import { OrganizationProfileComponent } from './pages/organization-profile/organization-profile.component';
import { OrganizationDashboardComponent } from './pages/organization/organization-dashboard/organization-dashboard.component';

// ============================================================================
// USER IMPORTS
// ============================================================================
import { UsersListComponent } from './pages/users/users-list/users-list.component';
import { CreateUserComponent } from './pages/users/create-user/create-user.component';
import { EditUserComponent } from './pages/users/edit-user/edit-user.component';

// ============================================================================
// PERSON IMPORTS
// ============================================================================
import { PersonListComponent } from './pages/person/person-list/person-list.component';
import { PersonFormComponent } from './pages/person/person-form/person-form.component';
import { PersonDetailComponent } from './pages/person/person-detail/person-detail.component';

// ============================================================================
// CASE IMPORTS  ← THIS IS KEY!
// ============================================================================
import { CaseListComponent } from './pages/cases/case-list/case-list.component';
import { CaseFormComponent } from './pages/cases/case-form/case-form.component';
import { CaseDetailComponent } from './pages/cases/case-detail/case-detail.component';
import { CaseAssignmentsComponent } from './pages/cases/case-assignments/case-assignments.component';
import { MyInternalReferralsComponent } from './pages/cases/my-internal-referrals/my-internal-referrals.component';
import { CaseNoteFormComponent } from './pages/case-notes/case-note-form/case-note-form.component';
import { CaseNoteDetailComponent } from './pages/case-notes/case-note-detail/case-note-detail.component';
import { DocumentUploadComponent } from './pages/documents/document-upload/document-upload.component';
import { AssessmentFormComponent } from './pages/assessments/assessment-form/assessment-form.component';

// ============================================================================
// SERVICE IMPORTS
// ============================================================================
import { ServicesListComponent } from './pages/services/services-list/services-list.component';
import { ServiceDetailComponent } from './pages/services/service-detail/service-detail.component';
import { ServiceFormComponent } from './pages/services/service-form/service-form.component';
import { ServiceReferralsListComponent } from './pages/service-referrals/service-referrals-list/service-referrals-list.component';
import { ServiceReferralDetailComponent } from './pages/service-referrals/service-referral-detail/service-referral-detail.component';
import { ServiceReferralFormComponent } from './pages/service-referrals/service-referral-form/service-referral-form.component';
import { ServiceCategoriesListComponent } from './pages/service-categories/service-categories-list/service-categories-list.component';
import { ServiceCategoryFormComponent } from './pages/service-categories/service-category-form/service-category-form.component';
import { ServiceTypesListComponent } from './pages/service-types/service-types-list/service-types-list.component';
import { ServiceTypeFormComponent } from './pages/service-types/service-type-form/service-type-form.component';

// ============================================================================
// VISIT IMPORTS
// ============================================================================
import { QuickVisitWizardComponent } from './pages/visits/quick-visit-wizard/quick-visit-wizard.component';
import { VisitsListComponent } from './pages/visits/visits-list/visits-list.component';
import { VisitDetailComponent } from './pages/visits/visit-detail/visit-detail.component';
import { ClientTimelineComponent } from './pages/visits/client-timeline/client-timeline.component';

// ============================================================================
// REPORT IMPORTS
// ============================================================================
import { ReportDashboardComponent } from './pages/reports/report-dashboard/report-dashboard.component';
import { CaseReportComponent } from './pages/reports/case-report/case-report.component';
import { ServiceReportComponent } from './pages/reports/service-report/service-report.component';
import { VisitReportComponent } from './pages/reports/visit-report/visit-report.component';
import { PerformanceReportComponent } from './pages/reports/performance-report/performance-report.component';
import { LocationReportComponent } from './pages/reports/location-report/location-report.component';

// ============================================================================
// GUARD IMPORTS
// ============================================================================
import { AuthGuard } from './core/guards/auth.guard';
import { RoleGuard } from './core/guards/role.guard';
import { UnsavedChangesGuard } from './core/guards/unsaved-changes.guard';


export const routes: Routes = [
    // ========================================================================
    // MAIN APP LAYOUT WITH AUTH PROTECTION
    // ========================================================================
    {
        path: '',
        component: AppLayout,
        canActivate: [AuthGuard],
        canActivateChild: [AuthGuard],
        children: [
            // ================================================================
            // DASHBOARD ROUTES
            // ================================================================
            {
                path: '',
                redirectTo: 'organization/dashboard',
                pathMatch: 'full'
            },
            { 
                path: 'analytics', 
                component: AnalyticsComponent, 
                data: { title: 'Analytics' } 
            },
            { 
                path: 'finance', 
                component: FinanceComponent, 
                data: { title: 'Finance' } 
            },
            { 
                path: 'crypto', 
                component: CryptoComponent, 
                data: { title: 'Crypto' } 
            },

            // ================================================================
            // ORGANIZATION ROUTES
            // ================================================================
            {
                path: 'organization/dashboard',
                component: OrganizationDashboardComponent,
                canActivate: [RoleGuard],
                data: { 
                    title: 'Organization Dashboard',
                    roles: ['OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor', 'Supervisor']
                }
            },
            {
                path: 'organizations',
                component: OrganizationsListComponent,
                canActivate: [RoleGuard],
                data: { 
                    title: 'Organizations',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'ServiceCoordinator', 'CaseManager', 'Assessor', 'Supervisor', 'Viewer']
                }
            },
            {
                path: 'organizations/create',
                component: CreateOrganizationComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Create Organization',
                    roles: ['SuperAdmin', 'OrganizationAdmin']
                }
            },
            {
                path: 'organizations/:id',
                component: OrganizationProfileComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Organization Profile',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'ServiceCoordinator', 'CaseManager', 'Assessor', 'Supervisor', 'Viewer']
                }
            },

            // ================================================================
            // USER ROUTES
            // ================================================================
            {
                path: 'users',
                component: UsersListComponent,
                canActivate: [RoleGuard],
                data: { 
                    title: 'Users',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'ServiceCoordinator', 'CaseManager', 'Assessor', 'Supervisor', 'Viewer']
                }
            },
            {
                path: 'users/create',
                component: CreateUserComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Create User',
                    roles: ['SuperAdmin', 'OrganizationAdmin']
                }
            },
            {
                path: 'users/:id/edit',
                component: EditUserComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Edit User',
                    roles: ['SuperAdmin', 'OrganizationAdmin']
                }
            },

            // ================================================================
            // PERSON/CLIENT ROUTES - ORDER: specific THEN generic
            // ================================================================
            {
                path: 'persons',
                component: PersonListComponent,
                canActivate: [RoleGuard],
                data: { 
                    title: 'All Persons',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Assessor']
                }
            },
            // SPECIFIC: Create/Register person (no :id)
            {
                path: 'persons/register',
                component: PersonFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Register Person',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager']
                }
            },
            // SPECIFIC: Edit person (with :id)
            {
                path: 'persons/register/:id',
                component: PersonFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Edit Person',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager']
                }
            },
            // GENERIC: View person detail (must be LAST in person routes)
            {
                path: 'persons/:id',
                component: PersonDetailComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'View Person Details',
                    roles: ['SuperAdmin','OrganizationAdmin','SocialWorker','CaseManager','Assessor']
                }
            },

            // ================================================================
            // VISIT ROUTES - ORDER IS CRITICAL!
            // SPECIFIC routes MUST come BEFORE GENERIC (/visits/:id)
            // ================================================================
            {
                path: 'visits/new',
                component: QuickVisitWizardComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Assist Client',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor']
                }
            },
            {
                path: 'visits/today',
                component: VisitsListComponent,
                canActivate: [RoleGuard],
                data: {
                    title: "Today's Assistance",
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor']
                }
            },
            {
                path: 'visits/person/:personId',
                component: ClientTimelineComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Client Timeline',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor']
                }
            },
            {
                path: 'visits',
                component: VisitsListComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Assistance History',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor']
                }
            },
            {
                path: 'visits/:id',
                component: VisitDetailComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Visit Details',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor']
                }
            },

            // ================================================================
            // CASE ROUTES - ORDER IS CRITICAL!
            // SPECIFIC (/cases/create) MUST come BEFORE GENERIC (/cases)
            // ================================================================
            
            // SPECIFIC: Create Case - /cases/create (MUST BE FIRST!)
            {
                path: 'cases/create',
                component: CaseFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Create Case',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager']
                }
            },
            
            // SPECIFIC: My Cases - /cases/my-cases (MUST BE SECOND!)
            {
                path: 'cases/my-cases',
                component: CaseListComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'My Cases',
                    roles: ['SocialWorker', 'CaseManager']
                }
            },

            // SPECIFIC: Case Assignments - /cases/assignments (MUST BE BEFORE :id!)
            {
                path: 'cases/assignments',
                component: CaseAssignmentsComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Case Assignments',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'Supervisor']
                }
            },

            {
                path: 'cases/internal-referrals',
                component: MyInternalReferralsComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'My Internal Referrals',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor', 'Supervisor']
                }
            },

            {
                path: 'cases/:id/edit',
                component: CaseFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Edit Case',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Supervisor']
                }
            },

            // GENERIC: All Cases - /cases (MUST BE THIRD!)
            {
                path: 'cases',
                component: CaseListComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'All Cases',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Supervisor', 'Assessor']
                }
            },

            // GENERIC: Case Detail - /cases/:id (MUST BE LAST!)
            {
                path: 'cases/:id',
                component: CaseDetailComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Case Details',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Assessor', 'Supervisor']
                }
            },

            {
                path: 'case-notes/create',
                component: CaseNoteFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Create Case Note',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Supervisor']
                }
            },
            {
                path: 'case-notes/:id/edit',
                component: CaseNoteFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Edit Case Note',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Supervisor']
                }
            },
            {
                path: 'case-notes/:id',
                component: CaseNoteDetailComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Case Note Details',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Supervisor', 'Assessor']
                }
            },
            {
                path: 'documents/upload',
                component: DocumentUploadComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Upload Document',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Supervisor']
                }
            },
            {
                path: 'assessments/create',
                component: AssessmentFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Create Assessment',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Assessor', 'Supervisor']
                }
            },

            // ================================================================
            // SERVICE ROUTES - ORDER IS CRITICAL!
            // SPECIFIC (/services/create) MUST come BEFORE GENERIC (/services/:id)
            // ================================================================

            // SPECIFIC: Service Types Management
            {
                path: 'services/types/create',
                component: ServiceTypeFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Create Service Type',
                    roles: ['SuperAdmin', 'OrganizationAdmin']
                }
            },
            {
                path: 'services/types/:id/edit',
                component: ServiceTypeFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Edit Service Type',
                    roles: ['SuperAdmin', 'OrganizationAdmin']
                }
            },
            {
                path: 'services/types',
                component: ServiceTypesListComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Service Types',
                    roles: ['SuperAdmin', 'OrganizationAdmin']
                }
            },

            // SPECIFIC: Service Categories Management
            {
                path: 'services/categories/create',
                component: ServiceCategoryFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Create Service Category',
                    roles: ['SuperAdmin', 'OrganizationAdmin']
                }
            },
            {
                path: 'services/categories/:id/edit',
                component: ServiceCategoryFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Edit Service Category',
                    roles: ['SuperAdmin', 'OrganizationAdmin']
                }
            },
            {
                path: 'services/categories',
                component: ServiceCategoriesListComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Service Categories',
                    roles: ['SuperAdmin', 'OrganizationAdmin']
                }
            },

            // SPECIFIC: Create Service
            {
                path: 'services/create',
                component: ServiceFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Create Service',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'ServiceCoordinator']
                }
            },

            // SPECIFIC: Edit Service
            {
                path: 'services/:id/edit',
                component: ServiceFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Edit Service',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'ServiceCoordinator']
                }
            },

            // GENERIC: All Services List
            {
                path: 'services',
                component: ServicesListComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Services',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor', 'Viewer']
                }
            },

            // GENERIC: Service Detail (MUST BE LAST in services routes)
            {
                path: 'services/:id',
                component: ServiceDetailComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Service Details',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor', 'Viewer']
                }
            },

            // ================================================================
            // REPORT ROUTES
            // ================================================================
            {
                path: 'reports',
                component: ReportDashboardComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Reports Dashboard',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor', 'Supervisor']
                }
            },
            {
                path: 'reports/cases',
                component: CaseReportComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Case Reports',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'Supervisor']
                }
            },
            {
                path: 'reports/services',
                component: ServiceReportComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Service Reports',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'ServiceCoordinator', 'Supervisor']
                }
            },
            {
                path: 'reports/visits',
                component: VisitReportComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Visit Reports',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor', 'Supervisor']
                }
            },
            {
                path: 'reports/performance',
                component: PerformanceReportComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Performance Report',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'Supervisor']
                }
            },
            {
                path: 'reports/locations',
                component: LocationReportComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Location Reports',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'Supervisor']
                }
            },

            // ================================================================
            // SERVICE REFERRAL ROUTES - ORDER IS CRITICAL!
            // ================================================================

            // SPECIFIC: Create Service Referral
            {
                path: 'service-referrals/create',
                component: ServiceReferralFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Create Service Referral',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator']
                }
            },

            // SPECIFIC: Edit Service Referral
            {
                path: 'service-referrals/:id/edit',
                component: ServiceReferralFormComponent,
                canActivate: [RoleGuard],
                canDeactivate: [UnsavedChangesGuard],
                data: {
                    title: 'Edit Service Referral',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator']
                }
            },

            // GENERIC: All Service Referrals List
            {
                path: 'service-referrals',
                component: ServiceReferralsListComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Service Referrals',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor', 'Viewer']
                }
            },

            // GENERIC: Service Referral Detail (MUST BE LAST in referrals routes)
            {
                path: 'service-referrals/:id',
                component: ServiceReferralDetailComponent,
                canActivate: [RoleGuard],
                data: {
                    title: 'Service Referral Details',
                    roles: ['SuperAdmin', 'OrganizationAdmin', 'SocialWorker', 'CaseManager', 'ServiceCoordinator', 'Assessor', 'Viewer']
                }
            },

            // ================================================================
            // UI/DEMO ROUTES
            // ================================================================
            { 
                path: 'widgets', 
                component: WidgetsComponent, 
                data: { title: 'Widgets' } 
            },
            { 
                path: 'font-icons', 
                component: FontIconsComponent, 
                data: { title: 'Font Icons' } 
            },
            { 
                path: 'charts', 
                component: ChartsComponent, 
                data: { title: 'Charts' } 
            },
            { 
                path: 'dragndrop', 
                component: DragndropComponent, 
                data: { title: 'Dragndrop' } 
            },
            { 
                path: 'pages/knowledge-base', 
                component: KnowledgeBaseComponent, 
                data: { title: 'Knowledge Base' } 
            },
            { 
                path: 'pages/faq', 
                component: FaqComponent, 
                data: { title: 'FAQ' } 
            },
            { 
                path: 'tables', 
                component: TablesComponent, 
                data: { title: 'Tables' } 
            },

            // ================================================================
            // LAZY-LOADED MODULES
            // ================================================================
            { 
                path: '', 
                loadChildren: () => import('./apps/apps.module').then((d) => d.AppsModule) 
            },
            { 
                path: '', 
                loadChildren: () => import('./components/components.module').then((d) => d.ComponentsModule) 
            },
            { 
                path: '', 
                loadChildren: () => import('./elements/elements.module').then((d) => d.ElementsModule) 
            },
            { 
                path: '', 
                loadChildren: () => import('./forms/form.module').then((d) => d.FormModule) 
            },
            { 
                path: '', 
                loadChildren: () => import('./users/user.module').then((d) => d.UsersModule) 
            },
            { 
                path: '', 
                loadChildren: () => import('./datatables/datatables.module').then((d) => d.DatatablesModule) 
            },
        ],
    },

    // ========================================================================
    // AUTH LAYOUT (Public pages)
    // ========================================================================
    {
        path: '',
        component: AuthLayout,
        children: [
            { 
                path: '', 
                loadChildren: () => import('./pages/pages.module').then((d) => d.PagesModule) 
            },
            { 
                path: '', 
                loadChildren: () => import('./auth/auth.module').then((d) => d.AuthModule) 
            },
        ],
    },
    
    // ========================================================================
    // FALLBACK/DEFAULT ROUTES
    // ========================================================================
    // Redirect empty path to dashboard
    { 
        path: '', 
        redirectTo: '/', 
        pathMatch: 'full' 
    },
    
    // Catch-all: redirect unknown routes to login
    { 
        path: '**', 
        redirectTo: '/auth/cover-login' 
    }
];
