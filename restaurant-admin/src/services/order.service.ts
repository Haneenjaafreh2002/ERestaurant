import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';

@Injectable({ providedIn: 'root' })
export class OrderService {

  private apiUrl = 'https://localhost:7141/api/Orders';

  constructor(private http: HttpClient) {}

 
  private getAuthHeaders() {
    const token = localStorage.getItem('token'); 
    return { headers: new HttpHeaders({ 'Authorization': `Bearer ${token}` }) };
  }

  

  
  getAllOrders() {
    return this.http.get<any[]>(this.apiUrl, this.getAuthHeaders());
  }
  
  updateStatus(id: number, status: string) {
    return this.http.patch(`${this.apiUrl}/${id}/status?status=${status}`, {}, this.getAuthHeaders());
  }
  
  deleteOrder(id: number) {
    return this.http.delete(`${this.apiUrl}/${id}`, this.getAuthHeaders());
  }
  
}
