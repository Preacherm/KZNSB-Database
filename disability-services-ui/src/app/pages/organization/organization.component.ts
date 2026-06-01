import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../service/auth.service';

@Component({
  selector: 'app-organization',
  standalone: true,
  imports: [],
  templateUrl: './organization.component.html',
  styles: [] // Use empty inline styles instead
})
export class OrganizationComponent implements OnInit {
  
  constructor(
    private router: Router,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    // Redirect organization admin to their dashboard
    const currentUser = this.authService.getCurrentUser();
    
    if (currentUser?.role === 'OrganizationAdmin') {
      this.router.navigate(['/organization/dashboard']);
    } else {
      // For other roles, redirect to organizations list
      this.router.navigate(['/organizations']);
    }
  }
}