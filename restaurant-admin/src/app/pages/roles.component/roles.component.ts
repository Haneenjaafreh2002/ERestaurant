import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { enviroment } from '../../enviroments/enviroment';
import { FormsModule } from '@angular/forms';


@Component({
  selector: 'app-roles',
  standalone: true,
  imports: [CommonModule,FormsModule],
  templateUrl: './roles.component.html',
  styleUrls: ['./roles.component.css']
})
export class RolesComponent implements OnInit {

  roles: any[] = [];
  newRoleName: string = '';
  showRolesTable = false;
  errorMessage: string = '';

  constructor(private http: HttpClient, private cd: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.getRoles(); 
    setInterval(() => {
      this.getRoles(); 
    }, 5000);
  }
  

  getRoles() {
    this.http.get<any>(`${enviroment.apiUrl}/Roles`)
      .subscribe(res => {
        this.roles = Array.isArray(res) ? [...res] : [...res.data];
        console.log(this.roles); 
        this.cd.detectChanges();
      });
  }
  addRole() {
    if (!this.newRoleName.trim()) return;

    const payload = { name: this.newRoleName, isActive: true };

    this.http.post(`${enviroment.apiUrl}/Roles`, payload).subscribe({
      next: () => {
        this.newRoleName = '';
        this.getRoles(); 
      },
      error: (err) => console.error(err)
    });
  }
  
  

  toggleRolesTable() {
    this.showRolesTable = !this.showRolesTable;
  }

  enableRole(id: number) {
    this.http.put(`${enviroment.apiUrl}/Roles/enable/${id}`, {}).subscribe({
      next: () => this.getRoles(),
      error: (err) => alert(err.error?.message || 'Error enabling role'),
    });
  }

  disableRole(id: number) {
    this.http.put(`${enviroment.apiUrl}/Roles/disable/${id}`, {}).subscribe({
      next: () => this.getRoles(),
      error: (err) => alert(err.error?.message || 'Error disabling role'),
    });
  }
  deleteRole(id: number) {
    
    const confirmDelete = confirm('Are you sure you want to delete this Role? ');
    if (!confirmDelete) return; 
  
    this.http.delete(`${enviroment.apiUrl}/Roles/${id}`).subscribe({
      next: () => this.getRoles(),
      error: (err) => alert(err.error?.message || 'Error deleting role'),
    });
  }
  
  
}
