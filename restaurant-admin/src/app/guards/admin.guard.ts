import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';

@Injectable({ providedIn: 'root' })
export class AdminGuard implements CanActivate {

  constructor(private router: Router) {}

  canActivate(): boolean {
    const token = localStorage.getItem('token');
    const role = localStorage.getItem('role');

    if (token && (role === 'Admin' || role === 'SuperAdmin')) {
      return true;
    }

    this.router.navigate(['/admin-login']);
    return false;
  }
}
