
import { TestBed } from '@angular/core/testing';
import {
  provideHttpClient
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { ProductService } from './product';
import { Product } from '../models/ecommerce.models';

describe('ProductService', () => {

  let service: ProductService;
  let httpMock: HttpTestingController;

  const apiUrl = 'https://localhost:7279/api/products';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        ProductService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(ProductService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should get all products', () => {
    const mockProducts: Product[] = [
      {
        productId: 1,
        productName: 'Laptop',
        description: 'HP Laptop',
        price: 55000,
        categoryId: 1,
        categoryName: 'Electronics',
        isActive: true,
        stock: 10

      }
    ];

    service.getAllProducts().subscribe(data => {
      expect(data).toEqual(mockProducts);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');

    request.flush(mockProducts);
  });

  it('should get product by ID', () => {
    const mockProduct: Product = {
      productId: 1,
      productName: 'Laptop',
      description: 'HP Laptop',
      price: 55000,
      categoryId: 1,
      categoryName: 'Electronics',
      isActive: true,
      stock: 10
    };

    service.getProductById(1).subscribe(data => {
      expect(data).toEqual(mockProduct);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('GET');

    request.flush(mockProduct);
  });

});
