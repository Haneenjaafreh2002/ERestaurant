
import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class AuthService {

  
  isLoggedIn(): boolean {
    const token = localStorage.getItem('token');
    console.log('🔐 TOKEN CHECK:', token);
    return !!token;
  }
  

 
  logout() {
    localStorage.removeItem('token');
  }


  getUserName(): string {
    const token = localStorage.getItem('token');
    if (!token) return '';

    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      
      return payload?.name
        || payload?.['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name']
        || payload?.email
        || '';
    } catch {
      return '';
    }
  }
  getToken(): string | null {
    return localStorage.getItem('token');
  }
  
  
}
