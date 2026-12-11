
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
  stock: number;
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

export interface ProductSearch {
  search?: string;
  categoryId?: number;
  minPrice?: number;
  maxPrice?: number;
  sortBy: string;
  sortOrder: string;
  pageNumber: number;
  pageSize: number;
}

export interface ProductSearchResponse {
  products: Product[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}


export interface CartItemResponse {
  cartItemId: number;
  productId: number;
  productName: string;
  price: number;
  quantity: number;
  subtotal: number;
}

export interface CartResponse {
  cartId: number;
  items: CartItemResponse[];
  totalAmount: number;
}

export interface AddCartItem {
  productId: number;
  quantity: number;
}

export interface UpdateCartItem {
  quantity: number;
}
