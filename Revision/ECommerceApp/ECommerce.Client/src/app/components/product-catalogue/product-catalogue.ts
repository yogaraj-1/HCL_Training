
import {
  Component,
  inject,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { FormsModule } from '@angular/forms';

import { ProductService } from '../../services/product';
import { CategoryService } from '../../services/category';
import { Category } from '../../models/ecommerce.models';
import {
  Product,
  ProductSearch,
  ProductSearchResponse
} from '../../models/ecommerce.models';

import { computed } from '@angular/core';
import { CartService } from '../../services/cart';
import { TokenService } from '../../services/token';


@Component({
  selector: 'app-product-catalogue',
  imports: [FormsModule],
  templateUrl: './product-catalogue.html',
  styleUrl: './product-catalogue.css'
})
export class ProductCatalogue implements OnInit {

  private productService = inject(ProductService);
  private cdr = inject(ChangeDetectorRef);
  private categoryService = inject(CategoryService);

categories: Category[] = [];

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

  private cartService = inject(CartService);
private tokenService = inject(TokenService);

isCustomer = computed(() =>
  this.tokenService.userRole() === 'Customer'
);

cartMessage = '';

  ngOnInit(): void {
    this.loadCategories();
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
    if (this.filters.minPrice === ('' as unknown as number)) {
  this.filters.minPrice = undefined;
}

if (this.filters.maxPrice === ('' as unknown as number)) {
  this.filters.maxPrice = undefined;
}

    this.filters.pageNumber = 1;

    console.log('Searching:', this.filters.search);

    this.loadProducts();
  }

  loadCategories(): void {
  this.categoryService.getAllCategories().subscribe({
    next: (response) => {
      this.categories = response.filter(category => category.isActive);
      console.log('Categories loaded:', this.categories);
    },
    error: (error) => {
      console.error('Category loading failed:', error);
    }
  });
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

  addToCart(product: Product): void {
  this.cartMessage = '';

  this.cartService.addToCart({
    productId: product.productId,
    quantity: 1
  }).subscribe({
    next: (response) => {
      this.cartMessage = `${product.productName} added to cart successfully!`;

      console.log('Updated cart:', response);

      this.cdr.detectChanges();
    },
    error: (error) => {
      console.error('Add to cart failed:', error);

      this.cartMessage =
        error.error?.message || 'Unable to add product to cart.';

      this.cdr.detectChanges();
    }
  });
}
}
