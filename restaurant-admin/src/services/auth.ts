import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { enviroment } from '../app/enviroments/enviroment';

@Injectable({ providedIn: 'root' })
export class Auth {

  private baseUrl = enviroment.apiUrl + '/Auth';

  constructor(private http: HttpClient) {}

  adminLogin(data: { email: string; password: string }) {
    
    return this.http.post(`${this.baseUrl}/admin/login`, data);
  }
}
