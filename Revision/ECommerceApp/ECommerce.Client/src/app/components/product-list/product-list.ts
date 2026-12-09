
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { CurrencyPipe } from '@angular/common';

import { ProductService } from '../../services/product';
import { CategoryService } from '../../services/category';

import {
  Product,
  Category,
  CreateProductDto,
  UpdateProductDto
} from '../../models/ecommerce.models';

@Component({
  selector: 'app-product-list',
  imports: [FormsModule, RouterLink,CurrencyPipe],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css'
})
export class ProductList implements OnInit {

  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);

  products = signal<Product[]>([]);
  categories = signal<Category[]>([]);

  productName = '';
  description = '';
  price: number | null = null;
  categoryId = 0;
  isActive = true;

  editingProductId: number | null = null;

  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
  }

  // Load all products
  loadProducts(): void {
    this.productService.getAllProducts().subscribe({
      next: (data) => {
        this.products.set(data);
      },
      error: () => {
        this.errorMessage = 'Unable to load products.';
      }
    });
  }

  // Load categories for the dropdown
  loadCategories(): void {
    this.categoryService.getAllCategories().subscribe({
      next: (data) => {
        this.categories.set(data);
      },
      error: () => {
        this.errorMessage = 'Unable to load categories.';
      }
    });
  }

  // Create or update product
  saveProduct(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.productName.trim()) {
      this.errorMessage = 'Product name is required.';
      return;
    }

    if (this.price === null || this.price <= 0) {
      this.errorMessage = 'Price must be greater than zero.';
      return;
    }

    if (this.categoryId <= 0) {
      this.errorMessage = 'Please select a category.';
      return;
    }

    if (this.editingProductId === null) {

      const dto: CreateProductDto = {
        productName: this.productName.trim(),
        description: this.description.trim() || null,
        price: this.price,
        categoryId: this.categoryId
      };

      this.productService.createProduct(dto).subscribe({
        next: () => {
          this.successMessage = 'Product created successfully.';
          this.resetForm();
          this.loadProducts();
        },
        error: (error) => {
          this.errorMessage =
            error.status === 400
              ? 'Invalid product details or category.'
              : 'Unable to create product.';
        }
      });

    } else {

      const dto: UpdateProductDto = {
        productName: this.productName.trim(),
        description: this.description.trim() || null,
        price: this.price,
        categoryId: this.categoryId,
        isActive: this.isActive
      };

      this.productService
        .updateProduct(this.editingProductId, dto)
        .subscribe({
          next: () => {
            this.successMessage = 'Product updated successfully.';
            this.resetForm();
            this.loadProducts();
          },
          error: (error) => {
            this.errorMessage =
              error.status === 400
                ? 'Invalid product details or category.'
                : 'Unable to update product.';
          }
        });
    }
  }

  // Load selected product into the form
  editProduct(product: Product): void {
    this.editingProductId = product.productId;
    this.productName = product.productName;
    this.description = product.description ?? '';
    this.price = product.price;
    this.categoryId = product.categoryId;
    this.isActive = product.isActive;

    this.errorMessage = '';
    this.successMessage = '';
  }

  // Delete product
  deleteProduct(id: number): void {
    const confirmed = confirm(
      'Are you sure you want to delete this product?'
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    this.productService.deleteProduct(id).subscribe({
      next: () => {
        this.successMessage = 'Product deleted successfully.';
        this.loadProducts();
      },
      error: () => {
        this.errorMessage = 'Unable to delete product.';
      }
    });
  }

  // Reset the form
  resetForm(): void {
    this.productName = '';
    this.description = '';
    this.price = null;
    this.categoryId = 0;
    this.isActive = true;
    this.editingProductId = null;
  }
}
