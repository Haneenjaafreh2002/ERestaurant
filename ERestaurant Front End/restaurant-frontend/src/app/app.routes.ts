import { Routes } from '@angular/router';

import { Registerpagecustomer } from './pages/registerpagecustomer/registerpagecustomer';
import { Loginpagecustomer } from './pages/loginpagecustomer/loginpagecustomer';
import { Restaurantpage } from './pages/restaurantpage/restaurantpage';
import { MenuPage } from './pages/menu-page/menu-page';
import { Cart } from './pages/cart/cart';
import { OrderSuccess } from './pages/order-success/order-success';
import { MyOrders } from './pages/my-orders/my-orders';

import { authGuard } from './guards/auth.guard';

export const routes: Routes = [

  { path: '', component: Restaurantpage },

  { path: 'login', component: Loginpagecustomer },
  { path: 'register', component: Registerpagecustomer },

  {   path: 'menu/:id',  component: MenuPage },

  { path: 'cart', component: Cart},
  

  { path: 'order-success/:id', component: OrderSuccess },

  { path: 'my-orders', component: MyOrders },

  {
    path: 'profile',
    loadComponent: () =>
      import('./pages/profile/profile.component')
        .then(m => m.ProfileComponent)
  },


  { path: '**', redirectTo: '' }

];
