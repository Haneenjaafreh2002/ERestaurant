import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { enviroment } from '../app/enviroments/enviroment';
import { Item } from '../app/models/item';


@Injectable({
  providedIn: 'root'
})
export class ItemService {
  private apiUrl = `${enviroment.apiUrl}/items`;
  public apiBaseUrl = enviroment.apiUrl; 

  constructor(private http: HttpClient) {}
  getItemsByCategory(categoryId: number): Observable<Item[]> {
    return this.http.get<Item[]>(`${this.apiUrl}/api/items/by-category/${categoryId}`);
  }
  getAll(): Observable<Item[]> {
    return this.http.get<Item[]>(this.apiUrl);
  }

  create(data: FormData): Observable<Item> {
    return this.http.post<Item>(this.apiUrl, data);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
  update(id: number, data: FormData): Observable<Item> {
    return this.http.put<Item>(`${this.apiUrl}/${id}`, data);
  }
    
  
}

  
  

