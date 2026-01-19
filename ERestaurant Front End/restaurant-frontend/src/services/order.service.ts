import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { enviroment } from '../app/enviroments/enviroment';
import { AuthService } from './auth.service';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class OrderService {

  private baseUrl = enviroment.apiUrl + 'Orders';

  constructor(private http: HttpClient, private auth: AuthService) {
    console.log('🔥 HTTP CLIENT READY');
  }

  private getAuthHeaders(): HttpHeaders {
    const token = this.auth.getToken();
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  createOrder(body: any): Observable<any> {
    return this.http.post(`${this.baseUrl}`, body, { headers: this.getAuthHeaders() });
  }

  getMyOrders(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/my`, { headers: this.getAuthHeaders() });
  }

  appendToOrder(orderId: number, body: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/${orderId}/items`, body, { headers: this.getAuthHeaders() });
  }

  deleteOrder(orderId: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${orderId}`, { headers: this.getAuthHeaders() });
  }
}
