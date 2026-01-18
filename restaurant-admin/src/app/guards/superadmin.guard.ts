import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';

@Injectable({ providedIn: 'root' })
export class SuperAdminGuard implements CanActivate {

  constructor(private router: Router) {}

  canActivate(): boolean {
    const token = localStorage.getItem('token');
    const role = localStorage.getItem('role');
    console.log('SuperAdminGuard role:', role); 
    if (token && role === 'SuperAdmin') return true;
    this.router.navigate(['/']);
    return false;
  }
  
  
}
