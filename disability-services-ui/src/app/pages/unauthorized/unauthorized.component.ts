import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../service/auth.service';

@Component({
  selector: 'app-unauthorized',
  standalone: true,
  imports: [],
  templateUrl: './unauthorized.component.html',
  styleUrl: './unauthorized.component.scss'
})
export class UnauthorizedComponent {
  constructor(
    private router: Router,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    // Log the unauthorized access attempt for security monitoring
    console.warn('Unauthorized access attempt:', {
      user: this.authService.getCurrentUser(),
      timestamp: new Date().toISOString(),
      attemptedUrl: window.location.pathname
    });
  }

  getCurrentUserRole(): string {
    return this.authService.getCurrentUser()?.role || 'Unknown';
  }

  goBack(): void {
    window.history.back();
  }

  goToDashboard(): void {
    this.router.navigate(['/']);
  }

  logout(): void {
    this.authService.logout();
  }
}
