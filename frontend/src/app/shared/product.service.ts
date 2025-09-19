import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { Product } from '../../Models/Product';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private apiBaseUrl = 'https://localhost:7012/api/products'; // Defined API base URL

  constructor(private http: HttpClient) {}

  getProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(this.apiBaseUrl); // Using defined apiBaseUrl
  }

  addProduct(product: Product): Observable<Product> {
    return this.http.post<Product>(this.apiBaseUrl, product); // Using defined apiBaseUrl
  }

  updateProduct(product: Product): Observable<Product> {
    if (!product.id) {
      console.error('Error: Product ID is missing');
      return throwError(() => new Error('Product ID is required'));
    }
    return this.http.put<Product>(`${this.apiBaseUrl}/${product.id}`, product);
  }
    
  deleteProduct(productId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiBaseUrl}/${productId}`); // Use apiBaseUrl for consistency
  }
}
