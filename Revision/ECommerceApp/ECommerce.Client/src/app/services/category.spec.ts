
import { TestBed } from '@angular/core/testing';
import {
  provideHttpClient
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { CategoryService } from './category';
import {
  Category,
  CreateCategoryDto,
  UpdateCategoryDto
} from '../models/ecommerce.models';

describe('CategoryService', () => {

  let service: CategoryService;
  let httpMock: HttpTestingController;

  const apiUrl = 'https://localhost:7279/api/categories';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        CategoryService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CategoryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should get all categories', () => {
    const mockCategories: Category[] = [
      {
        categoryId: 1,
        categoryName: 'Electronics',
        description: 'Electronic devices',
        isActive: true
      }
    ];

    service.getAllCategories().subscribe(data => {
      expect(data).toEqual(mockCategories);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');

    request.flush(mockCategories);
  });

  it('should get category by ID', () => {
    const mockCategory: Category = {
      categoryId: 1,
      categoryName: 'Electronics',
      description: 'Electronic devices',
      isActive: true
    };

    service.getCategoryById(1).subscribe(data => {
      expect(data).toEqual(mockCategory);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('GET');

    request.flush(mockCategory);
  });

  it('should create a category', () => {
    const dto: CreateCategoryDto = {
      categoryName: 'Books',
      description: 'Educational books'
    };

    service.createCategory(dto).subscribe(data => {
      expect(data.categoryName).toBe('Books');
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(dto);

    request.flush({
      categoryId: 2,
      ...dto,
      isActive: true
    });
  });

  it('should update a category', () => {
    const dto: UpdateCategoryDto = {
      categoryName: 'Updated Electronics',
      description: 'Updated description',
      isActive: true
    };

    service.updateCategory(1, dto).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(dto);

    request.flush(null);
  });

  it('should delete a category', () => {
    service.deleteCategory(1).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('DELETE');

    request.flush(null);
  });

});
