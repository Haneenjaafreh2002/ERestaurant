import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';


import { enviroment } from '../app/enviroments/enviroment';
import { Role } from '../app/models/roles';

@Injectable({
  providedIn: 'root'
})
export class RolesService {

  private baseUrl = `${enviroment.apiUrl}/Roles`;

  constructor(private http: HttpClient) {}

  getRoles(): Observable<Role[]> {
    return this.http.get<Role[]>(this.baseUrl);
  }

  deactivateRole(id: number): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}/deactivate`, {});
  }
}
