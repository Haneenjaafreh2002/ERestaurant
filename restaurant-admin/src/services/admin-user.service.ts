import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Role {
  id: number;
  name: string;
}

export interface Admin {
  id: number;
  fullName: string;
  email: string;
  role: Role;
  isActive: boolean;
}

export interface CreateAdminDto {
  fullName: string;
  email: string;
  password: string;
}

@Injectable({
  providedIn: 'root'
})
export class AdminUserService {
  private baseUrl = 'https://localhost:7141/api/AdminUser';

  constructor(private http: HttpClient) {}

  getAllAdmins(): Observable<Admin[]> {
    return this.http.get<Admin[]>(`${this.baseUrl}/all`);
  }

  createAdmin(data: CreateAdminDto): Observable<Admin> {
    return this.http.post<Admin>(`${this.baseUrl}/create`, data);
  }

  deleteAdmin(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${id}`);
  }

  enableAdmin(id: number): Observable<any> {
    return this.http.patch(`${this.baseUrl}/${id}/enable`, {}); // 👈 الباك endpoint
  }
  
  disableAdmin(id: number): Observable<any> {
    return this.http.patch(`${this.baseUrl}/${id}/disable`, {});
  }
  updateAdminStatus(id: number, isActive: boolean): Observable<any> {
    return this.http.patch(`${this.baseUrl}/${id}/status`, isActive);
  }
}
