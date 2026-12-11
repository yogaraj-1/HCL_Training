
import {
  Component,
  inject,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { FormsModule } from '@angular/forms';

import { ProductService } from '../../services/product';

import {
  Product,
  ProductSearch,
  ProductSearchResponse
} from '../../models/ecommerce.models';

@Component({
  selector: 'app-product-catalogue',
  imports: [FormsModule],
  templateUrl: './product-catalogue.html',
  styleUrl: './product-catalogue.css'
})
export class ProductCatalogue implements OnInit {

  private productService = inject(ProductService);
  private cdr = inject(ChangeDetectorRef);

  products: Product[] = [];

  filters: ProductSearch = {
    search: '',
    minPrice: undefined,
    maxPrice: undefined,
    sortBy: 'ProductName',
    sortOrder: 'asc',
    pageNumber: 1,
    pageSize: 10
  };

  totalCount = 0;
  totalPages = 0;

  isLoading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {

    this.isLoading = true;
    this.errorMessage = '';

    this.productService.searchProducts(this.filters).subscribe({

      next: (response: ProductSearchResponse) => {

        console.log('API response:', response);

        this.products = [...response.products];

        this.totalCount = response.totalCount;
        this.totalPages = response.totalPages;

        this.isLoading = false;

        this.cdr.detectChanges();

        console.log('Updated products:', this.products);
      },

      error: (error) => {

        console.error('Product loading failed:', error);

        this.errorMessage = 'Unable to load products.';

        this.products = [];
        this.totalCount = 0;
        this.totalPages = 0;

        this.isLoading = false;

        this.cdr.detectChanges();
      }

    });
  }

  search(): void {

    this.filters.pageNumber = 1;

    console.log('Searching:', this.filters.search);

    this.loadProducts();
  }

  nextPage(): void {

    if (this.filters.pageNumber < this.totalPages) {

      this.filters.pageNumber++;

      this.loadProducts();
    }
  }

  previousPage(): void {

    if (this.filters.pageNumber > 1) {

      this.filters.pageNumber--;

      this.loadProducts();
    }
  }
}
