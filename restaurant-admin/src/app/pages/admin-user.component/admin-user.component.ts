import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Admin, AdminUserService, CreateAdminDto } from '../../../services/admin-user.service';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';

@Component({
  selector: 'app-admin-user',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    HttpClientModule
  ],
  standalone: true,
  templateUrl: './admin-user.component.html',
  styleUrls: ['./admin-user.component.css']
})
export class AdminUserComponent implements OnInit {
  admins: Admin[] = [];
  adminForm!: FormGroup;
  errorMessage: string = '';
  showAdmins = false;
  showForm = false;

  constructor(
    private adminService: AdminUserService,
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.adminForm = this.fb.group({
      fullName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8)]]
    });
  }

  toggleAdmins() {
    this.showAdmins = !this.showAdmins;
    if (this.showAdmins) this.loadAdmins();
  }

  toggleForm() {
    this.showForm = !this.showForm;
    setTimeout(() => {
      const formElement = document.querySelector('.admin-form');
      if (formElement) {
        formElement.scrollIntoView({ behavior: 'smooth', block: 'start' });
      }
    }, 0);
  }

  loadAdmins() {
    this.adminService.getAllAdmins().subscribe({
      next: res => {
        this.admins = res;
        this.cdr.detectChanges();
      },
      error: err => console.error(err)
    });
  }

  createAdmin() {
    if (this.adminForm.invalid) return;
    const data: CreateAdminDto = this.adminForm.value;

    this.adminService.createAdmin(data).subscribe({
      next: newAdmin => {
        this.loadAdmins(); 
        this.adminForm.reset();
        this.errorMessage = '';
      },
      error: err => this.errorMessage = err.error?.message || 'Something went wrong'
    });
  }

  deleteAdmin(admin: Admin) {
    if (!confirm(`Are you sure you want to delete ${admin.fullName}?`)) return;

    this.adminService.deleteAdmin(admin.id).subscribe({
      next: () => this.loadAdmins(),
      error: err => console.error(err)
    });
  }

  enableAdmin(admin: Admin) {
    this.adminService.enableAdmin(admin.id).subscribe({
      next: () => {
       
        admin.isActive = true;
        this.cdr.detectChanges();
      },
      error: err => console.error(err)
    });
  }
  
  disableAdmin(admin: Admin) {
    this.adminService.disableAdmin(admin.id).subscribe({
      next: () => {
        admin.isActive = false;
        this.cdr.detectChanges();
      },
      error: err => console.error(err)
    });
  }
  

  
}
