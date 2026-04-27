import { Routes } from '@angular/router';
import { Home } from './features/home/home';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { TouristHome } from './features/tourist/tourist-home/tourist-home';
import { GuideHome } from './features/guide/guide-home/guide-home';
import { AdminHome } from './features/admin/admin-home/admin-home';

export const routes: Routes = [
  {
    path: '',
    component: Home
  },
  {
    path: 'login',
    component: Login
  },
  {
    path: 'register',
    component: Register
  },
  {
    path: 'tourist',
    component: TouristHome
  },
  {
    path: 'guide',
    component: GuideHome
  },
  {
    path: 'admin',
    component: AdminHome
  },
  {
    path: '**',
    redirectTo: ''
  }
];