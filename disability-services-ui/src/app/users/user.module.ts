import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Routes, RouterModule } from '@angular/router';

// shared module
import { SharedModule } from 'src/shared.module';

import { UserAccountSettingsComponent } from './user-account-settings';
import { ProfileComponent } from './profile';
import { AppService } from '../service/app.service';
import { AuthService } from '../service/auth.service';

const routes: Routes = [
    {
        path: 'users/user-account-settings',
        component: UserAccountSettingsComponent,
        data: { title: 'Account Setting' },
    },
    { path: 'users/profile', component: ProfileComponent, data: { title: 'User Profile' } },
];
@NgModule({
    imports: [RouterModule.forChild(routes), CommonModule, SharedModule.forRoot()],
    declarations: [UserAccountSettingsComponent, ProfileComponent],
})
export class UsersModule {

    currentUser: any = null;
    
    constructor(
        private appSetting: AppService,
        private authService: AuthService // Add this dependency
    ) {
        this.loadCurrentUser(); // Add this method call
    }

    loadCurrentUser() {
        // this.currentUser = this.authService.getCurrentUser();
        this.currentUser = this.authService.currentUserValue;
    console.log('Logged in user:', this.currentUser);
        // If you want to subscribe to user changes
        this.authService.currentUser.subscribe(user => {
            this.currentUser = user;
        });
    }
}
