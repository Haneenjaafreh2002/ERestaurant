import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { enviroment } from '../app/enviroments/enviroment';
import { Item } from '../app/models/item.model';

@Injectable({ providedIn: 'root' })
export class ItemService {

  private baseUrl = enviroment.apiUrl + 'items';
  private categoriesUrl = enviroment.apiUrl + 'categories'; 

  constructor(private http: HttpClient) {}

  
  getByCategory(categoryId: number) {

    return this.http.get<Item[]>(`${this.baseUrl}/by-category/${categoryId}`);
  }
  getCategoryById(id: number) {
    return this.http.get<any>(`${this.categoriesUrl}/${id}`); 
  
}
