import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { enviroment } from '../../enviroments/enviroment';
import { User } from '../../models/user';

// 🔹 هذا تعريف الـ Roles بشكل صحيح
interface Roles {
  id: number;
  name: string;
  isActive: boolean;
}

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './users.component.html',
  styleUrls: ['./users.component.css']
})
export class UsersComponent implements OnInit {

  apiUrl = `${enviroment.apiUrl}/Users`;

  roles: Roles[] = [];
  users: User[] = [];
  showTable: boolean = true; 
  editingUser: User | null = null;

  newUser = {
    fullName: '',
    email: '',
    password: '',
    roleId: 2
  };

  constructor(private http: HttpClient,
              private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.loadUsers();
    this.loadRoles();
  }

  // ======== Users ========
  loadUsers() {
    this.http.get<User[]>(this.apiUrl).subscribe(res => {
      this.users = [...res];
      this.cdr.detectChanges(); // 🔹 تحديث العرض
    });
  }

  addUser(form: any) {
    const { fullName, email, password, roleId } = this.newUser;
    if (!fullName.trim() || !email.trim() || !password.trim()) {
      alert('All fields are required');
      return;
    }
    this.http.post<User>(this.apiUrl, { fullName, email, password, roleId }).subscribe({
      next: () => {
        form.resetForm({ roleId: 2 });
        this.loadUsers();
        this.cdr.detectChanges(); // 🔹 تحديث العرض بعد الإضافة
      },
      error: err => {
        console.error(err);
        alert('Error adding user');
      }
    });
  }

  deleteUser(id: number) {
    if (!confirm('Are you sure you want to delete this user?')) return;
    this.http.delete<void>(`${this.apiUrl}/${id}`).subscribe({
      next: () => {
        this.users = this.users.filter(u => u.id !== id);
        this.cdr.detectChanges(); // 🔹 تحديث العرض بعد الحذف
      },
      error: err => {
        console.error(err);
        alert('Error deleting user');
      }
    });
  }

  editUser(user: User) {
    this.editingUser = { ...user };
    this.cdr.detectChanges(); // 🔹 تحديث العرض عند بدء التعديل
  }

  updateUser() {
    if (!this.editingUser) return;

    const dto = {
      id: this.editingUser.id,
      fullName: this.editingUser.fullName,
      email: this.editingUser.email,
      roleId: this.editingUser.roleId,
      isActive: this.editingUser.isActive,
      password: null
    };

    this.http.put<void>(this.apiUrl, dto).subscribe({
      next: () => {
        this.editingUser = null;
        this.loadUsers();
        this.cdr.detectChanges(); // 🔹 تحديث العرض بعد التعديل
      },
      error: err => {
        console.error(err);
        alert('Error updating user');
      }
    });
  }

  cancelEdit() {
    this.editingUser = null;
    this.cdr.detectChanges(); // 🔹 تحديث العرض بعد إلغاء التعديل
  }

  // ======== Roles ========
  loadRoles() {
    this.http.get<Roles[]>(`${enviroment.apiUrl}/Roles`)
      .subscribe(res => {
        this.roles = res.filter(r => r.isActive);
        this.cdr.detectChanges(); // 🔹 تحديث العرض بعد تحميل Roles
      });
  }
  get activeRoles(): Roles[] {
    return this.roles.filter(r => r.isActive);
  }
  getRoleName(roleId: number): string {
    const role = this.roles.find(r => r.id === roleId);
    return role ? role.name : 'Unknown';
  }

  trackByUserId(index: number, user: User) {
    return user.id;
  }

}
