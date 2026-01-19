import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { enviroment } from '../app/enviroments/enviroment';
import { Category } from '../app/models/category';

@Injectable({ providedIn: 'root' })
export class CategoryService {

  private baseUrl = enviroment.apiUrl + 'Categories'; 

  constructor(private http: HttpClient) {}

  getCategories() {
    return this.http.get<Category[]>(this.baseUrl);
  }
  }
