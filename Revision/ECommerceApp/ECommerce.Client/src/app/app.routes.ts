
import { Routes } from '@angular/router';

import { Home } from './components/home/home';
import { ProductList } from './components/product-list/product-list';
import { ProductDetails } from './components/product-details/product-details';

import { Register } from './components/register/register';
import { Login } from './components/login/login';
import { authGuard } from './guards/auth-guard';
import { adminGuard } from './guards/admin-guard';
import { ProductCatalogue } from './components/product-catalogue/product-catalogue';
import { Cart } from './components/cart/cart';
export const routes: Routes = [
  {
  path: 'register',
  component: Register
},
{
  path: 'login',
  component: Login
},
  {
    path: 'home',
    component: Home,
    canActivate: [authGuard]
  },
  {
    path: 'about',
    component: Home
  },
  {
    path: 'products',
    component: ProductList,
    canActivate: [authGuard, adminGuard]
  },
  {
    path: 'products/:id',
    component: ProductDetails,
    canActivate: [authGuard, adminGuard]
  },
  {
  path: 'catalogue',
  component: ProductCatalogue,
  canActivate: [authGuard]
},
{
  path: 'cart',
  component: Cart,
  canActivate: [authGuard]
},
  { path: '', 
    redirectTo: 'login',
     pathMatch: 'full'
 }
  
];
