
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideRouter } from '@angular/router';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { ProductList } from './product-list';

describe('ProductList', () => {

  let component: ProductList;
  let fixture: ComponentFixture<ProductList>;
  let httpMock: HttpTestingController;

  const productUrl = 'https://localhost:7279/api/products';
  const categoryUrl = 'https://localhost:7279/api/categories';

  beforeEach(async () => {
  await TestBed.configureTestingModule({
    imports: [ProductList],
    providers: [
      provideRouter([]),
      provideHttpClient(),
      provideHttpClientTesting()
    ]
  }).compileComponents();

  fixture = TestBed.createComponent(ProductList);
  component = fixture.componentInstance;

  httpMock = TestBed.inject(HttpTestingController);
});

  afterEach(() => {
    httpMock.verify();
  });

  it('should create', () => {
    fixture.detectChanges();

    httpMock.expectOne(productUrl).flush([]);
    httpMock.expectOne(categoryUrl).flush([]);

    expect(component).toBeTruthy();
  });

  it('should display products', () => {
    fixture.detectChanges();

    httpMock.expectOne(productUrl).flush([
      {
        productId: 1,
        productName: 'Laptop',
        description: 'HP Laptop',
        price: 55000,
        categoryId: 1,
        categoryName: 'Electronics',
        isActive: true
      }
    ]);

    httpMock.expectOne(categoryUrl).flush([]);

    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;

    expect(compiled.textContent).toContain('Laptop');
    expect(compiled.textContent).toContain('Electronics');
  });

});
