import { NgModule } from '@angular/core';
import { BrowserModule, Title } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpBackend, HttpClient, HttpClientModule } from '@angular/common/http';
import { RouterModule } from '@angular/router';

//Routes
import { routes } from './app.route';

import { AppComponent } from './app.component';

// store
import { StoreModule } from '@ngrx/store';
import { indexReducer } from './store/index.reducer';

// shared module
import { SharedModule } from 'src/shared.module';

// i18n
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { TranslateHttpLoader } from '@ngx-translate/http-loader';
// AOT compilation support
export function HttpLoaderFactory(httpHandler: HttpBackend): TranslateHttpLoader {
    return new TranslateHttpLoader(new HttpClient(httpHandler));
}

// dashboard
import { IndexComponent } from './index';
import { AnalyticsComponent } from './analytics';
import { FinanceComponent } from './finance';
import { CryptoComponent } from './crypto';

// widgets
import { WidgetsComponent } from './widgets';

// tables
import { TablesComponent } from './tables';

// font-icons
import { FontIconsComponent } from './font-icons';

// charts
import { ChartsComponent } from './charts';

// dragndrop
import { DragndropComponent } from './dragndrop';

// pages
import { KnowledgeBaseComponent } from './pages/knowledge-base';
import { FaqComponent } from './pages/faq';

// Layouts
import { AppLayout } from './layouts/app-layout';
import { AuthLayout } from './layouts/auth-layout';

import { HeaderComponent } from './layouts/header';
import { FooterComponent } from './layouts/footer';
import { SidebarComponent } from './layouts/sidebar';
import { ThemeCustomizerComponent } from './layouts/theme-customizer';
import { OrganizationsListComponent } from './pages/organization-list/organizations-list.component';
import { OrganizationProfileComponent } from './pages/organization-profile/organization-profile.component';
import { CreateOrganizationComponent } from './pages/create-organization/create-organization.component';
import { IconMenuOrganizationsComponent } from './shared/icon/icon-menu-organizations';
import { IconMenuServicesComponent } from './shared/icon/icon-menu-services';
import { IconMenuCasesComponent } from './shared/icon/icon-menu-cases';
import { IconMenuPersonsComponent } from './shared/icon/icon-menu-persons';
import { IconMenuReportsComponent } from './shared/icon/icon-menu-reports';
import { UsersListComponent } from './pages/users/users-list/users-list.component';
import { CreateUserComponent } from './pages/users/create-user/create-user.component';
import { EditUserComponent } from './pages/users/edit-user/edit-user.component';
import { UserProfileComponent } from './pages/user-profile/user-profile.component';
import { OrganizationDashboardComponent } from './pages/organization/organization-dashboard/organization-dashboard.component';
import { OrganizationComponent } from './pages/organization/organization.component';


@NgModule({
    imports: [
        RouterModule.forRoot(routes, { scrollPositionRestoration: 'enabled' }),
        BrowserModule,
        BrowserAnimationsModule,
        CommonModule,
        FormsModule,
        HttpClientModule,
        TranslateModule.forRoot({
            loader: {
                provide: TranslateLoader,
                useFactory: HttpLoaderFactory,
                deps: [HttpBackend],
            },
        }),
        StoreModule.forRoot({ index: indexReducer }),
        SharedModule.forRoot(),
    ],
    declarations: [
        AppComponent,
        HeaderComponent,
        FooterComponent,
        SidebarComponent,
        ThemeCustomizerComponent,
        TablesComponent,
        FontIconsComponent,
        ChartsComponent,
        IndexComponent,
        AnalyticsComponent,
        FinanceComponent,
        CryptoComponent,
        WidgetsComponent,
        DragndropComponent,
        AppLayout,
        AuthLayout,
        KnowledgeBaseComponent,
        FaqComponent,
        OrganizationsListComponent,
        OrganizationProfileComponent,
        CreateOrganizationComponent,
        IconMenuOrganizationsComponent,
        IconMenuServicesComponent,
        IconMenuCasesComponent,
        IconMenuPersonsComponent,
        IconMenuReportsComponent,

        UsersListComponent,
        CreateUserComponent,
        EditUserComponent,
        UserProfileComponent,
        OrganizationDashboardComponent
        
    ],

    providers: [Title],
    bootstrap: [AppComponent],
})
export class AppModule {}
