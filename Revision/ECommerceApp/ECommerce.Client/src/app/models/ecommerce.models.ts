
export interface Category {
  categoryId: number;
  categoryName: string;
  description: string | null;
  isActive: boolean;
}

export interface CreateCategoryDto {
  categoryName: string;
  description: string | null;
}

export interface UpdateCategoryDto {
  categoryName: string;
  description: string | null;
  isActive: boolean;
}

export interface Product {
  productId: number;
  productName: string;
  description: string | null;
  price: number;
  categoryId: number;
  categoryName: string;
  isActive: boolean;
}

export interface CreateProductDto {
  productName: string;
  description: string | null;
  price: number;
  categoryId: number;
}

export interface UpdateProductDto {
  productName: string;
  description: string | null;
  price: number;
  categoryId: number;
  isActive: boolean;
}

export interface RegisterRequest {
  name: string;
  email: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
}