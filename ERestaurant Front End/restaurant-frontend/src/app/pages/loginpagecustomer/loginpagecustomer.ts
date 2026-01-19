import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { Logincustomer } from '../../../services/logincustomer';
import { ALogin } from '../../models/logincustomer';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-loginpagecustomer',
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './loginpagecustomer.html',
  styleUrls: ['./loginpagecustomer.css'],
})
export class Loginpagecustomer {

  alogin: ALogin = new ALogin();
  token!: string;

  showPassword: boolean = false; 

  constructor(
    private logincustomer: Logincustomer,
    private router: Router
  ) {}

  togglePassword() {
    this.showPassword = !this.showPassword;
  }
  login() {
    this.logincustomer.loginCustomer(this.alogin).subscribe({
      next: (res: any) => {
        if (res && res.token) {
  
        
          localStorage.setItem('token', res.token);
  
          console.log('TOKEN SAVED:', res.token);
  
          this.router.navigate(['/']);
        }
      },
      error: () => {
        alert('Incorrect email or password');
      }
    });
  }
  
}
