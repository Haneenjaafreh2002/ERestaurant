import { Component, ChangeDetectorRef } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Auth } from '../../../services/auth';

@Component({
  selector: 'app-admin-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, FormsModule],
  templateUrl: './admin-login.html',
  styleUrls: ['./admin-login.css']
})
export class AdminLogin {

  loginForm: FormGroup;
  errorMessage = '';
  showPassword = false;

  constructor(
    private fb: FormBuilder,
    private auth: Auth,
    private router: Router,
    private cdr: ChangeDetectorRef 
  ) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });
  }

  togglePassword() {
    this.showPassword = !this.showPassword;
    this.cdr.detectChanges();
  }

  login() {
    if (this.loginForm.invalid) return;

    this.auth.adminLogin(this.loginForm.value).subscribe({
      next: (res: any) => {
        localStorage.setItem('token', res.token);
        localStorage.setItem('role', res.roleName);

        if (res.roleName === 'SuperAdmin') {
          this.router.navigateByUrl('/superadmin/dashboard');
        } else if (res.roleName === 'Admin') {
          this.router.navigateByUrl('/admin/dashboard');
        } else {
          this.errorMessage = 'ليس لديك صلاحية الدخول';
          this.cdr.detectChanges(); 
        }
      },
      error: () => {
        this.errorMessage = 'البريد الإلكتروني أو كلمة المرور خاطئة';
        this.cdr.detectChanges(); // 
      }
    });
  }
}
