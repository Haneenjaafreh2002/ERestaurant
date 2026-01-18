import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Category } from '../app/models/category';
import { enviroment } from '../app/enviroments/enviroment';

@Injectable({
  providedIn: 'root'
})
export class CategoryService {

  private baseUrl = `${enviroment.apiUrl}/Categories`;

  constructor(private http: HttpClient) {}

  
  getAll(): Observable<Category[]> {
    return this.http.get<Category[]>(this.baseUrl);
  }

  
  getById(id: number): Observable<Category> {
    return this.http.get<Category>(`${this.baseUrl}/${id}`);
  }


  create(category: Partial<Category>): Observable<Category> {
    return this.http.post<Category>(this.baseUrl, category);
  }

  
  update(category: Category): Observable<void> {
    return this.http.put<void>(this.baseUrl, category);
  }


  delete(id: number) {
    console.log('TOKEN:', localStorage.getItem('token'));
  
    return this.http.delete(
      `${enviroment.apiUrl}/Categories/${id}`,
      {
        headers: {
          Authorization: `Bearer ${localStorage.getItem('token')}`
        }
      }
    );
  }
  
  

  // Upload image file
  uploadImage(data: FormData): Observable<{ imageUrl: string }> {
    return this.http.post<{ imageUrl: string }>(
      `${this.baseUrl}/upload-image`,
      data
    );
  }
}
