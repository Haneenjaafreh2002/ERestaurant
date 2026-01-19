import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ALogin } from '../app/models/logincustomer.js';
import { enviroment } from '../app/enviroments/enviroment.js';



@Injectable({
  providedIn: 'root',
})
export class Logincustomer {
  
  private baseUrl = enviroment.apiUrl + 'Auth'; 

  constructor(private http: HttpClient) {}

 
  loginCustomer(user: ALogin): Observable<any> {
    return this.http.post(`${this.baseUrl}/customer/login`, user);
  }

}