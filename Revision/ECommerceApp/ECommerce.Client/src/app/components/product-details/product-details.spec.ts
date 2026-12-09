
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute } from '@angular/router';

import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { ProductDetails } from './product-details';

describe('ProductDetails', () => {

  let component: ProductDetails;
  let fixture: ComponentFixture<ProductDetails>;
  let httpMock: HttpTestingController;

  const apiUrl = 'https://localhost:7279/api/products';

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductDetails],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: {
              paramMap: {
                get: () => '1'
              }
            }
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductDetails);
    component = fixture.componentInstance;

    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should create', () => {
    fixture.detectChanges();

    httpMock.expectOne(`${apiUrl}/1`).flush({
      productId: 1,
      productName: 'Laptop',
      description: 'HP Laptop',
      price: 55000,
      categoryId: 1,
      categoryName: 'Electronics',
      isActive: true
    });

    expect(component).toBeTruthy();
  });

  it('should display product details', () => {
    fixture.detectChanges();

    httpMock.expectOne(`${apiUrl}/1`).flush({
      productId: 1,
      productName: 'Laptop',
      description: 'HP Laptop',
      price: 55000,
      categoryId: 1,
      categoryName: 'Electronics',
      isActive: true
    });

    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;

    expect(compiled.textContent).toContain('Laptop');
    expect(compiled.textContent).toContain('Electronics');
    expect(compiled.textContent).toContain('HP Laptop');
  });

});
