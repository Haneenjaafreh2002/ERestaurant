import { Routes } from '@angular/router';
import { AdminLogin } from './pages/admin-login/admin-login';
import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { UserService } from '../services/user.service';
import { UsersComponent } from './pages/users/users.component';
import { RolesComponent } from './pages/roles.component/roles.component';
import { CategoriesComponent } from './pages/categories/categories.component';
import { ItemsComponent } from './pages/items/items.component';
import { AdminUserComponent } from './pages/admin-user.component/admin-user.component';
import { OrdersComponent } from './pages/orders/orders.component';

export const routes: Routes = [

  { path: '', component: AdminLogin },
  { path: 'users', component: UsersComponent },

 
 
  {
    path: 'superadmin/dashboard',
    component: DashboardComponent
  },
  {
    path: 'admin/dashboard',
    component: DashboardComponent
  },{
    path: 'roles',
    component: RolesComponent
  },
  {
    path: 'admin/categories',
    component: CategoriesComponent
  },
  {
    path: 'items',
    component: ItemsComponent
  },
  {
    path: 'AdminUserComponent',
    component: AdminUserComponent
  },
  { path: 'admin/orders', component: OrdersComponent },
  
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
  { path: '**', redirectTo: '/dashboard' },

];
