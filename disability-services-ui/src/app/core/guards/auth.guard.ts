// Create this file: src/app/core/guards/auth.guard.ts

import { Injectable } from '@angular/core';
import { CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot, Router, CanActivateChild } from '@angular/router';
import { Observable } from 'rxjs';
import { AuthService } from '../../service/auth.service'; // Adjust path to your auth service

@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate, CanActivateChild {
  
  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  canActivate(
    route: ActivatedRouteSnapshot,
    state: RouterStateSnapshot
  ): Observable<boolean> | Promise<boolean> | boolean {
    return this.checkAuthentication(state.url);
  }

  canActivateChild(
    route: ActivatedRouteSnapshot,
    state: RouterStateSnapshot
  ): Observable<boolean> | Promise<boolean> | boolean {
    return this.checkAuthentication(state.url);
  }

  private checkAuthentication(url: string): boolean {
    // Check if user is authenticated
    if (this.authService.isAuthenticated()) {
      // User is authenticated, allow access
      return true;
    }

    // User is not authenticated, redirect to login
    console.log('User not authenticated, redirecting to cover-login page');
    
    // Store the attempted URL for redirecting after login (optional)
    if (url !== '/auth/cover-login') {
      localStorage.setItem('returnUrl', url);
    }
    
    // Navigate to your cover-login page
    this.router.navigate(['/auth/cover-login']);
    return false;
  }
}