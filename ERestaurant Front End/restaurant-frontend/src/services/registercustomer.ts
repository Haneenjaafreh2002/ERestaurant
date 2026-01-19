import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { enviroment } from '../app/enviroments/enviroment.js'; 
import { ARegister } from '../app/models/registercustomer.js';

@Injectable({
  providedIn: 'root',
})
export class Registercustomer {

  private baseUrl = enviroment.apiUrl + 'Auth';

  constructor(private http: HttpClient) {}

  
  registerCustomer(user: ARegister): Observable<any> {
    return this.http.post(`${this.baseUrl}/customer/register`, user);
  }
}