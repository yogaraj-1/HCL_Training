
import { Component, OnInit, inject,signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { CategoryService } from '../../services/category';

import {
  Category,
  CreateCategoryDto,
  UpdateCategoryDto
} from '../../models/ecommerce.models';

@Component({
  selector: 'app-home',
  imports: [FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home implements OnInit {

  private categoryService = inject(CategoryService);

  categories = signal<Category[]>([]);

  // Form properties
  categoryName = '';
  description = '';
  isActive = true;

  // Edit mode
  editingCategoryId: number | null = null;

  // Messages
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadCategories();
  }

  // GET all categories
  loadCategories(): void {
  this.categoryService.getAllCategories().subscribe({
    next: (data) => {
      
      this.categories.set(data);
    },
    error: (error) => {
      console.error('Error loading categories:', error);
      this.errorMessage = 'Unable to load categories.';
    }
  });
}
  // POST or PUT category
  saveCategory(): void {

    this.errorMessage = '';
    this.successMessage = '';

    if (!this.categoryName.trim()) {
      this.errorMessage = 'Category name is required.';
      return;
    }

    if (this.editingCategoryId === null) {

      const dto: CreateCategoryDto = {
        categoryName: this.categoryName.trim(),
        description: this.description.trim() || null
      };

      this.categoryService.createCategory(dto).subscribe({
        next: () => {
          this.successMessage = 'Category created successfully.';
          this.resetForm();
          this.loadCategories();
        },
        error: (error) => {
          console.error('Error creating category:', error);
          this.errorMessage =
            error.status === 409
              ? 'Category already exists.'
              : 'Unable to create category.';
        }
      });

    } else {

      const dto: UpdateCategoryDto = {
        categoryName: this.categoryName.trim(),
        description: this.description.trim() || null,
        isActive: this.isActive
      };

      this.categoryService
        .updateCategory(this.editingCategoryId, dto)
        .subscribe({
          next: () => {
            this.successMessage = 'Category updated successfully.';
            this.resetForm();
            this.loadCategories();
          },
          error: (error) => {
            console.error('Error updating category:', error);
            this.errorMessage =
              error.status === 409
                ? 'Category name already exists.'
                : 'Unable to update category.';
          }
        });
    }
  }

  // Load category details into form
  editCategory(category: Category): void {

    this.editingCategoryId = category.categoryId;

    this.categoryName = category.categoryName;
    this.description = category.description ?? '';
    this.isActive = category.isActive;

    this.errorMessage = '';
    this.successMessage = '';
  }

  // DELETE category
  deleteCategory(id: number): void {

    const confirmed = confirm(
      'Are you sure you want to delete this category?'
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    this.categoryService.deleteCategory(id).subscribe({
      next: () => {
        this.successMessage = 'Category deleted successfully.';
        this.loadCategories();
      },
      error: (error) => {
        console.error('Error deleting category:', error);
        this.errorMessage =
          'Unable to delete category. It may contain products.';
      }
    });
  }

  // Reset form
  resetForm(): void {

    this.categoryName = '';
    this.description = '';
    this.isActive = true;

    this.editingCategoryId = null;
  }

}
