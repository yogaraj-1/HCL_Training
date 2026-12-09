
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { Home } from './home';
import { Category } from '../../models/ecommerce.models';

describe('Home', () => {

  let component: Home;
  let fixture: ComponentFixture<Home>;
  let httpMock: HttpTestingController;

  const apiUrl = 'https://localhost:7279/api/categories';

  const mockCategories: Category[] = [
    {
      categoryId: 1,
      categoryName: 'Electronics',
      description: 'Electronic devices',
      isActive: true
    },
    {
      categoryId: 2,
      categoryName: 'Clothing',
      description: 'Fashion products',
      isActive: true
    }
  ];

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Home],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Home);
    component = fixture.componentInstance;

    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should create', () => {
    fixture.detectChanges();

    const request = httpMock.expectOne(apiUrl);
    expect(request.request.method).toBe('GET');

    request.flush(mockCategories);

    expect(component).toBeTruthy();
  });

  it('should display categories', () => {
    fixture.detectChanges();

    const request = httpMock.expectOne(apiUrl);
    request.flush(mockCategories);

    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;

    expect(compiled.textContent).toContain('Electronics');
    expect(compiled.textContent).toContain('Clothing');
  });

});
