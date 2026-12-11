
import { Injectable, inject } from '@angular/core';
import { HttpClient,HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  Product,
  CreateProductDto,
  UpdateProductDto,
  ProductSearch,
  ProductSearchResponse
} from '../models/ecommerce.models';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  private http = inject(HttpClient);

  private apiUrl = 'https://localhost:7279/api/products';

  // GET: Get all products
  getAllProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(this.apiUrl);
  }

  // GET: Get product by ID
  getProductById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.apiUrl}/${id}`);
  }

  // POST: Create product
  createProduct(dto: CreateProductDto): Observable<Product> {
    return this.http.post<Product>(this.apiUrl, dto);
  }

  // PUT: Update product
  updateProduct(
    id: number,
    dto: UpdateProductDto
  ): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, dto);
  }

  // DELETE: Delete product
  deleteProduct(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  
searchProducts(filters: ProductSearch): Observable<ProductSearchResponse> {

  let params = new HttpParams();

  if (filters.search?.trim()) {
    params = params.set('search', filters.search.trim());
  }

  if (filters.categoryId !== undefined && filters.categoryId !== null) {
    params = params.set('categoryId', filters.categoryId);
  }

  if (
    filters.minPrice !== undefined &&
    filters.minPrice !== null &&
    filters.minPrice !== ('' as unknown as number)
  ) {
    params = params.set('minPrice', filters.minPrice);
  }

  if (
    filters.maxPrice !== undefined &&
    filters.maxPrice !== null &&
    filters.maxPrice !== ('' as unknown as number)
  ) {
    params = params.set('maxPrice', filters.maxPrice);
  }

  params = params
    .set('sortBy', filters.sortBy)
    .set('sortOrder', filters.sortOrder)
    .set('pageNumber', filters.pageNumber)
    .set('pageSize', filters.pageSize);

  return this.http.get<ProductSearchResponse>(
    `${this.apiUrl}/search`,
    { params }
  );
}

}
