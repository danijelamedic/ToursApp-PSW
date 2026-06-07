import { Routes } from '@angular/router';
import { Home } from './features/home/home';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { TouristHome } from './features/tourist/tourist-home/tourist-home';
import { TouristTours } from './features/tourist/tourist-tours/tourist-tours';
import { TourDetails as TouristTourDetails } from './features/tourist/tour-details/tour-details';
import { TourDetails as GuideTourDetails } from './features/guide/tour-details/tour-details';
import { AdminHome } from './features/admin/admin-home/admin-home';
import { ProblemReview } from './features/admin/problem-review/problem-review';
import { authGuard } from './core/guards/auth-guard';
import { CreateTour } from './features/guide/create-tour/create-tour';
import { MyTours } from './features/guide/my-tours/my-tours';
import { Cart } from './features/tourist/cart/cart';
import { MyPurchasedTours } from './features/tourist/my-purchased-tours/my-purchased-tours';
import { Replacements } from './features/guide/replacements/replacements';
import { ReportedProblems } from './features/tourist/reported-problems/reported-problems';
import { TouristDashboard } from './features/tourist/tourist-dashboard/tourist-dashboard';
import { GuideProblems } from './features/guide/problems/guide-problems';
import { GuideHome } from './features/guide/guide-home/guide-home';
import { BlockedUsers } from './features/admin/blocked-users/blocked-users';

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
    component: TouristDashboard,
    canActivate: [authGuard],
    data: { roles: ['Tourist'] }
  },
  {
    path: 'tourist/profile',
    component: TouristHome,
    canActivate: [authGuard],
    data: { roles: ['Tourist'] }
  },
  {
    path: 'tourist/tours',
    component: TouristTours,
    canActivate: [authGuard],
    data: { roles: ['Tourist'] }
  },
  {
    path: 'tourist/tours/:id',
    component: TouristTourDetails,
    canActivate: [authGuard],
    data: { roles: ['Tourist'] }
  },
  {
    path: 'cart',
    component: Cart,
    canActivate: [authGuard],
    data: { role: 'Tourist' }
  },
  {
    path: 'tourist/my-purchased-tours',
    component: MyPurchasedTours,
    canActivate: [authGuard],
    data: { roles: ['Tourist'] }
  },
  {
    path: 'tourist/reported-problems',
    component: ReportedProblems,
    canActivate: [authGuard],
    data: { roles: ['Tourist'] }
  },
  {
    path: 'guide',
    component: GuideHome,
    canActivate: [authGuard],
    data: { roles: ['Guide'] }
  },
  {
    path: 'guide/my-tours',
    component: MyTours,
    canActivate: [authGuard],
    data: { roles: ['Guide'] }
  },
  {
    path: 'guide/create-tour',
    component: CreateTour,
    canActivate: [authGuard],
    data: { roles: ['Guide'] }
  },
  {
    path: 'guide/tours/:id',
    component: GuideTourDetails,
    canActivate: [authGuard],
    data: { roles: ['Guide'] }
  },
  {
    path: 'guide/replacements',
    component: Replacements,
    canActivate: [authGuard],
    data: { roles: ['Guide'] }
  },
  {
    path: 'guide/problems',
    component: GuideProblems,
    canActivate: [authGuard],
    data: { roles: ['Guide'] }
  },
  {
    path: 'admin',
    component: AdminHome,
    canActivate: [authGuard],
    data: { roles: ['Admin'] }
  },
  {
    path: 'admin/problem-review',
    component: ProblemReview,
    canActivate: [authGuard],
    data: { roles: ['Admin'] }
  },
  {
    path: 'admin/blocked-users',
    component: BlockedUsers,
    canActivate: [authGuard],
    data: { roles: ['Admin'] }
  },
  {
    path: '**',
    redirectTo: ''
  }
];